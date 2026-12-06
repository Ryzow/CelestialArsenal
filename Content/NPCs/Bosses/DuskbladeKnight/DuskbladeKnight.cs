using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    // =====================================================================================================
    // DUSKBLADE KNIGHT  (Hardmode major boss, available after all three mechanical bosses)
    //
    // Rewritten from scratch for 0.4.2. Same architecture as Stellar Golem / Ascendant:
    //   * one ModNPC split into partial files (AI here, modular sprite rig in DuskbladeKnight.Draw.cs);
    //   * ai[0] = state, ai[1] = timer, ai[2] = phase (0 = Awakening, 1 = Eclipse Ascension), ai[3] = attack id;
    //   * all decisions (state changes, projectile spawns, teleports) are made by the server only;
    //     every machine runs the same timers so movement, poses and telegraphs stay in step;
    //   * SendExtraAI / ReceiveExtraAI carry the few extra fields (aim point, dash direction, last attack).
    //
    // Phase 1 - Duskblade Awakening (100% - 50%): Shadow Slash, Duskblade Dash, Eclipse Barrage, Voidfall Strike.
    // Phase 2 - Eclipse Ascension   (50% - 0%):   faster, + Eclipse Rend (combo) and Void Collapse (leap + dive),
    //                                              spiral / homing barrage, double dash, wider Voidfall.
    // =====================================================================================================
    [AutoloadBossHead]
    public partial class DuskbladeKnight : ModNPC
    {
        public const string AssetPath = "CelestialArsenal/Content/NPCs/Bosses/DuskbladeKnight/Assets/";

        public override string Texture => AssetPath + "Preview";
        public override string BossHeadTexture => AssetPath + "Icons/DuskbladeKnight_Head";

        // ---------------------------------------------------------------- state machine
        private const int StIntro = 0, StChase = 1, StWindup = 2, StAttack = 3, StRecover = 4, StTransition = 5, StDeath = 6;
        private const int AtkSlash = 0, AtkDash = 1, AtkBarrage = 2, AtkVoidfall = 3, AtkRend = 4, AtkCollapse = 5;

        private const int IntroLength = 170;       // short on purpose: the player keeps control the whole time
        private const int IntroArrival = 100;      // tick at which the knight crashes into the world
        private const int TransitionLength = 150;
        private const int TransitionBurst = 100;
        private const int DeathLength = 140;

        private int State { get => (int)NPC.ai[0]; set => NPC.ai[0] = value; }
        private int Timer { get => (int)NPC.ai[1]; set => NPC.ai[1] = value; }
        private int Attack { get => (int)NPC.ai[3]; set => NPC.ai[3] = value; }
        private bool Phase2 => NPC.ai[2] >= 1f;
        private int Dir => NPC.direction;
        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        // extra synchronised fields (SendExtraAI)
        private int lastAttack = -1;
        private int dashDir = 1;
        private Vector2 aim;

        // purely local
        private float walkPhase;

        // ---------------------------------------------------------------- attack timings
        private int WindupLen(int id)
        {
            bool p = Phase2;
            switch (id)
            {
                case AtkSlash: return p ? 16 : 22;
                case AtkDash: return p ? 18 : 26;
                case AtkBarrage: return p ? 20 : 26;
                case AtkVoidfall: return p ? 22 : 28;
                case AtkRend: return 24;
                default: return 28;
            }
        }

        private int AttackLen(int id)
        {
            bool p = Phase2;
            switch (id)
            {
                case AtkSlash: return p ? 96 : 64;
                case AtkDash: return p ? 76 : 46;
                case AtkBarrage: return p ? 126 : 92;
                case AtkVoidfall: return p ? 100 : 76;
                case AtkRend: return 124;
                default: return 132;
            }
        }

        private int RecoverLen(int id)
        {
            // The recovery window is where the player punishes the boss.
            int baseLen = id == AtkRend || id == AtkCollapse ? 34 : id == AtkVoidfall ? 28 : 22;
            return Phase2 ? (int)(baseLen * 0.75f) : baseLen;
        }

        // Dash windows (shared by the AI and by the dash trail / pose code)
        private bool DashActive()
        {
            if (State != StAttack)
                return false;
            int t = Timer;
            if (Attack == AtkDash)
                return t < 20 || (Phase2 && t >= 30 && t < 48);
            if (Attack == AtkRend)
                return t < 18 || (t >= 84 && t < 98);
            return false;
        }

        // ---------------------------------------------------------------- setup
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.TrailCacheLength[Type] = 10;
            LoadRigAssets();
        }

        public override void Unload()
        {
            UnloadRigAssets();
        }

        public override void SetDefaults()
        {
            NPC.width = 52;
            NPC.height = 112;
            NPC.damage = 88;
            NPC.defense = 40;
            NPC.lifeMax = 42000;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.boss = true;
            NPC.npcSlots = 12f;
            NPC.value = Item.buyPrice(gold: 15);
            NPC.noTileCollide = false;
            NPC.noGravity = false;
            NPC.lavaImmune = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.BossBar = ModContent.GetInstance<DuskbladeBossBar>();
            Music = MusicID.Boss4;

            NPC.buffImmune[BuffID.Confused] = true;
            NPC.buffImmune[BuffID.OnFire] = true;
            NPC.buffImmune[BuffID.ShadowFlame] = true;
            NPC.buffImmune[BuffID.Poisoned] = true;
        }

        public override void OnSpawn(IEntitySource source)
        {
            NPC.ai[0] = StIntro;
            NPC.ai[1] = 0f;
            NPC.ai[2] = 0f;
            NPC.ai[3] = -1f;
            NPC.dontTakeDamage = true;
            NPC.netUpdate = true;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((short)lastAttack);
            writer.Write((sbyte)dashDir);
            writer.Write(aim.X);
            writer.Write(aim.Y);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            lastAttack = reader.ReadInt16();
            dashDir = reader.ReadSByte();
            aim = new Vector2(reader.ReadSingle(), reader.ReadSingle());
        }

        // ---------------------------------------------------------------- helpers
        private int Dmg(float baseDamage)
        {
            // Hostile projectile damage is doubled / tripled by the game in Expert / Master, so the expert value is lower.
            return (int)NPC.GetAttackDamage_ForProjectiles(baseDamage, baseDamage * 0.6f);
        }

        private void SetContact(float mult) => NPC.damage = (int)(NPC.defDamage * mult);

        private void FaceTarget(Player t) => NPC.direction = NPC.spriteDirection = t.Center.X > NPC.Center.X ? 1 : -1;

        private Vector2 To(Player t) => (t.Center - NPC.Center).SafeNormalize(new Vector2(Dir, 0f));

        private void ChangeState(int state, int attack = -1)
        {
            State = state;
            Timer = 0;
            if (attack >= 0)
                Attack = attack;
            NPC.localAI[0] = 0f;
            NPC.netUpdate = true;
        }

        private static void PurpleDust(Vector2 pos, Vector2 vel, float scale = 1.4f)
        {
            Dust d = Dust.NewDustPerfect(pos, DustID.PurpleTorch, vel, 100, default, scale);
            d.noGravity = true;
        }

        private static void Shake(Vector2 center, float strength, int frames)
        {
            if (Main.dedServ)
                return;
            Main.instance.CameraModifiers.Add(new PunchCameraModifier(center, Main.rand.NextVector2Unit(), strength, 6f, frames, 2400f, "Duskblade"));
        }

        private static void Say(string key, Color color)
        {
            string full = "Mods.CelestialArsenal.Common." + key;
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(full), color);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(full), color);
        }

        private static Vector2 FindGround(float x, float startY)
        {
            int tx = (int)(x / 16f);
            int ty = (int)(startY / 16f);
            for (int dy = -6; dy < 70; dy++)
            {
                int yy = ty + dy;
                if (!WorldGen.InWorld(tx, yy, 10))
                    break;
                Tile tile = Framing.GetTileSafely(tx, yy);
                if (tile.HasTile && Main.tileSolid[tile.TileType] && !tile.IsActuated)
                    return new Vector2(x, yy * 16f);
            }
            return new Vector2(x, startY + 40f);
        }

        // Teleport next to the target, standing on solid ground. Returns false if no spot was found.
        private bool PlaceNear(Player t, float distance)
        {
            for (int i = 0; i < 12; i++)
            {
                float side = i % 2 == 0 ? 1f : -1f;
                float x = t.Center.X + side * (distance + Main.rand.NextFloat(-40f, 40f));
                int tx = (int)(x / 16f);
                int ty = (int)((t.Center.Y - 160f) / 16f);
                for (int dy = 0; dy < 50; dy++)
                {
                    int yy = ty + dy;
                    if (!WorldGen.InWorld(tx, yy, 10))
                        break;
                    Tile tile = Framing.GetTileSafely(tx, yy);
                    if (tile.HasTile && Main.tileSolid[tile.TileType] && !tile.IsActuated)
                    {
                        Vector2 bottom = new Vector2(x, yy * 16f);
                        Vector2 topLeft = new Vector2(bottom.X - NPC.width / 2f, bottom.Y - NPC.height - 2f);
                        if (!Collision.SolidCollision(topLeft, NPC.width, NPC.height))
                        {
                            for (int k = 0; k < 16; k++)
                                PurpleDust(NPC.Center, Main.rand.NextVector2Circular(5f, 5f));
                            NPC.Bottom = bottom;
                            NPC.velocity = Vector2.Zero;
                            for (int k = 0; k < 16; k++)
                                PurpleDust(NPC.Center, Main.rand.NextVector2Circular(5f, 5f));
                            SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                            NPC.netUpdate = true;
                            return true;
                        }
                        break;
                    }
                }
            }
            return false;
        }

        // Removes this boss' own hostile projectiles (used on phase change and on death, on every machine).
        private static void ClearBossProjectiles()
        {
            int slash = ModContent.ProjectileType<DuskSlashProjectile>();
            int bolt = ModContent.ProjectileType<EclipseBoltProjectile>();
            int fall = ModContent.ProjectileType<VoidfallProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (!p.active)
                    continue;
                if (p.type == slash || p.type == bolt || p.type == fall)
                {
                    for (int k = 0; k < 4; k++)
                        PurpleDust(p.Center, Main.rand.NextVector2Circular(3f, 3f), 1.2f);
                    p.Kill();
                }
            }
        }

        // ---------------------------------------------------------------- projectile spawns (server only)
        private void FireSlash(Vector2 pos, Vector2 vel, float mult = 1f)
        {
            if (!Server)
                return;
            Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, vel, ModContent.ProjectileType<DuskSlashProjectile>(), Dmg(70f * mult), 2f, Main.myPlayer);
        }

        private void FireBolt(Vector2 pos, Vector2 vel, bool homing = false, float mult = 1f)
        {
            if (!Server)
                return;
            Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, vel, ModContent.ProjectileType<EclipseBoltProjectile>(), Dmg(52f * mult), 1f, Main.myPlayer, homing ? 1f : 0f);
        }

        private void SpawnVoidfall(float x, float startY, float delay, float width = 1f)
        {
            if (!Server)
                return;
            Vector2 g = FindGround(x, startY);
            Projectile.NewProjectile(NPC.GetSource_FromAI(), g, Vector2.Zero, ModContent.ProjectileType<VoidfallProjectile>(), Dmg(110f), 2f, Main.myPlayer, delay, width);
        }

        private void FanBolts(Vector2 dir, int count, float spread, float speed, bool homing = false)
        {
            for (int i = 0; i < count; i++)
            {
                float a = (i - (count - 1) * 0.5f) * spread;
                FireBolt(NPC.Center + dir * 24f, dir.RotatedBy(a) * speed, homing);
            }
        }

        private void RingBolts(int count, float speed, float rot = 0f)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 v = Vector2.UnitX.RotatedBy(rot + MathHelper.TwoPi * i / count) * speed;
                FireBolt(NPC.Center + v * 3f, v);
            }
        }

        // ---------------------------------------------------------------- main AI
        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];

            // Visual walk cycle accumulator (identical on every machine, never synchronised)
            walkPhase += Math.Abs(NPC.velocity.X) * 0.085f;

            if (State == StDeath)
            {
                DeathAI();
                return;
            }

            // ---- despawn: every player is dead. No loot, not counted as defeated.
            if (!target.active || target.dead)
            {
                DespawnAI();
                return;
            }
            NPC.localAI[2] = 0f;

            NPC.dontTakeDamage = State == StIntro || State == StTransition;
            NPC.damage = NPC.defDamage;
            NPC.defense = NPC.defDefense + (Phase2 ? 6 : 0);

            // ---- phase change (server decides, never in the middle of the intro / transition)
            if (Server && !Phase2 && State != StIntro && State != StTransition && NPC.life <= NPC.lifeMax * 0.5f)
            {
                ChangeState(StTransition);
                return;
            }

            switch (State)
            {
                case StIntro: IntroAI(target); break;
                case StChase: ChaseAI(target); break;
                case StWindup: WindupAI(target); break;
                case StAttack: AttackAI(target); break;
                case StRecover: RecoverAI(target); break;
                case StTransition: TransitionAI(target); break;
            }
        }

        // ---------------------------------------------------------------- dramatic introduction
        // 0-100   the sky bleeds into dusk, dust spirals inwards, the ground trembles (player is free the whole time)
        // 100     the knight crashes into the world: shake, shockwave ring, roar
        // 90-165  boss title on screen (DuskbladeSystem)
        // 170     fight starts
        private void IntroAI(Player target)
        {
            int t = Timer;
            NPC.damage = 0;
            NPC.velocity.X = 0f;
            FaceTarget(target);

            if (t == 0 && Server)
            {
                if (!PlaceNear(target, 340f))
                {
                    NPC.Center = target.Center + new Vector2(300f * (Main.rand.NextBool() ? 1 : -1), -60f);
                    NPC.netUpdate = true;
                }
            }
            if (t == 0)
                Say("DuskbladeIntro1", new Color(170, 130, 255));
            if (t == 70)
                Say("DuskbladeIntro2", new Color(210, 110, 255));

            float prog = t / (float)IntroArrival;
            Vector2 c = NPC.Bottom + new Vector2(0f, -30f);
            if (t < IntroArrival)
            {
                for (int k = 0; k < 2; k++)
                {
                    Vector2 off = Main.rand.NextVector2CircularEdge(1f, 1f) * MathHelper.Lerp(420f, 30f, prog);
                    PurpleDust(c + off, -off.SafeNormalize(Vector2.Zero) * 6f, 1.5f);
                }
                if (t % 22 == 0)
                    Shake(target.Center, 2f + prog * 5f, 14);
                if (t % 30 == 10)
                    SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.5f, Pitch = -0.4f }, c);
            }
            if (t == IntroArrival)
            {
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.5f }, NPC.Center);
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                Shake(NPC.Center, 14f, 40);
                for (int i = 0; i < 70; i++)
                    PurpleDust(c, Main.rand.NextVector2Circular(13f, 13f), 2f);
                Say("DuskbladeIntro3", new Color(255, 120, 220));
            }

            Timer++;
            if (Server && Timer >= IntroLength)
                ChangeState(StChase);
        }

        // ---------------------------------------------------------------- chase
        private void ChaseAI(Player t)
        {
            FaceTarget(t);
            float dx = t.Center.X - NPC.Center.X;
            float dist = Math.Abs(dx);
            int dir = dx > 0f ? 1 : -1;

            // Long-range pursuit burst: instead of slowly walking across the arena,
            // the knight periodically commits to a fast ground dash toward the player.
            // localAI[3] > 0 = active dash; < 0 = short cooldown.
            if (NPC.localAI[3] < 0f)
                NPC.localAI[3] = Math.Min(0f, NPC.localAI[3] + 1f);

            if (NPC.localAI[3] > 0f)
            {
                NPC.localAI[3]--;
                NPC.velocity.X = dir * (Phase2 ? 21f : 18f);
                if (NPC.collideX && NPC.velocity.Y == 0f)
                    NPC.velocity.Y = -9f;
                if (NPC.localAI[3] <= 0f)
                    NPC.localAI[3] = -22f;
                for (int k = 0; k < 3; k++)
                    PurpleDust(NPC.Bottom + new Vector2(Main.rand.NextFloat(-24f, 24f), -8f), new Vector2(-dir * 2.5f, 0f), 1.5f);
            }
            else
            {
                float spd = Phase2 ? 5.8f : 4.8f;
                float want = dist > 90f ? dir * spd : 0f;
                NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, want, 0.14f);

                if (dist > 520f && NPC.localAI[3] == 0f && Timer >= 12)
                {
                    NPC.localAI[3] = Phase2 ? 20f : 17f;
                    NPC.velocity.X = dir * (Phase2 ? 21f : 18f);
                    NPC.direction = NPC.spriteDirection = dir;
                    SoundEngine.PlaySound(SoundID.Item116 with { Volume = 0.85f }, NPC.Center);
                    NPC.netUpdate = true;
                }
            }
            TryHop(t, dist);

            Timer++;
            if (!Server)
                return;

            // far away or on another level: teleport back into the fight
            if (Timer > 40 && (dist > 1100f || Math.Abs(t.Center.Y - NPC.Center.Y) > 800f))
            {
                if (PlaceNear(t, 360f))
                    Timer = 0;
                return;
            }

            if (Timer >= (Phase2 ? 20 : 34))
                StartAttack(t, dist);
        }

        private void TryHop(Player t, float dist)
        {
            if (NPC.localAI[1] > 0f)
                NPC.localAI[1]--;
            if (NPC.velocity.Y == 0f && NPC.localAI[1] <= 0f && (NPC.collideX || (t.Bottom.Y < NPC.Bottom.Y - 100f && dist < 300f)))
            {
                NPC.velocity.Y = -9f;
                NPC.localAI[1] = 30f;
            }
        }

        private void StartAttack(Player t, float dist)
        {
            List<int> pool = new List<int>();
            if (dist < 520f)
                pool.Add(AtkSlash);
            if (dist > 180f)
                pool.Add(AtkDash);
            if (dist > 150f)
                pool.Add(AtkBarrage);
            pool.Add(AtkVoidfall);
            if (Phase2)
            {
                if (dist < 850f)
                    pool.Add(AtkRend);
                pool.Add(AtkCollapse);
            }
            if (pool.Count > 1)
                pool.Remove(lastAttack);
            int id = pool[Main.rand.Next(pool.Count)];
            lastAttack = id;
            aim = t.Center;
            ChangeState(StWindup, id);
        }

        // ---------------------------------------------------------------- windup = telegraph
        private void WindupAI(Player t)
        {
            int w = WindupLen(Attack);
            SetContact(0.6f);
            NPC.velocity.X *= 0.8f;

            // follow the target until just before the attack so the telegraph is readable but fair
            if (Attack != AtkDash && Attack != AtkRend)
                FaceTarget(t);
            if (Timer < w - 8)
            {
                aim = t.Center;
                if (Attack == AtkDash || Attack == AtkRend)
                    FaceTarget(t);
            }

            if (Timer == 1)
                SoundEngine.PlaySound(SoundID.Item103 with { Volume = 0.6f, Pitch = -0.2f }, NPC.Center);
            if (Timer % 3 == 0)
            {
                Vector2 off = Main.rand.NextVector2CircularEdge(1f, 1f) * 60f;
                PurpleDust(NPC.Center + off, -off * 0.1f, 1.2f);
            }

            Timer++;
            if (Server && Timer >= w)
            {
                if (Attack == AtkDash || Attack == AtkRend)
                    dashDir = aim.X > NPC.Center.X ? 1 : -1;
                ChangeState(StAttack);
            }
        }

        // ---------------------------------------------------------------- attacks
        private void AttackAI(Player t)
        {
            int a = Timer;
            switch (Attack)
            {
                case AtkSlash: DoSlash(t, a); break;
                case AtkDash: DoDash(t, a); break;
                case AtkBarrage: DoBarrage(t, a); break;
                case AtkVoidfall: DoVoidfall(t, a); break;
                case AtkRend: DoRend(t, a); break;
                default: DoCollapse(t, a); break;
            }

            Timer++;
            if (Server && Timer >= AttackLen(Attack))
                ChangeState(StRecover);
        }

        // 1. SHADOW SLASH - 2 (3 in phase 2) lunging tebasan, each throws a dark crescent. 3rd one fans out.
        private void DoSlash(Player t, int a)
        {
            int ph = a % 32;
            int swing = a / 32;
            if (ph == 0)
            {
                FaceTarget(t);
                NPC.velocity.X = Dir * 7f;
            }
            if (ph == 8)
            {
                Vector2 dir = To(t);
                FireSlash(NPC.Center + dir * 36f, dir * 13f);
                if (Phase2 && swing == 2)
                {
                    FireSlash(NPC.Center + dir * 36f, dir.RotatedBy(0.32f) * 12f, 0.85f);
                    FireSlash(NPC.Center + dir * 36f, dir.RotatedBy(-0.32f) * 12f, 0.85f);
                }
                SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
                Shake(NPC.Center, 3f, 8);
            }
            if (ph < 18)
                SetContact(1.3f);
            NPC.velocity.X *= 0.93f;
            TryHop(t, Math.Abs(t.Center.X - NPC.Center.X));
        }

        // 2. DUSKBLADE DASH - locked-in telegraph line, a burst of speed, then a follow-up slash. Phase 2: double dash.
        private void DoDash(Player t, int a)
        {
            float speed = Phase2 ? 24f : 20f;
            if (a == 0)
            {
                SoundEngine.PlaySound(SoundID.Item116, NPC.Center);
                NPC.direction = NPC.spriteDirection = dashDir;
            }
            if (Phase2 && a == 30)
            {
                dashDir = t.Center.X > NPC.Center.X ? 1 : -1;
                NPC.direction = NPC.spriteDirection = dashDir;
                SoundEngine.PlaySound(SoundID.Item116, NPC.Center);
                NPC.netUpdate = true;
            }

            if (DashActive())
            {
                NPC.velocity.X = dashDir * speed;
                SetContact(1.6f);
                if (NPC.collideX && NPC.velocity.Y == 0f)
                    NPC.velocity.Y = -8f;
                for (int k = 0; k < 2; k++)
                    PurpleDust(NPC.Bottom + new Vector2(Main.rand.NextFloat(-20f, 20f), -Main.rand.NextFloat(4f, 60f)), new Vector2(-dashDir * 2f, 0f), 1.5f);
            }
            else
            {
                NPC.velocity.X *= 0.82f;
            }

            if (a == 22 || (Phase2 && a == 50))
            {
                FaceTarget(t);
                Vector2 dir = To(t);
                FireSlash(NPC.Center + dir * 36f, dir * 13f);
                if (Phase2 && a == 50)
                {
                    FireSlash(NPC.Center + dir * 36f, dir.RotatedBy(0.3f) * 12f, 0.8f);
                    FireSlash(NPC.Center + dir * 36f, dir.RotatedBy(-0.3f) * 12f, 0.8f);
                }
                SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
            }
        }

        // 3. ECLIPSE BARRAGE - phase 1: fan / ring / fan. Phase 2: rotating spiral, then a homing fan.
        private void DoBarrage(Player t, int a)
        {
            NPC.velocity.X *= 0.85f;
            FaceTarget(t);
            if (!Phase2)
            {
                if (a == 0 || a == 60)
                    FanBolts(To(t), a == 0 ? 5 : 7, a == 0 ? 0.22f : 0.2f, 8f);
                if (a == 30)
                    RingBolts(10, 6.5f, a * 0.1f);
                if (a % 30 == 0)
                    SoundEngine.PlaySound(SoundID.Item72, NPC.Center);
            }
            else
            {
                if (a < 96 && a % 4 == 0)
                {
                    float ang = a * 0.33f;
                    FireBolt(NPC.Center + Vector2.UnitX.RotatedBy(ang) * 30f, Vector2.UnitX.RotatedBy(ang) * 7f);
                    FireBolt(NPC.Center + Vector2.UnitX.RotatedBy(ang + MathHelper.Pi) * 30f, Vector2.UnitX.RotatedBy(ang + MathHelper.Pi) * 7f);
                    if (a % 16 == 0)
                        SoundEngine.PlaySound(SoundID.Item72, NPC.Center);
                }
                if (a == 104)
                    FanBolts(To(t), 9, 0.2f, 9f, true);
            }
        }

        // 4. VOIDFALL STRIKE - columns of void mark the ground, then crash down after a delay.
        private void DoVoidfall(Player t, int a)
        {
            NPC.velocity.X *= 0.85f;
            FaceTarget(t);
            float startY = t.Bottom.Y - 64f;
            if (a == 0)
            {
                SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
                Shake(NPC.Center, 5f, 10);
                float lead = t.velocity.X * 22f;
                if (!Phase2)
                {
                    SpawnVoidfall(t.Center.X + lead, startY, 52f);
                    SpawnVoidfall(t.Center.X - 190f, startY, 66f);
                    SpawnVoidfall(t.Center.X + 190f, startY, 66f);
                }
                else
                {
                    SpawnVoidfall(t.Center.X + lead, startY, 48f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        SpawnVoidfall(t.Center.X + s * 150f, startY, 56f);
                        SpawnVoidfall(t.Center.X + s * 300f, startY, 64f);
                    }
                }
            }
            if (Phase2 && a == 44)
            {
                // second wave right where the player dodged to
                SpawnVoidfall(t.Center.X, startY, 40f);
                SpawnVoidfall(t.Center.X - 110f, startY, 46f);
                SpawnVoidfall(t.Center.X + 110f, startY, 46f);
            }
        }

        // 5. ECLIPSE REND (phase 2 combo) - dash, crescent fan, bolt ring, voidfall, return dash, crescent.
        private void DoRend(Player t, int a)
        {
            if (a == 0)
            {
                NPC.direction = NPC.spriteDirection = dashDir;
                SoundEngine.PlaySound(SoundID.Item116, NPC.Center);
            }
            if (a == 84)
            {
                dashDir = t.Center.X > NPC.Center.X ? 1 : -1;
                NPC.direction = NPC.spriteDirection = dashDir;
                SoundEngine.PlaySound(SoundID.Item116, NPC.Center);
                NPC.netUpdate = true;
            }

            if (DashActive())
            {
                NPC.velocity.X = dashDir * (a < 20 ? 26f : 22f);
                SetContact(1.7f);
                if (NPC.collideX && NPC.velocity.Y == 0f)
                    NPC.velocity.Y = -8f;
                PurpleDust(NPC.Bottom + new Vector2(Main.rand.NextFloat(-20f, 20f), -Main.rand.NextFloat(4f, 60f)), new Vector2(-dashDir * 2f, 0f), 1.6f);
            }
            else
            {
                NPC.velocity.X *= 0.82f;
            }

            if (a == 22)
            {
                FaceTarget(t);
                Vector2 dir = To(t);
                for (int i = -1; i <= 1; i++)
                    FireSlash(NPC.Center + dir * 36f, dir.RotatedBy(i * 0.3f) * 13f, 0.9f);
                SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
            }
            if (a == 36)
            {
                RingBolts(10, 7f, 0.15f);
                SoundEngine.PlaySound(SoundID.Item72, NPC.Center);
            }
            if (a == 50)
            {
                float y = t.Bottom.Y - 64f;
                SpawnVoidfall(t.Center.X, y, 38f);
                SpawnVoidfall(t.Center.X - 120f, y, 46f);
                SpawnVoidfall(t.Center.X + 120f, y, 46f);
                SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
            }
            if (a == 100)
            {
                FaceTarget(t);
                Vector2 dir = To(t);
                FireSlash(NPC.Center + dir * 36f, dir * 14f);
                SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
            }
        }

        // 6. VOID COLLAPSE (phase 2) - leaps, columns collapse inwards from both edges, dives, shockwave of bolts.
        private void DoCollapse(Player t, int a)
        {
            if (a == 0)
            {
                NPC.velocity = new Vector2(Dir * 3f, -14f);
                NPC.localAI[0] = 0f;
                SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
            }
            if (a == 10)
            {
                float y = t.Bottom.Y - 64f;
                for (int k = 0; k < 4; k++)
                {
                    float off = 480f - k * 120f;
                    SpawnVoidfall(t.Center.X - off, y, 40f + k * 10f);
                    SpawnVoidfall(t.Center.X + off, y, 40f + k * 10f);
                }
                SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
            }
            if (a > 0 && a < 40)
            {
                NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, Math.Sign(t.Center.X - NPC.Center.X) * 5f, 0.08f);
                FaceTarget(t);
            }
            if (a == 44)
            {
                NPC.velocity = new Vector2(0f, 24f);
                SoundEngine.PlaySound(SoundID.Item116, NPC.Center);
            }
            if (a > 44 && NPC.localAI[0] == 0f)
            {
                SetContact(1.6f);
                if (NPC.velocity.Y == 0f)
                {
                    NPC.localAI[0] = 1f;
                    Shake(NPC.Bottom, 12f, 26);
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Bottom);
                    for (int i = 0; i < 40; i++)
                        PurpleDust(NPC.Bottom + new Vector2(Main.rand.NextFloat(-30f, 30f), -6f), new Vector2(Main.rand.NextFloat(-9f, 9f), Main.rand.NextFloat(-4f, 0f)), 1.7f);
                    if (Server)
                    {
                        for (int side = -1; side <= 1; side += 2)
                            for (int k = 0; k < 3; k++)
                                FireBolt(NPC.Bottom + new Vector2(side * 30f, -20f), new Vector2(side * (6f + k * 2.2f), 0f), false, 0.9f);
                        SpawnVoidfall(t.Center.X, t.Bottom.Y - 64f, 34f);
                    }
                }
            }
            // after landing the knight slides to a stop
            if (NPC.localAI[0] == 1f)
                NPC.velocity.X *= 0.85f;
        }

        // ---------------------------------------------------------------- recovery window
        private void RecoverAI(Player t)
        {
            NPC.velocity.X *= 0.86f;
            SetContact(0.5f);
            Timer++;
            if (Timer % 14 == 0)
                PurpleDust(NPC.Center + Main.rand.NextVector2Circular(28f, 50f), Vector2.Zero, 1.2f);
            if (Server && Timer >= RecoverLen(Attack))
                ChangeState(StChase);
        }

        // ---------------------------------------------------------------- phase transition
        private void TransitionAI(Player t)
        {
            int tm = Timer;
            NPC.damage = 0;
            NPC.velocity.X *= 0.8f;
            FaceTarget(t);

            if (tm == 0)
            {
                ClearBossProjectiles();   // no leftover projectiles can hit the player during the pause
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.3f }, NPC.Center);
                Say("DuskbladePhase2", new Color(255, 120, 220));
            }
            if (tm < TransitionBurst)
            {
                float prog = tm / (float)TransitionBurst;
                for (int k = 0; k < 2; k++)
                {
                    Vector2 off = Main.rand.NextVector2CircularEdge(1f, 1f) * MathHelper.Lerp(260f, 20f, prog);
                    PurpleDust(NPC.Center + off, -off.SafeNormalize(Vector2.Zero) * 7f, 1.5f);
                }
                if (tm % 20 == 0)
                    Shake(NPC.Center, 3f + prog * 5f, 12);
            }
            if (tm == TransitionBurst)
            {
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                Shake(NPC.Center, 16f, 40);
                for (int i = 0; i < 80; i++)
                    PurpleDust(NPC.Center, Main.rand.NextVector2Circular(15f, 15f), 2.1f);
            }

            Timer++;
            if (Server && Timer >= TransitionLength)
            {
                NPC.ai[2] = 1f;                 // Eclipse Ascension begins
                ChangeState(StChase);
            }
        }

        // ---------------------------------------------------------------- death
        public override bool CheckDead()
        {
            if (State == StDeath)
                return true;               // the sequence is over: let the kill go through (loot, OnKill)

            NPC.life = 1;
            NPC.dontTakeDamage = true;
            NPC.damage = 0;
            State = StDeath;
            Timer = 0;
            NPC.netUpdate = true;
            return false;
        }

        private void DeathAI()
        {
            int tm = Timer;
            NPC.dontTakeDamage = true;
            NPC.damage = 0;
            NPC.velocity.X *= 0.9f;

            if (tm == 0)
            {
                ClearBossProjectiles();
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.6f }, NPC.Center);
            }
            if (tm % 4 == 0)
                PurpleDust(NPC.Center + Main.rand.NextVector2Circular(30f, 54f), new Vector2(Main.rand.NextFloat(-2f, 2f), -Main.rand.NextFloat(1f, 4f)), 1.6f);
            if (tm % 24 == 0)
                Shake(NPC.Center, 4f, 12);
            if (tm == 100)
            {
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
                for (int i = 0; i < 60; i++)
                    PurpleDust(NPC.Center, Main.rand.NextVector2Circular(12f, 12f), 2f);
            }

            Timer++;
            if (Server && Timer >= DeathLength)
            {
                NPC.life = 0;
                NPC.checkDead();
            }
        }

        // ---------------------------------------------------------------- despawn (all players dead)
        private void DespawnAI()
        {
            NPC.dontTakeDamage = true;
            NPC.damage = 0;
            NPC.velocity.X *= 0.9f;
            NPC.localAI[2]++;
            if (NPC.localAI[2] % 2 == 0)
                PurpleDust(NPC.Center + Main.rand.NextVector2Circular(30f, 54f), new Vector2(0f, -Main.rand.NextFloat(1f, 3f)), 1.5f);
            if (NPC.localAI[2] >= 90f && Server)
            {
                for (int i = 0; i < 40; i++)
                    PurpleDust(NPC.Center, Main.rand.NextVector2Circular(9f, 9f), 1.8f);
                NPC.active = false;
                NPC.netUpdate = true;
            }
        }

        // ---------------------------------------------------------------- hit / loot / kill
        public override void HitEffect(NPC.HitInfo hit)
        {
            int count = NPC.life <= 0 ? 40 : 6;
            for (int i = 0; i < count; i++)
                PurpleDust(NPC.Center + Main.rand.NextVector2Circular(NPC.width / 2f, NPC.height / 2f),
                    new Vector2(hit.HitDirection * Main.rand.NextFloat(1f, 4f), Main.rand.NextFloat(-3f, 1f)), 1.3f);
        }

        // Only summoned with the Duskblade Sigil
        public override float SpawnChance(NPCSpawnInfo spawnInfo) => 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<DuskbladeTreasureBag>()));
            LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
            notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<UmbraliteReaper>(), 1));
            notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<DuskbladeCrest>(), 3));
            notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Content.Items.Materials.UmbraliteBar>(), 1, 14, 22));
            notExpert.OnSuccess(ItemDropRule.Common(ItemID.SoulofNight, 1, 12, 20));
            notExpert.OnSuccess(ItemDropRule.Common(ItemID.SoulofFright, 1, 8, 12));
            npcLoot.Add(notExpert);
            npcLoot.Add(ItemDropRule.Common(ItemID.GreaterHealingPotion, 1, 5, 10));
        }

        public override void OnKill()
        {
            Say("DuskbladeDefeated", new Color(200, 150, 255));
            if (!DownedBossSystem.downedDuskbladeKnight)
            {
                DownedBossSystem.downedDuskbladeKnight = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }
    }
}

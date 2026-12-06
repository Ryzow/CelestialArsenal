using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common;

namespace CelestialArsenal.Content.NPCs.Mobs
{
    // =====================================================================================
    //  MiniBossMob (0.3.5) - dasar semua mob baru yang bertingkah seperti boss kecil.
    //
    //  Siklus: Move (mengejar / melayang) -> Windup (ancang-ancang + peringatan) -> Perform (serangan) -> Move ...
    //    NPC.ai[0] = state, ai[1] = timer, ai[2] = id serangan sekarang, ai[3] = id serangan sebelumnya
    //  Di bawah 50% HP mob menjadi "Enraged": lebih cepat, jeda lebih pendek, serangan bisa lebih banyak.
    //  Setiap mob hanya perlu menulis: statistik, daftar serangan (Windup/Duration/Perform), loot dan spawn.
    //  Sprite: strip vertikal 8 frame menghadap KIRI: 0-1 diam, 2-5 bergerak, 6 ancang-ancang, 7 menyerang.
    // =====================================================================================
    public abstract class MiniBossMob : ModNPC
    {
        protected enum Locomotion { Walker, Flyer }
        protected const int StMove = 0, StWindup = 1, StPerform = 2;

        protected abstract Locomotion Move { get; }
        protected abstract int AttackCount { get; }
        protected abstract int Windup(int id);
        protected abstract int Duration(int id);
        protected abstract void Perform(int id, int t, Player target);
        protected abstract void Configure();

        protected virtual int ColorIndex => 0;
        protected virtual float Speed => 2f;
        protected virtual int MoveTime => 70;
        protected virtual float PreferredRange => 0f;                 // > 0: menjaga jarak (pemanah)
        protected virtual Vector2 HoverOffset => new Vector2(220f, -150f);  // X = amplitudo geser samping

        private int rawDamage;
        protected static bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        // Mob pasca-Golem hanya aktif selepas Golem dan sebelum Moon Lord.
        protected static bool PostGolemPreMoonLord => DownedBossSystem.downedStellarGolem && !NPC.downedMoonlord;
        // Mob awal (folder EarlyMobs) hanya aktif sebelum Skeletron dikalahkan dan sebelum Hardmode.
        protected static bool EarlyWindow => !NPC.downedBoss3 && !Main.hardMode;
        protected Color Pal => MobBoltProjectile.Palette[ColorIndex];
        protected int State => (int)NPC.ai[0];
        protected bool Enraged => NPC.life < NPC.lifeMax * 0.5f;
        protected float Rage => Enraged ? 1.25f : 1f;
        protected int Dir => NPC.direction;

        // dipanggil dari Configure()
        protected void Stats(int width, int height, int life, int defense, int damage, float value, float knockBackResist)
        {
            NPC.width = width;
            NPC.height = height;
            NPC.lifeMax = life;
            NPC.defense = defense;
            NPC.damage = damage;
            rawDamage = damage;
            NPC.value = value;
            NPC.knockBackResist = knockBackResist;
        }

        // ---- Skala stat mengikuti progres dunia (dipakai mob awal yang tetap muncul sampai akhir game) ----
        // 0 awal, 1 Eye of Cthulhu, 2 boss jahat, 3 Skeletron, 4 Hardmode, 5 mech boss, 6 Plantera, 7 Golem, 8 Moon Lord
        protected static int ProgressTier()
        {
            if (NPC.downedMoonlord) return 8;
            if (NPC.downedGolemBoss) return 7;
            if (NPC.downedPlantBoss) return 6;
            if (NPC.downedMechBossAny) return 5;
            if (Main.hardMode) return 4;
            if (NPC.downedBoss3) return 3;
            if (NPC.downedBoss2) return 2;
            if (NPC.downedBoss1) return 1;
            return 0;
        }

        private static readonly float[] TierCurve = { 0f, 0.04f, 0.10f, 0.18f, 0.38f, 0.52f, 0.66f, 0.84f, 1f };

        // Panggil setelah Stats(): nilai Stats = stat awal, parameter = stat akhir (setelah Moon Lord).
        // Darah, defense, damage, dan nilai koin naik mengikuti kurva progres.
        protected void ScaleWithProgress(int endLife, int endDefense, int endDamage, float endValue)
        {
            float g = TierCurve[ProgressTier()];
            NPC.lifeMax = (int)MathHelper.Lerp(NPC.lifeMax, endLife, g);
            NPC.defense = (int)MathHelper.Lerp(NPC.defense, endDefense, g);
            NPC.damage = (int)MathHelper.Lerp(NPC.damage, endDamage, g);
            NPC.value = MathHelper.Lerp(NPC.value, endValue, g);
            rawDamage = NPC.damage;
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.noGravity = Move == Locomotion.Flyer;
            NPC.noTileCollide = false;
            NPC.lavaImmune = false;
            NPC.HitSound = SoundID.NPCHit3;
            NPC.DeathSound = SoundID.NPCDeath1;
            Configure();
        }

        // ---------------------------------------------------------------- helpers untuk serangan
        protected int ProjDamage(float mult)
        {
            float b = rawDamage * mult;
            return (int)NPC.GetAttackDamage_ForProjectiles(b, b);
        }

        protected Vector2 To(Player t) => (t.Center - NPC.Center).SafeNormalize(new Vector2(NPC.direction, 0f));

        protected void SetContact(float mult) => NPC.damage = (int)(NPC.defDamage * mult);

        protected void Shoot(Vector2 pos, Vector2 vel, float dmgMult, int mode = 0, int color = -1)
        {
            if (!Server) return;
            Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, vel, ModContent.ProjectileType<MobBoltProjectile>(),
                ProjDamage(dmgMult), 0.5f, Main.myPlayer, color < 0 ? ColorIndex : color, mode);
        }

        protected void Fan(Vector2 pos, Vector2 dir, int count, float spread, float speed, float dmgMult, int mode = 0)
        {
            for (int i = 0; i < count; i++)
            {
                float a = (i - (count - 1) * 0.5f) * spread;
                Shoot(pos, dir.RotatedBy(a) * speed, dmgMult, mode);
            }
            SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.6f }, NPC.Center);
        }

        protected void Ring(Vector2 pos, int count, float speed, float dmgMult, int mode = 0, float rot = 0f)
        {
            for (int i = 0; i < count; i++)
                Shoot(pos, (MathHelper.TwoPi * i / count + rot).ToRotationVector2() * speed, dmgMult, mode);
            SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.6f }, NPC.Center);
        }

        protected void ColorDust(Vector2 pos, Vector2 vel, float scale = 1.2f)
        {
            Dust d = Dust.NewDustPerfect(pos, DustID.RainbowMk2, vel, 0, Pal, scale);
            d.noGravity = true;
        }

        // Teleport ke dekat target (ditolak jika posisi masuk blok, kecuali mob hantu)
        protected void Blink(Player t, Vector2 offset)
        {
            if (!Server) return;
            for (int i = 0; i < 12; i++)
            {
                Vector2 dest = t.Center + new Vector2(offset.X * (i % 2 == 0 ? 1f : -1f) + Main.rand.NextFloat(-24f, 24f),
                    offset.Y + (i >= 2 ? Main.rand.NextFloat(-70f, 0f) : 0f));
                Vector2 topLeft = dest - new Vector2(NPC.width, NPC.height) / 2f;
                if (NPC.noTileCollide || !Collision.SolidCollision(topLeft, NPC.width, NPC.height))
                {
                    for (int k = 0; k < 14; k++) ColorDust(NPC.Center, Main.rand.NextVector2Circular(4f, 4f));
                    NPC.Center = dest;
                    NPC.velocity = Vector2.Zero;
                    for (int k = 0; k < 14; k++) ColorDust(dest, Main.rand.NextVector2Circular(4f, 4f));
                    SoundEngine.PlaySound(SoundID.Item8, dest);
                    NPC.netUpdate = true;
                    return;
                }
            }
        }

        protected bool Grounded => NPC.velocity.Y == 0f;

        // Memilih serangan berikutnya (default: acak, tidak sama dengan sebelumnya). Boss dapat meng-override untuk pola per fase.
        // true untuk mini boss yang muncul alami (bukan dipanggil item)
        protected virtual bool AnnounceSpawn => false;

        protected virtual int PickAttack(int previous)
        {
            return AttackCount > 1 ? (previous + 1 + Main.rand.Next(AttackCount - 1)) % AttackCount : 0;
        }

        // Pengumuman "X has awoken!" untuk mini boss yang muncul alami (yang dipanggil item sudah diumumkan oleh game)
        public override void OnSpawn(IEntitySource source)
        {
            if (!AnnounceSpawn || !NPC.boss || !(source is EntitySource_SpawnNPC))
                return;
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue("Announcement.HasAwoken", NPC.TypeName), 175, 75, 255);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Announcement.HasAwoken", NPC.GetTypeNetName()), new Color(175, 75, 255));
        }

        // Peringatan sebelum serangan (bisa di-override)
        protected virtual void OnTelegraph(int id, int t, Player target)
        {
            if (t % 2 == 0)
            {
                Vector2 off = Main.rand.NextVector2CircularEdge(64f, 64f);
                ColorDust(NPC.Center + off, -off * 0.07f);
            }
            Lighting.AddLight(NPC.Center, Pal.ToVector3() * 0.7f);
            if (t == 0)
                SoundEngine.PlaySound(SoundID.Item15 with { Volume = 0.5f }, NPC.Center);
        }

        // ---------------------------------------------------------------- AI utama
        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            NPC.damage = NPC.defDamage;
            NPC.defense = NPC.defDefense;

            if (!target.active || target.dead)
            {
                if (Move == Locomotion.Flyer) NPC.velocity.Y -= 0.12f; else NPC.velocity.X *= 0.95f;
                NPC.EncourageDespawn(90);
                return;
            }

            // Raungan saat masuk mode Enraged
            if (Enraged && NPC.localAI[3] == 0f)
            {
                NPC.localAI[3] = 1f;
                SoundEngine.PlaySound(SoundID.Roar with { Volume = 0.5f, Pitch = 0.4f }, NPC.Center);
                for (int i = 0; i < 28; i++)
                    ColorDust(NPC.Center, Main.rand.NextVector2Circular(7f, 7f), 1.5f);
            }

            int dx = target.Center.X > NPC.Center.X ? 1 : -1;
            if (State != StPerform || Move == Locomotion.Flyer)
                NPC.direction = NPC.spriteDirection = dx;
            else
                NPC.spriteDirection = NPC.direction;

            switch (State)
            {
                case StMove:
                    NPC.ai[1]++;
                    DoMove(target);
                    if (NPC.ai[1] >= MoveTime / Rage && Server)
                    {
                        int next = PickAttack((int)NPC.ai[3]);
                        NPC.ai[2] = next;
                        NPC.ai[3] = next;
                        NPC.ai[0] = StWindup;
                        NPC.ai[1] = 0f;
                        NPC.netUpdate = true;
                    }
                    break;

                case StWindup:
                    {
                        int id = (int)NPC.ai[2];
                        if (Move == Locomotion.Walker) NPC.velocity.X *= 0.85f; else NPC.velocity *= 0.9f;
                        OnTelegraph(id, (int)NPC.ai[1], target);
                        NPC.ai[1]++;
                        if (NPC.ai[1] >= Windup(id) / (Enraged ? 1.2f : 1f))
                        {
                            NPC.ai[0] = StPerform;
                            NPC.ai[1] = 0f;
                            NPC.localAI[2] = 0f;
                            if (Server) NPC.netUpdate = true;
                        }
                        break;
                    }

                case StPerform:
                    {
                        int id = (int)NPC.ai[2];
                        Perform(id, (int)NPC.ai[1], target);
                        NPC.ai[1]++;
                        if (NPC.ai[1] >= Duration(id))
                        {
                            NPC.ai[0] = StMove;
                            NPC.ai[1] = 0f;
                            if (Server) NPC.netUpdate = true;
                        }
                        break;
                    }
            }
        }

        private void DoMove(Player t)
        {
            float dx = t.Center.X - NPC.Center.X;
            float dist = Math.Abs(dx);
            int dir = dx > 0f ? 1 : -1;

            if (Move == Locomotion.Walker)
            {
                float want = 0f;
                if (PreferredRange > 0f)
                {
                    if (dist < PreferredRange * 0.65f) want = -dir;
                    else if (dist > PreferredRange) want = dir;
                }
                else if (dist > 50f)
                {
                    want = dir;
                }
                NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, want * Speed * Rage, 0.08f);

                if (NPC.localAI[1] > 0f) NPC.localAI[1]--;
                if (Grounded && NPC.localAI[1] <= 0f && (NPC.collideX || (t.Bottom.Y < NPC.Bottom.Y - 90f && dist < 260f)))
                {
                    NPC.velocity.Y = -7.5f;
                    NPC.localAI[1] = 30f;
                }
            }
            else
            {
                float swing = (float)Math.Sin(Main.GameUpdateCount * 0.017f + NPC.whoAmI);
                Vector2 goal = t.Center + new Vector2(swing * HoverOffset.X, HoverOffset.Y + (float)Math.Sin(Main.GameUpdateCount * 0.05f) * 18f);
                Vector2 to = goal - NPC.Center;
                float d = to.Length();
                float spd = Speed * Rage * MathHelper.Clamp(d / 160f, 0.15f, 1f);
                Vector2 desired = d > 1f ? to / d * spd : Vector2.Zero;
                NPC.velocity = (NPC.velocity * 19f + desired) / 20f;
            }
        }

        // ---------------------------------------------------------------- animasi & efek
        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            int f;
            if (State == StWindup) f = 6;
            else if (State == StPerform) f = 7;
            else if (Math.Abs(NPC.velocity.X) > 0.4f || (Move == Locomotion.Flyer && NPC.velocity.Length() > 0.6f))
                f = 2 + (int)(NPC.frameCounter / 6 % 4);
            else
                f = (int)(NPC.frameCounter / 12 % 2);
            NPC.frame.Y = f * frameHeight;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            int count = NPC.life <= 0 ? 34 : 6;
            for (int i = 0; i < count; i++)
                ColorDust(NPC.Center + Main.rand.NextVector2Circular(NPC.width / 2f, NPC.height / 2f),
                    new Vector2(hit.HitDirection * Main.rand.NextFloat(1f, 4f), Main.rand.NextFloat(-3f, 1f)), 1.3f);
        }

        protected static bool Underground(NPCSpawnInfo s) => s.Player.ZoneRockLayerHeight || s.Player.ZoneDirtLayerHeight;
        protected static bool Safe(NPCSpawnInfo s) => !s.PlayerInTown && !s.Invasion && !s.Player.ZoneDungeon;
    }
}

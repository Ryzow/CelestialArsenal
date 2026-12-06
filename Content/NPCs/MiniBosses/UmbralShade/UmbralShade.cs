using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Items.MiniBossDrops;

namespace CelestialArsenal.Content.NPCs.MiniBosses
{
    // UMBRAL SHADE - Late Hardmode mini-boss (after all three mechanical bosses), a shadow assassin.
    // Rig: Head, Body, ArmL, Blade, Tail (separate PNGs in UmbralShade/Parts), centre anchored.
    // Attacks (all new):
    //   0 Shadow Teleport Strike   fades out, reappears behind the target and lunges
    //   1 Shadow Clones            clones surround the target and dash through it in turn
    //   2 Dark Barrage             volleys of shadow bolts (some homing)
    //   3 Ambush                   vanishes, a mark appears, bursts out of it with a ring of bolts
    //   4 Shadow Dash Combination  a chain of fast dashes, re-aiming each time
    //   5 Expanding Darkness       a void that swells into a large explosion
    [AutoloadBossHead]
    public class UmbralShade : HardmodeMiniBoss
    {
        protected override string Folder => "UmbralShade";
        protected override Locomotion Move => Locomotion.Flyer;
        protected override int AttackCount => 6;
        protected override int ColorIndex => 3;
        protected override float Speed => 3.6f * StageSpeed;
        protected override bool AnnounceSpawn => true;
        protected override int MoveTime => 66 - 11 * Stage;
        protected override bool Dashing => State == StPerform && ((AttackId == 4 && InDashWindow) || (AttackId == 0 && NPC.ai[1] >= 8f && NPC.ai[1] < 20f));

        private Vector2 dashVec = Vector2.UnitX;
        private Vector2 ambushPos;

        private int DashCount => Stage >= 2 ? 4 : 3;
        private bool InDashWindow => NPC.ai[1] % 20 < 12 && NPC.ai[1] < DashCount * 20;

        protected override float BodyAlpha
        {
            get
            {
                if (State == StWindup && (AttackId == 0 || AttackId == 3)) return 1f - 0.9f * WindProgress;
                if (State == StPerform && AttackId == 3 && NPC.ai[1] < 46f) return 0.03f;
                if (State == StPerform && AttackId == 0 && NPC.ai[1] < 8f) return 0.1f;
                return 1f;
            }
        }

        private static readonly int[] Wind = { 28, 30, 24, 26, 26, 36 };
        private static readonly int[] Dur = { 52, 96, 66, 68, 90, 90 };
        protected override int Windup(int id) => (int)(Wind[id] * (1f - 0.06f * Stage));
        protected override int Duration(int id) => (int)(Dur[id] * (1f - 0.03f * Stage));

        // ---- modular rig (parts in UmbralShade/Parts, figure 62x78 px; the blade is its own part held by the front hand)
        protected override bool FeetAnchor => false;
        protected override Vector2 Anchor => new Vector2(31f, 40f);
        protected override Vector2 Hip => new Vector2(30f, 50f);
        protected override Vector2 ShoulderF => new Vector2(40f, 36f);
        protected override Vector2 HandF => new Vector2(6f, 6f);
        protected override PartDef[] Parts => new[]
        {
            new PartDef("Tail", 3, 56, 24, 58, Slot.Back),
            new PartDef("Body", 10, 28, 30, 50, Slot.Body),
            new PartDef("ArmL", 0, 28, 16, 34, Slot.ArmL),
            new PartDef("Blade", 44, 38, 46, 42, Slot.Weapon),
            new PartDef("Head", 16, 0, 30, 27, Slot.Head),
        };

        protected override void Animate(ref Pose p)
        {
            int t = (int)NPC.ai[1];
            float e = WindProgress;
            if (State == StWindup)
            {
                switch (AttackId)
                {
                    case 0: case 3: p.Lean = L(p.Lean, -0.25f, e); p.Back = 0.5f * e; break;
                    case 2: p.ArmF = L(p.ArmF, 1.5f, e); p.ArmB = L(p.ArmB, 1.5f, e); break;
                    case 5: p.ArmF = L(p.ArmF, 2.5f, e); p.ArmB = L(p.ArmB, 2.5f, e); p.Bob -= 6f * e; break;
                    default: p.ArmF = L(p.ArmF, 1.8f, e); p.Weapon = L(0f, -0.5f, e); break;
                }
            }
            else if (State == StPerform)
            {
                switch (AttackId)
                {
                    case 0: if (t >= 8 && t < 20) { p.Lean = 0.55f; p.ArmF = -0.4f; p.Back = 0.5f; } else p.ArmF = 1.2f; break;
                    case 1: p.ArmF = p.ArmB = 1.5f; break;
                    case 2: p.ArmF = 1.5f + (float)Math.Sin(t * 0.3f) * 0.3f; p.ArmB = 1.5f; break;
                    case 3: if (t >= 46) { p.ArmF = 1.8f; p.Weapon = -0.4f; } break;
                    case 4: if (InDashWindow) { p.Lean = 0.55f; p.ArmF = -0.4f; p.Back = 0.5f; } else { p.ArmF = L(1.8f, 0f, Sm((t % 20 - 12) / 8f)); } break;
                    default: p.ArmF = p.ArmB = 2.5f; p.Bob -= 6f; break;
                }
            }
        }

        protected override void Configure()
        {
            Stats(34, 64, 16000, 38, 100, 40000f, 0f);
            NPC.boss = true;
            NPC.npcSlots = 6f;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit36;
            NPC.DeathSound = SoundID.NPCDeath39;
        }

        protected override void MarkDowned()
        {
            if (!DownedBossSystem.downedUmbralShade)
                DownedBossSystem.downedUmbralShade = true;
        }

        protected override int PickAttack(int previous)
        {
            int st = Stage;
            if (st >= 1 && previous == 3 && Main.rand.NextBool(2)) return 4;      // ambush -> dash chain
            if (st >= 2 && previous == 1 && Main.rand.NextBool(2)) return 5;      // clones -> darkness
            int[] pool = st == 0 ? new[] { 0, 2, 3 } : st == 1 ? new[] { 0, 1, 2, 3, 4 } : new[] { 0, 1, 2, 3, 4, 5 };
            int pick;
            do pick = pool[Main.rand.Next(pool.Length)]; while (pick == previous && pool.Length > 1);
            return pick;
        }

        protected override void Perform(int id, int t, Player target)
        {
            switch (id)
            {
                case 0: // Shadow Teleport Strike
                    NPC.dontTakeDamage = t < 8;
                    if (t == 0)
                    {
                        NPC.velocity = Vector2.Zero;
                        Blink(target, new Vector2(-target.direction * 230f, -30f));
                    }
                    if (t >= 8 && t < 20)
                    {
                        if (t == 8) SoundEngine.PlaySound(SoundID.Item116, NPC.Center);
                        DashTo(To(target), 17f);
                        SetContact(1.7f);
                    }
                    else if (t >= 20)
                        NPC.velocity *= 0.8f;
                    if (t == 22 || (Stage >= 2 && t == 40))
                    {
                        if (t == 40) Blink(target, new Vector2(target.direction * 230f, -40f));
                        FanOf<ShadeBoltProjectile>(To(target), 3, 0.3f, 11f, 0.8f, 0f);
                    }
                    break;

                case 1: // Shadow Clones
                    NPC.velocity *= 0.9f;
                    if (t == 0 && Server)
                    {
                        int n = 3 + (Stage >= 2 ? 1 : 0);
                        float rot = Main.rand.NextFloat(MathHelper.TwoPi);
                        for (int i = 0; i < n; i++)
                            Spawn<ShadeCloneProjectile>(target.Center + (rot + MathHelper.TwoPi * i / n).ToRotationVector2() * 320f, Vector2.Zero, 1.1f, 42f + i * 12f);
                        SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
                    }
                    break;

                case 2: // Dark Barrage
                    NPC.velocity *= 0.92f;
                    if (t == 4 || t == 24 || (Stage >= 1 && t == 44))
                    {
                        FanOf<ShadeBoltProjectile>(To(target), 7, 0.22f, 8.5f, 0.7f, 0f);
                        if (Stage >= 2)
                            FanOf<ShadeBoltProjectile>(To(target), 2, 0.5f, 6.5f, 0.7f, 1f);
                    }
                    break;

                case 3: // Ambush
                    if (t < 46)
                    {
                        NPC.dontTakeDamage = true;
                        NPC.damage = 0;
                    }
                    if (t == 0)
                    {
                        NPC.velocity = Vector2.Zero;
                        ambushPos = target.Center + target.velocity * 26f + new Vector2(Main.rand.NextFloat(-90f, 90f), -40f);
                        if (Server)
                            Spawn<DarknessBlastProjectile>(ambushPos, Vector2.Zero, 1.1f, 46f, 95f, 0f);
                    }
                    if (t == 46)
                    {
                        if (Server)
                        {
                            NPC.Center = ambushPos;
                            NPC.velocity = Vector2.Zero;
                            NPC.netUpdate = true;
                        }
                        SoundEngine.PlaySound(SoundID.Item122, ambushPos);
                        RingOf<ShadeBoltProjectile>(ambushPos, 10 + Stage * 2, 7f, 0.7f, 0f, Main.rand.NextFloat(MathHelper.TwoPi));
                    }
                    if (t > 46)
                        NPC.velocity *= 0.85f;
                    break;

                case 4: // Shadow Dash Combination
                    {
                        int w = t % 20;
                        if (t < DashCount * 20)
                        {
                            if (w == 0)
                            {
                                dashVec = To(target);
                                SoundEngine.PlaySound(SoundID.Item116, NPC.Center);
                            }
                            if (w < 12)
                            {
                                DashTo(dashVec, 16f + Stage);
                                SetContact(1.7f);
                            }
                            else
                                NPC.velocity *= 0.75f;
                        }
                        else
                            NPC.velocity *= 0.85f;
                        break;
                    }

                default: // Expanding Darkness
                    NPC.velocity *= 0.9f;
                    if (t == 0)
                    {
                        Spawn<DarknessBlastProjectile>(NPC.Center, Vector2.Zero, 1.3f, 52f, 270f, 2f);
                        SoundEngine.PlaySound(SoundID.Item15, NPC.Center);
                    }
                    if (t == 52)
                        RingOf<ShadeBoltProjectile>(NPC.Center, 14 + Stage * 2, 6.5f, 0.7f, 0f, 0.1f);
                    if (t < 52 && t % 2 == 0)
                        MB.Puff(NPC.Center + Main.rand.NextVector2CircularEdge(270f, 270f), Vector2.Zero, new Color(130, 70, 210), 1.3f);
                    break;
            }
        }


        protected override void DrawTelegraph(SpriteBatch sb, Vector2 screenPos)
        {
            if (State == StWindup && AttackId == 5)
                MB.Ring(sb, NPC.Center, 270f * WindProgress, new Color(150, 90, 230, 0) * 0.6f, 3f, 34);
        }

        public override float SpawnChance(NPCSpawnInfo s)
            => HardmodeProgression.Stage3 && !NPC.AnyNPCs(Type) && (Underground(s) || !Main.dayTime) && Safe(s) ? 0.035f : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ShadeEssence>(), 1, 4, 7));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<UmbralFang>(), 4));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ShadeCloak>(), 4));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<WispEssence>(), 1, 2, 4));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<UmbraliteBar>(), 1, 3, 6));
            npcLoot.Add(ItemDropRule.Common(ItemID.SoulofNight, 1, 3, 6));
        }
    }

    public class ShadeBoltProjectile : MBBolt
    {
        public override string Texture => MB.Dir + "UmbralShade/UmbralShadeBolt";
        protected override Color Tint => new Color(160, 100, 240);
        protected override int DebuffType => BuffID.ShadowFlame;
        protected override float Size => 1.15f;
    }

    public class DarknessBlastProjectile : MBZoneBlast
    {
        public override string Texture => MB.Dir + "UmbralShade/UmbralShadeBurst";
        protected override Color Core => new Color(210, 150, 255);
        protected override Color Edge => new Color(110, 50, 190);
        protected override int DebuffType => BuffID.ShadowFlame;
    }

    // Shadow clone: telegraphs for ai0 ticks around the target, then dashes straight through where the target was.
    public class ShadeCloneProjectile : ModProjectile
    {
        public override string Texture => MB.Dir + "UmbralShade/UmbralShade";
        private float Age { get => Projectile.localAI[0]; set => Projectile.localAI[0] = value; }
        private float Delay => Math.Max(10f, Projectile.ai[0]);

        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 48;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 220;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 0;
        }

        public override void AI()
        {
            Age++;
            Lighting.AddLight(Projectile.Center, 0.3f, 0.1f, 0.5f);
            if (Age < Delay)
            {
                Player t = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
                Projectile.spriteDirection = t.Center.X > Projectile.Center.X ? 1 : -1;
                if (Age % 4 == 0) MB.Puff(Projectile.Center + Main.rand.NextVector2Circular(16f, 24f), new Vector2(0f, -1f), new Color(130, 70, 210), 1.1f);
                // lock the dash direction on the last tick of the telegraph
                if (Age == Delay - 1f)
                    Projectile.velocity = (t.Center + t.velocity * 8f - Projectile.Center).SafeNormalize(Vector2.UnitX) * 15f;
                return;
            }
            Projectile.hostile = true;
            if (Age > Delay + 46f)
                Projectile.Kill();
            if (Age % 2 == 0)
                MB.Puff(Projectile.Center, -Projectile.velocity * 0.1f, new Color(150, 90, 230), 1.4f);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 14; i++)
                MB.Puff(Projectile.Center, Main.rand.NextVector2Circular(5f, 5f), new Color(150, 90, 230), 1.4f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            bool dashing = Age >= Delay;
            float a = dashing ? 0.85f : 0.25f + 0.4f * (Age / Delay);
            SpriteEffects fl = (dashing ? Projectile.velocity.X < 0f : Projectile.spriteDirection < 0) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(170, 110, 255, 0) * a, dashing ? Projectile.velocity.ToRotation() * 0.15f : 0f, tex.Size() / 2f, 1.1f, fl, 0);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(255, 255, 255) * (a * 0.6f), dashing ? Projectile.velocity.ToRotation() * 0.15f : 0f, tex.Size() / 2f, 1.1f, fl, 0);
            return false;
        }
    }
}

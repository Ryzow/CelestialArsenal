using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Items.Accessories;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Weapons;
using CelestialArsenal.Content.Items.MiniBossDrops;

namespace CelestialArsenal.Content.NPCs.MiniBosses
{
    // NOVA WRAITH - Mid Hardmode mini-boss (after the first mechanical boss), an unstable stellar entity.
    // Rig: Head, Body, ArmL, ArmR, Tail (separate PNGs in NovaWraith/Parts), centre anchored.
    // Attacks (all new):
    //   0 Nova Explosion       charged stellar detonation followed by a ring of stars
    //   1 Stellar Beam         telegraphed sweeping energy beam
    //   2 Teleport Strike      dissolves, reappears next to the target and lunges
    //   3 Homing Stars         waves of seeking star projectiles
    //   4 Energy Burst         multi-directional rings of energy
    //   5 Stellar Field        a pentagon of delayed star explosions around the target
    [AutoloadBossHead]
    public class NovaWraith : HardmodeMiniBoss
    {
        protected override string Folder => "NovaWraith";
        protected override Locomotion Move => Locomotion.Flyer;
        protected override int AttackCount => 6;
        protected override int ColorIndex => 9;
        protected override float Speed => 3.8f * StageSpeed;
        protected override bool AnnounceSpawn => true;
        protected override int MoveTime => 68 - 11 * Stage;
        protected override bool Dashing => State == StPerform && AttackId == 2 && NPC.ai[1] >= 14f && NPC.ai[1] < 30f;
        protected override float BodyAlpha
        {
            get
            {
                if (State == StWindup && AttackId == 2) return 1f - 0.85f * WindProgress;
                if (State == StPerform && AttackId == 2 && NPC.ai[1] < 14f) return 0.12f;
                return 1f;
            }
        }

        private static readonly int[] Wind = { 36, 30, 30, 26, 24, 34 };
        private static readonly int[] Dur = { 78, 96, 40, 76, 60, 100 };
        protected override int Windup(int id) => (int)(Wind[id] * (1f - 0.06f * Stage));
        protected override int Duration(int id) => (int)(Dur[id] * (1f - 0.04f * Stage));

        // ---- modular rig (parts in NovaWraith/Parts, figure 95x82 px)
        protected override bool FeetAnchor => false;
        protected override Vector2 Anchor => new Vector2(48f, 41f);
        protected override Vector2 Hip => new Vector2(48f, 46f);
        protected override PartDef[] Parts => new[]
        {
            new PartDef("Tail", 9, 57, 46, 58, Slot.Back),
            new PartDef("ArmL", 0, 14, 34, 26, Slot.ArmL),
            new PartDef("Body", 24, 14, 48, 46, Slot.Body),
            new PartDef("ArmR", 64, 26, 66, 34, Slot.ArmR),
            new PartDef("Head", 30, 0, 50, 22, Slot.Head),
        };

        protected override void Animate(ref Pose p)
        {
            int t = (int)NPC.ai[1];
            float e = WindProgress;
            if (State == StWindup)
            {
                switch (AttackId)
                {
                    case 0: case 3: p.ArmF = L(p.ArmF, -0.5f, e); p.ArmB = L(p.ArmB, -0.5f, e); p.Bob -= 4f * e; break;      // gather energy
                    case 1: case 4: p.ArmF = L(p.ArmF, 1.9f, e); p.ArmB = L(p.ArmB, 1.9f, e); break;
                    case 2: p.Lean = L(p.Lean, -0.3f, e); p.Back = 0.4f * e; break;
                    default: p.ArmF = L(p.ArmF, 2.4f, e); p.ArmB = L(p.ArmB, 2.4f, e); p.Bob -= 6f * e; break;
                }
            }
            else if (State == StPerform)
            {
                switch (AttackId)
                {
                    case 0: p.ArmF = p.ArmB = t < 46 ? -0.5f : 2.2f; break;
                    case 1: p.ArmF = p.ArmB = 1.6f; break;
                    case 2: if (t >= 14 && t < 30) { p.Lean = 0.55f; p.ArmF = p.ArmB = -0.3f; p.Back = 0.5f; } break;
                    case 3: p.ArmF = 1.4f + (float)Math.Sin(t * 0.3f) * 0.3f; p.ArmB = 1.4f - (float)Math.Sin(t * 0.3f) * 0.3f; break;
                    case 4: p.ArmF = 1.9f + (float)Math.Sin(t * 0.5f) * 0.4f; p.ArmB = 1.9f - (float)Math.Sin(t * 0.5f) * 0.4f; break;
                    default: p.ArmF = p.ArmB = 2.4f; p.Bob -= 6f; break;
                }
            }
        }

        protected override void Configure()
        {
            Stats(44, 56, 11000, 32, 85, 30000f, 0f);
            NPC.boss = true;
            NPC.npcSlots = 6f;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit36;
            NPC.DeathSound = SoundID.NPCDeath6;
        }

        protected override void MarkDowned()
        {
            if (!DownedBossSystem.downedNovaWraith)
                DownedBossSystem.downedNovaWraith = true;
        }

        protected override int PickAttack(int previous)
        {
            int st = Stage;
            if (st >= 1 && previous == 2 && Main.rand.NextBool(2)) return 4;   // teleport strike -> burst
            if (st >= 2 && previous == 5 && Main.rand.NextBool(2)) return 3;   // field -> homing stars
            int[] pool = st == 0 ? new[] { 0, 1, 3 } : st == 1 ? new[] { 0, 1, 2, 3, 4 } : new[] { 0, 1, 2, 3, 4, 5 };
            int pick;
            do pick = pool[Main.rand.Next(pool.Length)]; while (pick == previous && pool.Length > 1);
            return pick;
        }

        protected override void Perform(int id, int t, Player target)
        {
            NPC.velocity *= id == 2 ? 1f : 0.92f;
            switch (id)
            {
                case 0: // Nova Explosion
                    if (t == 0)
                    {
                        Spawn<NovaBlastProjectile>(NPC.Center, Vector2.Zero, 1.2f, 46f, 195f, 0f);
                        SoundEngine.PlaySound(SoundID.Item15, NPC.Center);
                    }
                    if (Stage >= 2 && t == 10)
                        Spawn<NovaBlastProjectile>(target.Center, Vector2.Zero, 1.0f, 36f, 125f, 0f);
                    if (t == 46)
                        RingOf<NovaOrbProjectile>(NPC.Center, 12 + Stage * 2, 6.5f, 0.75f, 0f, Main.rand.NextFloat(MathHelper.TwoPi));
                    break;

                case 1: // Stellar Beam
                    if (t == 0)
                    {
                        float a = (target.Center - NPC.Center).ToRotation();
                        float sweep = (Stage >= 2 ? 0.017f : 0.012f) * (target.Center.X > NPC.Center.X ? 1f : -1f);
                        Spawn<NovaBeamProjectile>(NPC.Center, Vector2.Zero, 1.2f, a - sweep * 18f, sweep, NPC.whoAmI);
                    }
                    NPC.velocity *= 0.85f;
                    break;

                case 2: // Teleport Strike
                    if (t == 0)
                        NPC.velocity = Vector2.Zero;
                    if (t == 10)
                        Blink(target, new Vector2(250f, -70f));
                    if (t >= 14 && t < 30)
                    {
                        if (t == 14) SoundEngine.PlaySound(SoundID.Item116, NPC.Center);
                        DashTo(To(target), 16f + Stage);
                        SetContact(1.7f);
                        if (t % 5 == 0)
                            Spawn<NovaOrbProjectile>(NPC.Center, Vector2.Zero, 0.6f, 0f);
                    }
                    else if (t >= 30)
                        NPC.velocity *= 0.8f;
                    break;

                case 3: // Homing Stars
                    if (t == 4 || (Stage >= 1 && t == 28) || (Stage >= 3 && t == 50))
                        FanOf<NovaOrbProjectile>(To(target), 5, 0.42f, 6.5f, 0.75f, 1f);
                    break;

                case 4: // Energy Burst: multi-directional rings
                    if (t == 4 || t == 22 || (Stage >= 1 && t == 40))
                        RingOf<NovaOrbProjectile>(NPC.Center, 16, t == 40 ? 5f : 6.2f, 0.7f, 0f, t == 22 ? MathHelper.Pi / 16f : 0f);
                    break;

                default: // Stellar Field
                    if (t == 0 && Server)
                    {
                        float rot = Main.rand.NextFloat(MathHelper.TwoPi);
                        for (int i = 0; i < 5; i++)
                            Spawn<NovaBlastProjectile>(target.Center + (rot + MathHelper.TwoPi * i / 5f).ToRotationVector2() * 230f, Vector2.Zero, 1.0f, 56f + i * 4f, 118f, 0f);
                        if (Stage >= 2)
                            Spawn<NovaBlastProjectile>(target.Center, Vector2.Zero, 1.1f, 84f, 150f, 0f);
                        SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
                    }
                    if (Stage >= 2 && t == 62)
                        FanOf<NovaOrbProjectile>(To(target), 4, 0.5f, 6f, 0.7f, 1f);
                    break;
            }
        }


        protected override void DrawTelegraph(SpriteBatch sb, Vector2 screenPos)
        {
            if (State != StWindup)
                return;
            float k = WindProgress;
            Color c = new Color(190, 140, 255, 0) * (0.3f + 0.55f * k);
            if (AttackId == 0)
                MB.Ring(sb, NPC.Center, 195f * k, c, 3f, 34);
            if (AttackId == 5)
                MB.Ring(sb, NPC.Center, 60f * (1f - k) + 20f, c, 3f, 16);
        }

        public override float SpawnChance(NPCSpawnInfo s)
            => HardmodeProgression.Stage2 && !NPC.AnyNPCs(Type) && (s.Player.ZoneSkyHeight || (!Main.dayTime && s.Player.ZoneOverworldHeight)) && Safe(s) ? 0.04f : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<WraithStardust>(), 1, 4, 7));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<NovaSeekerStaff>(), 4));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<NovaHeartCore>(), 4));
            npcLoot.Add(ItemDropRule.Common(ItemID.FallenStar, 1, 4, 8));
            npcLoot.Add(ItemDropRule.Common(ItemID.SoulofSight, 1, 3, 6));
            LeadingConditionRule post = new LeadingConditionRule(new PostGolemDropCondition());
            post.OnSuccess(ItemDropRule.Common(ModContent.ItemType<StellarCore>(), 4));
            post.OnSuccess(ItemDropRule.OneFromOptions(5, ModContent.ItemType<AstraliteSentinelStaff>(),
                ModContent.ItemType<AstraliteEmblem>(), ModContent.ItemType<AstraliteGreatsword>()));
            npcLoot.Add(post);
        }
    }

    public class NovaOrbProjectile : MBBolt
    {
        public override string Texture => MB.Dir + "NovaWraith/NovaWraithOrb";
        protected override Color Tint => new Color(170, 120, 255);
        protected override bool AlignToVelocity => false;
        protected override int DebuffType => BuffID.Weak;
        public override void SetDefaults() { base.SetDefaults(); Projectile.timeLeft = 170; }
    }

    public class NovaBlastProjectile : MBZoneBlast
    {
        public override string Texture => MB.Dir + "NovaWraith/NovaWraithBurst";
        protected override Color Core => new Color(235, 210, 255);
        protected override Color Edge => new Color(130, 80, 240);
        protected override int DebuffType => BuffID.Weak;
    }

    public class NovaBeamProjectile : MBLineBeam
    {
        public override string Texture => MB.Dir + "NovaWraith/NovaWraithBurst";
        protected override Color Core => new Color(230, 205, 255);
        protected override Color Edge => new Color(120, 70, 235);
        protected override float Length => 1100f;
    }
}

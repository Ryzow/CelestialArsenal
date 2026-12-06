using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.Accessories;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Items.MiniBossDrops;

namespace CelestialArsenal.Content.NPCs.MiniBosses
{
    // FROSTLIGHT SENTINEL - Mid Hardmode mini-boss (after the first mechanical boss, matching its Auroracite drops), a frozen celestial spear-knight. Spawns in the Snow biome.
    // Rig: Head, Body, ArmL, ArmR, LegL, LegR and the Spear (separate PNGs in FrostlightSentinel/Parts).
    // Attacks (all new):
    //   0 Frost Volley       barrage of ice shards
    //   1 Freezing Nova      delayed freezing explosion followed by a ring of shards
    //   2 Icefall            marked ground, falling ice formations
    //   3 Frost Beam         telegraphed sweeping beam
    //   4 Glacial Seekers    slow homing ice shards
    //   5 Frozen Ground      short dash, then spikes erupt along the ground
    [AutoloadBossHead]
    public class FrostlightSentinel : HardmodeMiniBoss
    {
        protected override string Folder => "FrostlightSentinel";
        protected override Locomotion Move => Locomotion.Walker;
        protected override int AttackCount => 6;
        protected override int ColorIndex => 6;
        protected override float Speed => 2.7f * StageSpeed;
        protected override float PreferredRange => 300f;
        protected override bool AnnounceSpawn => true;
        protected override int MoveTime => 72 - 12 * Stage;
        protected override bool Dashing => State == StPerform && AttackId == 5 && NPC.ai[1] < 14f;

        private static readonly int[] Wind = { 26, 38, 30, 24, 28, 30 };
        private static readonly int[] Dur = { 60, 66, 84, 90, 64, 70 };
        protected override int Windup(int id) => (int)(Wind[id] * (1f - 0.06f * Stage));
        protected override int Duration(int id) => (int)(Dur[id] * (1f - 0.04f * Stage));

        // ---- modular rig (parts in FrostlightSentinel/Parts, figure 57x88 px; the spear is its own part)
        protected override bool FeetAnchor => true;
        protected override Vector2 Anchor => new Vector2(28f, 88f);
        protected override Vector2 Hip => new Vector2(28f, 56f);
        protected override Vector2 ShoulderF => new Vector2(47f, 26f);
        protected override Vector2 HandF => new Vector2(2f, 32f);
        protected override PartDef[] Parts => new[]
        {
            new PartDef("LegL", 11, 50, 20, 54, Slot.LegL),
            new PartDef("LegR", 27, 50, 34, 54, Slot.LegR),
            new PartDef("Body", 5, 22, 28, 56, Slot.Body),
            new PartDef("ArmL", 0, 21, 9, 26, Slot.ArmL),
            new PartDef("Spear", 0, 0, 12, 7, Slot.Weapon),
            new PartDef("ArmR", 42, 20, 47, 26, Slot.ArmR),
            new PartDef("Head", 8, 0, 28, 22, Slot.Head),
        };

        protected override void Animate(ref Pose p)
        {
            int t = (int)NPC.ai[1];
            float e = WindProgress;
            p.Weapon = 0.3f;
            if (State == StWindup)
            {
                switch (AttackId)
                {
                    case 0: case 4: p.ArmF = L(p.ArmF, 1.3f, e); p.Weapon = L(0.3f, -0.1f, e); break;
                    case 1: case 2: p.ArmF = L(p.ArmF, 2.7f, e); p.ArmB = L(p.ArmB, 1.2f, e); p.Weapon = L(0.3f, -1.1f, e); p.Lean = L(p.Lean, -0.1f, e); break;
                    case 3: p.ArmF = L(p.ArmF, 1.5f, e); p.Weapon = -0.15f * e; break;
                    default: p.Bob += 6f * e; p.Lean = L(p.Lean, 0.4f, e); p.ArmF = L(p.ArmF, 0.9f, e); break;
                }
            }
            else if (State == StPerform)
            {
                switch (AttackId)
                {
                    case 0: p.ArmF = 1.3f + (float)Math.Sin(t * 0.45f) * 0.12f; p.Weapon = -0.1f; break;
                    case 1: { float q = Sm((t - 40) / 6f); p.ArmF = L(2.7f, 0.2f, q); p.ArmB = L(1.2f, 0.2f, q); p.Weapon = L(-1.1f, 0.4f, q); p.Bob += 4f * q; break; }
                    case 2: { float q = Sm(t / 10f); p.ArmF = L(2.7f, 1.0f, q); p.Weapon = L(-1.1f, 0f, q); break; }
                    case 3: p.ArmF = 1.5f; p.Weapon = -0.15f; break;
                    case 4: p.ArmF = 1.2f + (float)Math.Sin(t * 0.3f) * 0.15f; p.Weapon = -0.05f; break;
                    default:
                        if (t < 14) { p.Lean = 0.5f; p.ArmF = 0.9f; p.Weapon = -0.2f; p.LegF = 0.6f * (float)Math.Sin(t * 0.8f); p.LegB = -p.LegF; }
                        else { float q = Sm((t - 16) / 6f); p.ArmF = L(0.9f, 0.1f, q); p.Weapon = L(-0.2f, 0.8f, q); p.Bob += 5f * q; p.Lean = 0.3f * q; }
                        break;
                }
            }
        }

        protected override void Configure()
        {
            Stats(40, 84, 8200, 28, 70, 25000f, 0f);
            NPC.boss = true;
            NPC.npcSlots = 6f;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath7;
        }

        protected override void MarkDowned()
        {
            if (!DownedBossSystem.downedFrostlightSentinel)
                DownedBossSystem.downedFrostlightSentinel = true;
        }

        protected override int PickAttack(int previous)
        {
            int st = Stage;
            if (st >= 1 && previous == 5 && Main.rand.NextBool(2)) return 2;       // frozen ground -> icefall
            if (st >= 2 && previous == 1 && Main.rand.NextBool(2)) return 4;       // nova -> seekers
            int[] pool = st == 0 ? new[] { 0, 2, 3 } : st == 1 ? new[] { 0, 1, 2, 3, 4 } : new[] { 0, 1, 2, 3, 4, 5 };
            int pick;
            do pick = pool[Main.rand.Next(pool.Length)]; while (pick == previous && pool.Length > 1);
            return pick;
        }

        protected override void Perform(int id, int t, Player target)
        {
            Vector2 aimDir = To(target);
            Vector2 hand = NPC.Center + new Vector2(Dir * 30f, -14f);
            NPC.velocity.X *= id == 5 && t < 14 ? 1f : 0.9f;
            switch (id)
            {
                case 0: // Frost Volley
                    if (t == 6 || t == 22 || (Stage >= 2 && t == 38))
                    {
                        for (int i = 0; i < 5 + (Stage >= 3 ? 2 : 0); i++)
                        {
                            float a = (i - (4 + (Stage >= 3 ? 2 : 0)) * 0.5f) * 0.2f;
                            Spawn<IceShardProjectile>(hand, aimDir.RotatedBy(a) * 9.5f, 0.75f, 0f);
                        }
                        SoundEngine.PlaySound(SoundID.Item30, NPC.Center);
                    }
                    break;

                case 1: // Freezing Nova
                    if (t == 0)
                    {
                        Spawn<FrostBlastProjectile>(NPC.Center, Vector2.Zero, 1.1f, 40f, 175f, 0f);
                        SoundEngine.PlaySound(SoundID.Item28, NPC.Center);
                    }
                    if (t == 40)
                        RingOf<IceShardProjectile>(NPC.Center, 10 + Stage * 2, 6.5f, 0.7f, 0f, Main.rand.NextFloat(MathHelper.TwoPi));
                    if (Stage >= 3 && t == 56)
                        RingOf<IceShardProjectile>(NPC.Center, 14, 5.5f, 0.7f, 0f, 0.2f);
                    break;

                case 2: // Icefall: ground marks + falling ice formations that land together with the marks
                    if (t == 0 && Server)
                    {
                        int n = 4 + Stage;
                        float y = target.Bottom.Y - 64f;
                        for (int i = 0; i < n; i++)
                        {
                            float x = target.Center.X + (i == 0 ? target.velocity.X * 16f : (i - n * 0.5f) * 120f + Main.rand.NextFloat(-30f, 30f));
                            Vector2 g = Ground(x, y);
                            int delay = 50 + i * 5;
                            Spawn<FrostBlastProjectile>(g, Vector2.Zero, 1.0f, delay, 75f, 0f);
                            Spawn<IceShardProjectile>(g + new Vector2(0f, -delay * 11f), new Vector2(0f, 11f), 0.7f, 0f);
                        }
                        SoundEngine.PlaySound(SoundID.Item120, NPC.Center);
                    }
                    break;

                case 3: // Frost Beam
                    if (t == 0)
                    {
                        float a = (target.Center - NPC.Center).ToRotation();
                        float sweep = (Stage >= 2 ? 0.014f : 0.01f) * (target.Center.X > NPC.Center.X ? 1f : -1f);
                        Spawn<FrostBeamProjectile>(NPC.Center, Vector2.Zero, 1.1f, a - sweep * 16f, sweep, NPC.whoAmI);
                    }
                    NPC.velocity.X = 0f;
                    break;

                case 4: // Glacial Seekers
                    if (t == 4 || t == 26 || (Stage >= 2 && t == 44))
                        FanOf<IceShardProjectile>(aimDir, 4, 0.5f, 6.2f, 0.7f, 1f);
                    break;

                default: // Frozen Ground
                    if (t == 0)
                        NPC.direction = NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
                    if (t < 14)
                    {
                        NPC.velocity.X = Dir * 9f;
                        SetContact(1.5f);
                        if (NPC.collideX && Grounded) NPC.velocity.Y = -7f;
                    }
                    if (t == 18)
                    {
                        SoundEngine.PlaySound(SoundID.Item50, NPC.Center);
                        int count = 7 + Stage;
                        for (int side = Stage >= 2 ? -1 : Dir; side <= (Stage >= 2 ? 1 : Dir); side += 2)
                            for (int i = 1; i <= count; i++)
                                Spawn<IceSpikeProjectile>(Ground(NPC.Center.X + side * i * 82f, NPC.Bottom.Y - 40f), Vector2.Zero, 0.95f, 14f + i * 5f, 34f, 1f);
                    }
                    break;
            }
        }


        protected override void DrawTelegraph(SpriteBatch sb, Vector2 screenPos)
        {
            if (State != StWindup)
                return;
            float k = WindProgress;
            Color c = new Color(150, 220, 255, 0) * (0.35f + 0.5f * k);
            if (AttackId == 1)
                MB.Ring(sb, NPC.Center, 175f * k, c, 3f, 30);
            if (AttackId == 5)
                MB.Line(sb, NPC.Bottom + new Vector2(0f, -8f), NPC.Bottom + new Vector2(Dir * 640f, -8f), c, 3f + 3f * k);
        }

        public override float SpawnChance(NPCSpawnInfo s)
            => HardmodeProgression.Stage2 && !NPC.AnyNPCs(Type) && s.Player.ZoneSnow && (s.Player.ZoneOverworldHeight || Underground(s)) && Safe(s) ? 0.045f : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SentinelPrism>(), 1, 4, 7));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AuroraciteBar>(), 1, 3, 5));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrostlightGlaive>(), 4));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RimeguardCharm>(), 4));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AuroracitePrism>(), 6));
            npcLoot.Add(ItemDropRule.Common(ItemID.SoulofSight, 1, 2, 4));
        }
    }

    // Ice shard: ai0 0 straight, 1 homing, 3 falling
    public class IceShardProjectile : MBBolt
    {
        public override string Texture => MB.Dir + "FrostlightSentinel/FrostlightSentinelBolt";
        protected override Color Tint => new Color(120, 205, 255);
        protected override int DebuffType => BuffID.Frostburn2;
        protected override float Size => 1.1f;
    }

    public class FrostBlastProjectile : MBZoneBlast
    {
        public override string Texture => MB.Dir + "FrostlightSentinel/FrostlightSentinelBurst";
        protected override Color Core => new Color(200, 240, 255);
        protected override Color Edge => new Color(70, 170, 255);
        protected override int DebuffType => BuffID.Frostburn2;
    }

    // Spike erupting from the ground (ai2 = 1 column)
    public class IceSpikeProjectile : MBZoneBlast
    {
        public override string Texture => MB.Dir + "FrostlightSentinel/FrostlightSentinelBurst";
        protected override Color Core => new Color(220, 245, 255);
        protected override Color Edge => new Color(90, 190, 255);
        protected override int DebuffType => BuffID.Chilled;
        protected override float ColumnHeight => 170f;
    }

    public class FrostBeamProjectile : MBLineBeam
    {
        public override string Texture => MB.Dir + "FrostlightSentinel/FrostlightSentinelBurst";
        protected override Color Core => new Color(190, 240, 255);
        protected override Color Edge => new Color(60, 160, 255);
        protected override int DebuffType => BuffID.Chilled;
        protected override float Length => 900f;
    }
}

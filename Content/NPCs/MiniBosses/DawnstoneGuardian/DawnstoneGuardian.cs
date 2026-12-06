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
using CelestialArsenal.Content.Items.Relics;

namespace CelestialArsenal.Content.NPCs.MiniBosses
{
    // DAWNSTONE GUARDIAN - Early Hardmode mini-boss, an ancient solar golem. Summoned with the Dawnstone Idol (daytime, Hardmode).
    // Rig: Head, Body, ArmL, ArmR, LegL, LegR (separate PNGs in DawnstoneGuardian/Parts).
    // Attacks (all new):
    //   0 Solar Slam        heavy ground slam: blast under the boss + two ground shockwaves
    //   1 Flare Barrage     lobbed burning orbs that land around the target
    //   2 Dawn Beam         telegraphed solar beam that sweeps across the target
    //   3 Sunburst          delayed solar explosions marked on the ground
    //   4 Ember Rain        energy barrage falling from above the arena
    //   5 Guardian Charge   shielded run at the target that ends with a slam
    // Stages: 100-70 normal | 70-40 charge + beam unlock, combos | 40-20 faster, ember rain | 20-0 everything, wider patterns
    [AutoloadBossHead]
    public class DawnstoneGuardian : HardmodeMiniBoss
    {
        protected override string Folder => "DawnstoneGuardian";
        protected override Locomotion Move => Locomotion.Walker;
        protected override int AttackCount => 6;
        protected override int ColorIndex => 0;
        protected override float Speed => 2.5f * StageSpeed;
        protected override int MoveTime => 74 - 12 * Stage;
        protected override bool Dashing => State == StPerform && AttackId == 5 && NPC.ai[1] < 30f;

        private static readonly int[] Wind = { 34, 28, 22, 30, 30, 36 };
        private static readonly int[] Dur = { 52, 46, 96, 78, 84, 60 };
        protected override int Windup(int id) => (int)(Wind[id] * (1f - 0.06f * Stage));
        protected override int Duration(int id) => (int)(Dur[id] * (1f - 0.04f * Stage));

        // ---- modular rig (parts in DawnstoneGuardian/Parts, figure 80x96 px)
        protected override bool FeetAnchor => true;
        protected override Vector2 Anchor => new Vector2(40f, 96f);
        protected override Vector2 Hip => new Vector2(40f, 66f);
        protected override PartDef[] Parts => new[]
        {
            new PartDef("LegL", 10, 62, 28, 66, Slot.LegL),
            new PartDef("LegR", 38, 62, 46, 66, Slot.LegR),
            new PartDef("Body", 17, 10, 40, 66, Slot.Body),
            new PartDef("ArmL", 0, 14, 22, 26, Slot.ArmL),
            new PartDef("ArmR", 55, 8, 58, 26, Slot.ArmR),
            new PartDef("Head", 24, 0, 42, 24, Slot.Head),
        };

        // The pose always matches the action: raised fists for slams, a thrust for the beam, a crouch for the charge.
        protected override void Animate(ref Pose p)
        {
            int t = (int)NPC.ai[1];
            float e = WindProgress;
            if (State == StWindup)
            {
                switch (AttackId)
                {
                    case 0: case 4: p.ArmF = L(p.ArmF, 2.8f, e); p.ArmB = L(p.ArmB, 2.8f, e); p.Lean = L(p.Lean, -0.12f, e); p.Bob += 3f * e; break;
                    case 1: p.ArmF = L(p.ArmF, 2.2f, e); p.ArmB = L(p.ArmB, 0.5f, e); break;
                    case 2: p.ArmF = L(p.ArmF, 1.55f, e); p.Lean = L(p.Lean, -0.05f, e); break;
                    case 3: p.ArmF = L(p.ArmF, 2.4f, e); p.ArmB = L(p.ArmB, 2.4f, e); break;
                    default: p.Bob += 7f * e; p.Lean = L(p.Lean, 0.35f, e); p.ArmF = L(p.ArmF, -0.6f, e); p.ArmB = L(p.ArmB, -0.6f, e); p.LegF = 0.25f * e; p.LegB = -0.25f * e; break;
                }
            }
            else if (State == StPerform)
            {
                switch (AttackId)
                {
                    case 0: { float q = Sm((t - 6) / 6f); p.ArmF = L(2.8f, -0.2f, q); p.ArmB = L(2.8f, -0.2f, q); p.Bob += 5f * q; p.Lean = 0.2f * q; break; }
                    case 1: p.ArmF = t < 14 ? 2.2f : L(2.2f, 0.4f, Sm((t - 14) / 8f)); break;
                    case 2: p.ArmF = 1.55f; p.Lean = -0.05f; break;
                    case 3: { float q = Sm((t - 6) / 8f); p.ArmF = L(2.4f, 0.2f, q); p.ArmB = L(2.4f, 0.2f, q); p.Bob += 3f * q; break; }
                    case 4: p.ArmF = 2.7f + (float)Math.Sin(t * 0.3f) * 0.2f; p.ArmB = 2.7f - (float)Math.Sin(t * 0.3f) * 0.2f; break;
                    default:
                        if (t < 30)
                        {
                            p.Lean = 0.45f; p.ArmF = p.ArmB = -0.7f;
                            p.LegF = 0.5f * (float)Math.Sin(t * 0.6f); p.LegB = -p.LegF;
                            p.LiftF = Math.Max(0f, p.LegF) * 8f; p.LiftB = Math.Max(0f, p.LegB) * 8f;
                        }
                        else { p.Bob += 5f; p.Lean = 0.2f; }
                        break;
                }
            }
        }

        protected override void Configure()
        {
            Stats(56, 92, 7200, 18, 52, Item.buyPrice(gold: 6), 0f);
            NPC.boss = true;
            NPC.npcSlots = 8f;
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath14;
        }

        protected override void MarkDowned()
        {
            if (!DownedBossSystem.downedDawnstoneGuardian)
                DownedBossSystem.downedDawnstoneGuardian = true;
        }

        // ---------------------------------------------------------------- selection with combos
        protected override int PickAttack(int previous)
        {
            int st = Stage;
            if (st >= 1 && previous == 5 && Main.rand.NextBool(2)) return 0;      // charge -> slam
            if (st >= 2 && previous == 2 && Main.rand.NextBool(2)) return 4;      // beam -> ember rain
            if (st >= 3 && previous == 0 && Main.rand.NextBool(3)) return 3;       // slam -> sunburst
            int[] pool = st == 0 ? new[] { 0, 1, 3 } : st == 1 ? new[] { 0, 1, 2, 3, 5 } : new[] { 0, 1, 2, 3, 4, 5 };
            int pick;
            do pick = pool[Main.rand.Next(pool.Length)]; while (pick == previous && pool.Length > 1);
            return pick;
        }

        private static Vector2 Lob(Vector2 from, Vector2 to, float ticks, float g = 0.17f)
            => new Vector2((to.X - from.X) / ticks, (to.Y - from.Y) / ticks - g * ticks * 0.5f);

        // ---------------------------------------------------------------- attacks
        protected override void Perform(int id, int t, Player target)
        {
            Vector2 feet = NPC.Bottom + new Vector2(0f, -8f);
            NPC.velocity.X *= id == 5 ? 1f : 0.9f;
            switch (id)
            {
                case 0: // Solar Slam
                    if (t == 8)
                    {
                        SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                        MB.Shake(NPC.Center, 9f, 16);
                        Spawn<SolarBlastProjectile>(feet, Vector2.Zero, 1.0f, 3f, 120f, 0f);
                        float sp = 7f + Stage;
                        Spawn<GuardianShockwaveProjectile>(feet + new Vector2(30f, 0f), new Vector2(sp, 0f), 0.8f, 7f);
                        Spawn<GuardianShockwaveProjectile>(feet + new Vector2(-30f, 0f), new Vector2(-sp, 0f), 0.8f, 7f);
                        if (Stage >= 2)
                        {
                            Spawn<GuardianShockwaveProjectile>(feet + new Vector2(30f, 0f), new Vector2(sp * 1.5f, 0f), 0.8f, 7f);
                            Spawn<GuardianShockwaveProjectile>(feet + new Vector2(-30f, 0f), new Vector2(-sp * 1.5f, 0f), 0.8f, 7f);
                        }
                        for (int i = 0; i < 22; i++)
                            ColorDust(feet + new Vector2(Main.rand.NextFloat(-40f, 40f), 0f), new Vector2(Main.rand.NextFloat(-6f, 6f), -Main.rand.NextFloat(1f, 6f)), 1.7f);
                    }
                    if (t == 8 && Stage >= 3 && Server)
                        for (int i = -2; i <= 2; i += 4)
                            Spawn<SolarBlastProjectile>(Ground(target.Center.X + i * 70f, target.Bottom.Y - 64f), Vector2.Zero, 0.9f, 40f, 90f, 0f);
                    break;

                case 1: // Flare Barrage: burning orbs lobbed in an arc to land around the target
                    {
                        int waves = Stage >= 2 ? 2 : 1;
                        if (t == 4 || (waves == 2 && t == 26))
                        {
                            int n = 3 + Stage;
                            Vector2 from = NPC.Center + new Vector2(Dir * 24f, -26f);
                            for (int i = 0; i < n; i++)
                            {
                                Vector2 to = target.Center + new Vector2((i - (n - 1) * 0.5f) * 90f, 20f);
                                Spawn<SolarOrbProjectile>(from, Lob(from, to, 38f + i * 4f), 0.8f, 2f);
                            }
                            SoundEngine.PlaySound(SoundID.Item34, NPC.Center);
                        }
                        break;
                    }

                case 2: // Dawn Beam
                    if (t == 0)
                    {
                        float a = (target.Center - NPC.Center).ToRotation();
                        float sweep = (Stage >= 2 ? 0.016f : 0.011f) * (target.Center.X > NPC.Center.X ? 1f : -1f);
                        if (Server)
                            Spawn<SolarBeamProjectile>(NPC.Center, Vector2.Zero, 1.15f, a - sweep * 18f, sweep, NPC.whoAmI);
                    }
                    NPC.velocity.X = 0f;
                    break;

                case 3: // Sunburst: solar explosions marked on the ground
                    if (t == 0 && Server)
                    {
                        int n = 3 + Stage;
                        float y = target.Bottom.Y - 64f;
                        Spawn<SolarBlastProjectile>(Ground(target.Center.X + target.velocity.X * 18f, y), Vector2.Zero, 1.1f, 52f, 110f, 0f);
                        for (int i = 1; i < n; i++)
                        {
                            float side = i % 2 == 0 ? 1f : -1f;
                            Spawn<SolarBlastProjectile>(Ground(target.Center.X + side * (110f + 70f * (i / 2)), y), Vector2.Zero, 1.0f, 58f + i * 5f, 100f, 0f);
                        }
                        SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
                    }
                    break;

                case 4: // Ember Rain: falling energy barrage from above
                    if (t >= 6 && t < 66 && t % (Stage >= 3 ? 3 : 4) == 0 && Server)
                    {
                        float x = target.Center.X + Main.rand.NextFloat(-420f, 420f);
                        Spawn<SolarOrbProjectile>(new Vector2(x, target.Center.Y - 560f), new Vector2(Main.rand.NextFloat(-0.8f, 0.8f), 5.5f), 0.75f, 3f);
                    }
                    break;

                default: // Guardian Charge
                    if (t == 0)
                    {
                        NPC.direction = NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
                        SoundEngine.PlaySound(SoundID.Item116, NPC.Center);
                    }
                    if (t < 30)
                    {
                        NPC.velocity.X = Dir * (8.5f + Stage * 1.2f);
                        SetContact(1.7f);
                        if (NPC.collideX && Grounded)
                            NPC.velocity.Y = -8f;
                        if (t % 2 == 0)
                            ColorDust(feet + new Vector2(Main.rand.NextFloat(-24f, 24f), -Main.rand.NextFloat(0f, 30f)), new Vector2(-Dir * 2f, -1f), 1.5f);
                    }
                    else
                    {
                        NPC.velocity.X *= 0.8f;
                    }
                    if (t == 32)
                    {
                        MB.Shake(NPC.Center, 6f, 12);
                        Spawn<SolarBlastProjectile>(feet, Vector2.Zero, 0.9f, 2f, 105f, 0f);
                    }
                    break;
            }
        }

        // ---------------------------------------------------------------- animation: the sprite always matches the action

        protected override void DrawTelegraph(SpriteBatch sb, Vector2 screenPos)
        {
            if (State != StWindup)
                return;
            float k = WindProgress;
            Color c = new Color(255, 190, 70, 0) * (0.35f + 0.5f * k);
            Vector2 feet = NPC.Bottom + new Vector2(0f, -6f);
            if (AttackId == 0)
                MB.Ring(sb, feet, 60f + 70f * k, c, 3f, 24);
            else if (AttackId == 5)
                MB.Line(sb, feet, feet + new Vector2(Dir * 520f, 0f), c, 3f + 3f * k);
        }

        // ---------------------------------------------------------------- spawn / loot
        public override float SpawnChance(NPCSpawnInfo s) => 0f;   // only the Dawnstone Idol summons it

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<GuardianSunstone>(), 1, 4, 7));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<GuardianCore>(), 1, 2, 3));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<DawnforgedMaul>(), 4));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SolarAegisRing>(), 4));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<DawnShard>(), 1, 8, 12));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<DawnstoneBand>(), 5));
            npcLoot.Add(ItemDropRule.Common(ItemID.GreaterHealingPotion, 1, 5, 10));
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<DawnstoneGuardianRelic>()));
        }
    }

    // ---------------------------------------------------------------- projectiles
    // Burning orb (ai0: 2 lob, 3 falling). Leaves a blast where it lands.
    public class SolarOrbProjectile : MBBolt
    {
        public override string Texture => MB.Dir + "DawnstoneGuardian/DawnstoneGuardianOrb";
        protected override Color Tint => new Color(255, 170, 50);
        protected override int DebuffType => BuffID.OnFire3;
        protected override bool AlignToVelocity => false;
        protected override int BlastType => ModContent.ProjectileType<SolarBlastProjectile>();
        protected override float BlastRadius => 70f;
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
            if (Main.netMode != Terraria.ID.NetmodeID.MultiplayerClient && Projectile.ai[0] >= 2f && Projectile.ai[0] <= 3f)
                Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, BlastType, Projectile.damage, 0f, Main.myPlayer, 3f, 70f, 0f);
        }
    }

    // Ground shockwave: crawls along the floor
    public class GuardianShockwaveProjectile : MBBolt
    {
        public override string Texture => MB.Dir + "DawnstoneGuardian/DawnstoneGuardianBolt";
        protected override Color Tint => new Color(255, 190, 70);
        protected override int DebuffType => BuffID.OnFire3;
        protected override float Size => 1.5f;
        public override void SetDefaults() { base.SetDefaults(); Projectile.timeLeft = 70; Projectile.width = 26; Projectile.height = 26; }
    }

    public class SolarBlastProjectile : MBZoneBlast
    {
        public override string Texture => MB.Dir + "DawnstoneGuardian/DawnstoneGuardianBurst";
        protected override Color Core => new Color(255, 200, 70);
        protected override Color Edge => new Color(255, 120, 30);
        protected override int DebuffType => BuffID.OnFire3;
    }

    public class SolarBeamProjectile : MBLineBeam
    {
        public override string Texture => MB.Dir + "DawnstoneGuardian/DawnstoneGuardianBurst";
        protected override Color Core => new Color(255, 214, 96);
        protected override Color Edge => new Color(255, 130, 30);
        protected override int DebuffType => BuffID.OnFire3;
    }
}

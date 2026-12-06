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
using CelestialArsenal.Content.Items.Weapons;
using CelestialArsenal.Content.Items.MiniBossDrops;

namespace CelestialArsenal.Content.NPCs.MiniBosses
{
    // STARFALL ARCHER - Mid-to-Late Hardmode mini-boss (after two mechanical bosses), a hovering celestial marksman.
    // Rig: Head, Body, Arms, Bow, Cape, LegL, LegR (separate PNGs in StarfallArcher/Parts), centre anchored.
    // Attacks (all new):
    //   0 Precision Arrow          locked aim line, one very fast arrow (re-aims for extra shots in later stages)
    //   1 Meteor Arrow Barrage     meteors fall around the target and explode on impact
    //   2 Explosive Arrow          arrows that detonate on contact or after a short flight
    //   3 Arrow Rain               arrows from above and from both sides
    //   4 Tracking Arrow           homing celestial arrows
    //   5 Charged Celestial Arrow  long charge, huge piercing arrow
    [AutoloadBossHead]
    public class StarfallArcher : HardmodeMiniBoss
    {
        protected override string Folder => "StarfallArcher";
        protected override Locomotion Move => Locomotion.Flyer;
        protected override int AttackCount => 6;
        protected override int ColorIndex => 7;
        protected override float Speed => 3.3f * StageSpeed;
        protected override Vector2 HoverOffset => new Vector2(330f, -120f);
        protected override bool AnnounceSpawn => true;
        protected override int MoveTime => 70 - 11 * Stage;

        private static int MechCount => (NPC.downedMechBoss1 ? 1 : 0) + (NPC.downedMechBoss2 ? 1 : 0) + (NPC.downedMechBoss3 ? 1 : 0);
        private Vector2 aimPoint;
        private uint lastShot;

        private static readonly int[] Wind = { 34, 28, 26, 28, 24, 52 };
        private static readonly int[] Dur = { 40, 78, 70, 84, 60, 40 };
        protected override int Windup(int id) => (int)(Wind[id] * (1f - 0.06f * Stage));
        protected override int Duration(int id) => (int)(Dur[id] * (1f - 0.04f * Stage));

        // ---- modular rig (parts in StarfallArcher/Parts, figure 74x94 px; the bow is its own part held by the front arm)
        protected override bool FeetAnchor => false;
        protected override Vector2 Anchor => new Vector2(37f, 47f);
        protected override Vector2 Hip => new Vector2(30f, 58f);
        protected override Vector2 ShoulderF => new Vector2(22f, 33f);
        protected override Vector2 HandF => new Vector2(28f, 0f);
        protected override PartDef[] Parts => new[]
        {
            new PartDef("Cape", 0, 42, 26, 44, Slot.Back),
            new PartDef("LegL", 20, 74, 26, 74, Slot.LegL),
            new PartDef("LegR", 28, 72, 34, 72, Slot.LegR),
            new PartDef("Body", 7, 28, 30, 58, Slot.Body),
            new PartDef("Bow", 43, 0, 50, 33, Slot.Weapon),
            new PartDef("Arms", 16, 28, 22, 33, Slot.ArmR),
            new PartDef("Head", 10, 13, 28, 28, Slot.Head),
        };

        // The arm and bow pitch towards the aim point; a shot kicks the body back.
        protected override void Animate(ref Pose p)
        {
            Player t = Main.player[NPC.target];
            Vector2 at = (State == StWindup || State == StPerform) ? aimPoint : t.Center;
            if (at == Vector2.Zero) at = t.Center;
            Vector2 d = at - NPC.Center;
            float pitch = (float)Math.Atan2(-d.Y, Math.Max(Math.Abs(d.X), 40f));
            p.ArmF = MathHelper.Clamp(pitch, -0.9f, 1.2f);
            p.LegF = 0.12f + (float)Math.Sin(Main.GameUpdateCount * 0.08f) * 0.05f;
            p.LegB = -0.1f;
            if (State == StPerform && (AttackId == 1 || AttackId == 3))
                p.ArmF = 1.0f + (float)Math.Sin(NPC.ai[1] * 0.25f) * 0.1f;
            if (State == StWindup && AttackId == 5)
                p.Bob += 3f * WindProgress;
            if (Main.GameUpdateCount - lastShot < 8)
            {
                p.Lean -= 0.12f;
                p.Back += 0.3f;
            }
        }

        protected override void Configure()
        {
            Stats(36, 80, 10500, 30, 80, 30000f, 0f);
            NPC.boss = true;
            NPC.npcSlots = 6f;
            NPC.HitSound = SoundID.NPCHit54;
            NPC.DeathSound = SoundID.NPCDeath6;
        }

        protected override void MarkDowned()
        {
            if (!DownedBossSystem.downedStarfallArcher)
                DownedBossSystem.downedStarfallArcher = true;
        }

        protected override int PickAttack(int previous)
        {
            int st = Stage;
            if (st >= 1 && previous == 0 && Main.rand.NextBool(2)) return 2;      // precision -> explosive
            if (st >= 2 && previous == 4 && Main.rand.NextBool(2)) return 5;      // tracking -> charged
            int[] pool = st == 0 ? new[] { 0, 2, 4 } : st == 1 ? new[] { 0, 1, 2, 3, 4 } : new[] { 0, 1, 2, 3, 4, 5 };
            int pick;
            do pick = pool[Main.rand.Next(pool.Length)]; while (pick == previous && pool.Length > 1);
            return pick;
        }

        // The aim line is locked a few ticks before the shot so a moving player can dodge it
        protected override void OnTelegraph(int id, int t, Player target)
        {
            if (t < Windup(id) - 8)
                aimPoint = target.Center;
            base.OnTelegraph(id, t, target);
        }

        private Vector2 Muzzle => NPC.Center + new Vector2(Dir * 34f, -8f);
        private Vector2 AimDir(Player t, bool locked) => ((locked ? aimPoint : t.Center) - Muzzle).SafeNormalize(new Vector2(Dir, 0f));
        private void Shot() { lastShot = Main.GameUpdateCount; SoundEngine.PlaySound(SoundID.Item5, NPC.Center); }

        protected override void Perform(int id, int t, Player target)
        {
            NPC.velocity *= 0.93f;
            switch (id)
            {
                case 0: // Precision Arrow
                    {
                        int shots = 1 + (Stage >= 2 ? 1 : 0) + (Stage >= 3 ? 1 : 0);
                        for (int i = 0; i < shots; i++)
                            if (t == i * 14)
                            {
                                Spawn<CelestialArrowProjectile>(Muzzle, AimDir(target, i == 0) * 24f, 1.25f, 0f);
                                Shot();
                            }
                        break;
                    }

                case 1: // Meteor Arrow Barrage
                    if (t == 2)
                        Shot();
                    if (t >= 10 && t < 64 && t % (Stage >= 2 ? 4 : 6) == 0 && Server)
                    {
                        float x = target.Center.X + Main.rand.NextFloat(-340f, 340f);
                        Spawn<MeteorArrowProjectile>(new Vector2(x, target.Center.Y - 640f), new Vector2(Main.rand.NextFloat(-2.5f, 2.5f), 8f), 1.0f, 6f);
                    }
                    break;

                case 2: // Explosive Arrow
                    if (t == 0 || (Stage >= 2 && t == 26))
                    {
                        int n = Stage >= 1 ? 2 : 1;
                        for (int i = 0; i < n; i++)
                            Spawn<ExplosiveArrowProjectile>(Muzzle, AimDir(target, false).RotatedBy((i - (n - 1) * 0.5f) * 0.3f) * 13f, 1.0f, 5f);
                        Shot();
                    }
                    break;

                case 3: // Arrow Rain: from above and from both sides (multi-directional)
                    if (t >= 6 && t < 70 && t % 5 == 0 && Server)
                    {
                        int k = (t / 5) % 3;
                        if (k == 0)
                            Spawn<CelestialArrowProjectile>(new Vector2(target.Center.X + Main.rand.NextFloat(-480f, 480f), target.Center.Y - 560f), new Vector2(Main.rand.NextFloat(-1.5f, 1.5f), 4f), 0.8f, 3f);
                        else
                        {
                            float side = k == 1 ? -1f : 1f;
                            Vector2 from = target.Center + new Vector2(side * 640f, Main.rand.NextFloat(-320f, -80f));
                            Spawn<CelestialArrowProjectile>(from, (target.Center + new Vector2(Main.rand.NextFloat(-120f, 120f), 0f) - from).SafeNormalize(Vector2.UnitX) * 10.5f, 0.8f, 0f);
                        }
                    }
                    if (t % 20 == 0) Shot();
                    break;

                case 4: // Tracking Arrow
                    if (t == 4 || t == 22 || (Stage >= 2 && t == 40))
                    {
                        int n = Stage >= 2 ? 4 : 3;
                        for (int i = 0; i < n; i++)
                            Spawn<CelestialArrowProjectile>(Muzzle, AimDir(target, false).RotatedBy((i - (n - 1) * 0.5f) * 0.45f) * 11f, 0.85f, 1f);
                        Shot();
                    }
                    break;

                default: // Charged Celestial Arrow
                    if (t == 0)
                    {
                        Vector2 d = AimDir(target, true);
                        Spawn<CelestialArrowProjectile>(Muzzle, d * 26f, 1.6f, 8f);
                        if (Stage >= 2)
                        {
                            Spawn<CelestialArrowProjectile>(Muzzle, d.RotatedBy(0.2f) * 22f, 0.9f, 0f);
                            Spawn<CelestialArrowProjectile>(Muzzle, d.RotatedBy(-0.2f) * 22f, 0.9f, 0f);
                        }
                        Shot();
                        MB.Shake(NPC.Center, 5f, 10);
                    }
                    break;
            }
        }


        protected override void DrawTelegraph(SpriteBatch sb, Vector2 screenPos)
        {
            if (State != StWindup)
                return;
            float k = WindProgress;
            Vector2 from = Muzzle;
            Color c = new Color(120, 245, 255, 0);
            if (AttackId == 0 || AttackId == 5)
            {
                Vector2 end = from + (aimPoint - from).SafeNormalize(Vector2.UnitX * Dir) * (AttackId == 5 ? 1100f : 900f);
                float blink = k > 0.75f ? 1f : 0.5f + 0.4f * (float)Math.Sin(Main.GameUpdateCount * 0.5f);
                MB.Line(sb, from, end, c * (0.5f * k * blink), AttackId == 5 ? 2f + 7f * k : 2f + 2f * k);
            }
            if (AttackId == 5)
                MB.Ring(sb, from, 70f * (1f - k) + 10f, c * (0.7f * k + 0.2f), 3f, 18);
        }

        public override float SpawnChance(NPCSpawnInfo s)
            => HardmodeProgression.Stage2 && MechCount >= 2 && !NPC.AnyNPCs(Type) && !Main.dayTime && (s.Player.ZoneOverworldHeight || s.Player.ZoneSkyHeight) && Safe(s) ? 0.04f : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MeteorSplinter>(), 1, 4, 7));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarfallLongbow>(), 4));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CelestialQuiver>(), 4));
            npcLoot.Add(ItemDropRule.Common(ItemID.FallenStar, 1, 4, 8));
            npcLoot.Add(ItemDropRule.Common(ItemID.SoulofSight, 1, 2, 4));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarfallBlade>(), 8));
        }
    }

    // Celestial arrow: ai0 0 straight, 1 homing, 3 falling, 8 charged (large, pierces)
    public class CelestialArrowProjectile : MBBolt
    {
        public override string Texture => MB.Dir + "StarfallArcher/StarfallArcherBolt";
        protected override Color Tint => new Color(90, 235, 255);
        protected override int DebuffType => BuffID.Slow;
        protected override float Size => 1.25f;
    }

    public class MeteorArrowProjectile : MBBolt
    {
        public override string Texture => MB.Dir + "StarfallArcher/StarfallArcherBolt";
        protected override Color Tint => new Color(110, 240, 255);
        protected override int BlastType => ModContent.ProjectileType<StarfallBlastProjectile>();
        protected override float BlastRadius => 92f;
        protected override float Size => 1.5f;
    }

    public class ExplosiveArrowProjectile : MBBolt
    {
        public override string Texture => MB.Dir + "StarfallArcher/StarfallArcherBolt";
        protected override Color Tint => new Color(255, 200, 120);
        protected override int BlastType => ModContent.ProjectileType<StarfallBlastProjectile>();
        protected override float BlastRadius => 112f;
        protected override float Size => 1.35f;
        public override void SetDefaults() { base.SetDefaults(); Projectile.timeLeft = 74; }
    }

    public class StarfallBlastProjectile : MBZoneBlast
    {
        public override string Texture => MB.Dir + "StarfallArcher/StarfallArcherBurst";
        protected override Color Core => new Color(190, 250, 255);
        protected override Color Edge => new Color(40, 190, 235);
    }
}

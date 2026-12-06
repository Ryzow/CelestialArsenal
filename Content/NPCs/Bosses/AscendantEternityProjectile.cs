using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    /// <summary>
    /// The "End of Eternity" slash: a towering energy wall that sweeps across the arena.
    /// It has a clearly marked safe lane (slit) at the target's height, and it is completely harmless
    /// during the telegraph. The lane follows the target, then locks for the final ~24 ticks.
    /// ai[0] = direction (-1 / +1), ai[1] = boss NPC index, ai[2] = telegraph length in ticks.
    /// Phase 2 / Desperate add "echo" walls that spawn at the arena edge and close in on the target, each with its own lane.
    /// localAI[0] = age, localAI[1] = lane center Y.
    /// </summary>
    public class AscendantEternityProjectile : ModProjectile
    {
        public override string Texture => "CelestialArsenal/Content/NPCs/Bosses/StellarCoreGlow";

        private const float WallHalfWidth = 38f;
        private const float WallReach = 1400f;     // how far the wall extends above / below the lane
        private const float LaneHalfHeight = 66f;  // the lane is 132 px tall (more than 3x a player)
        private const float FireSpeed = 24f;
        private const int FireTicks = 90;
        private const int LockWindow = 24;

        private int Age => (int)Projectile.localAI[0];
        private int Telegraph => (int)Projectile.ai[2];
        private float Dir => Projectile.ai[0] >= 0f ? 1f : -1f;
        private bool Firing => Age >= Telegraph;

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            if (!StellarGolemBase.TryGetBoss((int)Projectile.ai[1], out StellarGolemBase golem, out NPC boss) || !golem.EternityActive)
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.localAI[1] == 0f)
            {
                Projectile.timeLeft = Telegraph + FireTicks + 4;
                int first = boss.target;
                Projectile.localAI[1] = (first >= 0 && first < Main.maxPlayers && Main.player[first].active)
                    ? Main.player[first].Center.Y : boss.Center.Y;
            }

            Projectile.localAI[0]++;

            // Lane follows the target until the lock window, then freezes so the player can commit.
            if (Age < Telegraph - LockWindow)
            {
                int ti = boss.target;
                if (ti >= 0 && ti < Main.maxPlayers && Main.player[ti].active && !Main.player[ti].dead)
                    Projectile.localAI[1] = MathHelper.Lerp(Projectile.localAI[1], Main.player[ti].Center.Y, 0.18f);
            }

            if (Age < Telegraph)
            {
                Projectile.velocity = Vector2.Zero;
                Lighting.AddLight(Projectile.Center, 0.8f, 0.45f, 0.3f);
                AscendantPresentation.SetWarning(MathHelper.Clamp(Age / 30f, 0f, 1f));
            }
            else
            {
                if (Age == Telegraph)
                {
                    SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
                    CometShake.Punch(Projectile.Center, 6f, 6f, 40, 2400f, "EternityFire");
                }
                Projectile.velocity = new Vector2(Dir * FireSpeed, 0f);
                if (Age % 3 == 0)
                {
                    for (int sgn = -1; sgn <= 1; sgn += 2)
                    {
                        Dust e = Dust.NewDustPerfect(new Vector2(Projectile.Center.X, Projectile.localAI[1] + sgn * LaneHalfHeight),
                            DustID.GreenTorch, new Vector2(-Dir * Main.rand.NextFloat(1f, 3f), Main.rand.NextFloat(-0.5f, 0.5f)), 80, default, 1.3f);
                        e.noGravity = true;
                    }
                }
                Lighting.AddLight(Projectile.Center, 0.6f, 0.9f, 1f);

                if (Main.rand.NextBool(2))
                {
                    float y = Projectile.Center.Y + Main.rand.NextFloat(-900f, 900f);
                    if (Math.Abs(y - Projectile.localAI[1]) > LaneHalfHeight + 20f)
                    {
                        Dust d = Dust.NewDustPerfect(new Vector2(Projectile.Center.X, y), DustID.BlueTorch,
                            new Vector2(-Dir * Main.rand.NextFloat(1f, 4f), Main.rand.NextFloat(-1f, 1f)), 80, default, 1.5f);
                        d.noGravity = true;
                    }
                }
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!Firing)
                return false;

            float laneY = Projectile.localAI[1];
            float x = Projectile.Center.X - WallHalfWidth;
            Rectangle upper = new Rectangle((int)x, (int)(laneY - LaneHalfHeight - WallReach), (int)(WallHalfWidth * 2f), (int)WallReach);
            Rectangle lower = new Rectangle((int)x, (int)(laneY + LaneHalfHeight), (int)(WallHalfWidth * 2f), (int)WallReach);
            return upper.Intersects(targetHitbox) || lower.Intersects(targetHitbox);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float laneY = Projectile.localAI[1];
            Vector2 center = Projectile.Center;
            float pulse = 0.7f + 0.3f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 16f);
            bool locked = Age >= Telegraph - LockWindow;

            if (!Firing)
            {
                float p = MathHelper.Clamp(Age / (float)Telegraph, 0f, 1f);
                Color warn = locked ? new Color(255, 90, 50, 0) : new Color(255, 170, 110, 0);

                // Safe lane guide lines running across the whole sweep path.
                Vector2 a0 = new Vector2(center.X, laneY - LaneHalfHeight);
                Vector2 a1 = new Vector2(center.X, laneY + LaneHalfHeight);
                Vector2 far = new Vector2(Dir * 1900f, 0f);
                AscendantFx.Line(a0, a0 + far, locked ? 3f : 2f, warn * (0.35f + 0.5f * p) * (locked ? 1f : pulse));
                AscendantFx.Line(a1, a1 + far, locked ? 3f : 2f, warn * (0.35f + 0.5f * p) * (locked ? 1f : pulse));

                // Gathering energy: the wall fades in above and below the lane, leaving the lane dark.
                float ga = 0.05f + 0.35f * p * p;
                AscendantFx.Rect(new Rectangle((int)(center.X - 3f), (int)(laneY - LaneHalfHeight - 900f), 6, 900), warn * ga);
                AscendantFx.Rect(new Rectangle((int)(center.X - 3f), (int)(laneY + LaneHalfHeight), 6, 900), warn * ga);
                AscendantFx.Glow(new Vector2(center.X, laneY), 2.4f, new Color(120, 255, 170, 0) * (locked ? 0.35f : 0.18f));

                // Chevrons inside the lane show the sweep direction and the exact safe corridor.
                float rotDir = Dir > 0f ? 0f : MathHelper.Pi;
                for (int j = 0; j < 5; j++)
                {
                    float phase = (Main.GlobalTimeWrappedHourly * 2.2f + j * 0.2f) % 1f;
                    Vector2 cp = new Vector2(center.X + Dir * (90f + 140f * j + 40f * phase), laneY);
                    float ca = (1f - j / 5f) * (0.25f + 0.45f * p);
                    AscendantFx.Shard(cp, 46f, 12f, rotDir, new Color(140, 255, 190, 0) * ca);
                }
                if (locked)
                {
                    float flash = 0.5f + 0.5f * (float)Math.Sin(Age * 0.9f);
                    AscendantFx.Ring(new Vector2(center.X, laneY), 90f + 14f * flash, 2f, new Color(255, 120, 70, 0) * (0.5f * flash));
                }
                return false;
            }

            float t = (Age - Telegraph) / (float)FireTicks;
            float fade = MathHelper.Clamp((1f - t) * 4f, 0f, 1f) * MathHelper.Clamp((Age - Telegraph + 1) / 4f, 0f, 1f);
            for (int side = -1; side <= 1; side += 2)
            {
                // Upper wall (side = -1) and lower wall (side = +1), both starting at the lane edge.
                float edge = laneY + side * LaneHalfHeight;
                for (int i = 0; i < 12; i++)
                {
                    float off = i * (WallReach / 12f) * 0.75f;
                    Vector2 p = new Vector2(center.X, edge + side * (off + 60f));
                    float taper = 1f - i / 14f;
                    float rot = MathHelper.PiOver2;
                    AscendantFx.Shard(p, 150f, 92f * taper, rot, new Color(70, 180, 255, 0) * (0.55f * fade));
                    AscendantFx.Shard(p, 150f, 28f * taper, rot, new Color(235, 250, 255, 0) * (0.9f * fade));

                    // Fading afterimages trail behind the wall (visual only, never harmful).
                    for (int k = 1; k <= 3; k++)
                    {
                        Vector2 tp = p - new Vector2(Dir * k * 52f, 0f);
                        AscendantFx.Shard(tp, 130f, 60f * taper, rot, new Color(90, 170, 255, 0) * (0.22f * fade / k));
                    }
                }

                // Hot flare along each lane edge so the safe corridor stays readable while the wall is on screen.
                Vector2 e0 = new Vector2(center.X, edge);
                AscendantFx.Line(e0, e0 - new Vector2(Dir * 260f, 0f), 4f, new Color(150, 255, 200, 0) * (0.65f * fade));
                AscendantFx.Glow(e0, 1.3f, new Color(120, 255, 170, 0) * (0.4f * fade));
            }
            return false;
        }
    }
}

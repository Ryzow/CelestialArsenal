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
    /// Telegraphed circular explosion. Harmless while the warning circle shrinks in, then it detonates.
    /// ai[0] = blast radius in pixels, ai[1] = telegraph delay in ticks (0 = instant),
    /// ai[2] = look (0 = starfall impact, 1 = supernova, 2 = ascension burst).
    /// </summary>
    public class AscendantBlastProjectile : ModProjectile
    {
        public override string Texture => "CelestialArsenal/Content/NPCs/Bosses/StellarCoreGlow";

        private const int ExplosionTicks = 16;
        private const int DamageTicks = 8;

        private int Age => (int)Projectile.localAI[0];
        private int Delay => (int)Projectile.ai[1];
        private float Radius => Projectile.ai[0];

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.hide = false;
        }

        public override void AI()
        {
            if (!NPC.AnyNPCs(ModContent.NPCType<StellarGolemAscendant>()))
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.localAI[1] == 0f)
            {
                Projectile.localAI[1] = 1f;
                Projectile.timeLeft = Delay + ExplosionTicks + 2;
            }

            Projectile.velocity = Vector2.Zero;
            Projectile.localAI[0]++;

            Lighting.AddLight(Projectile.Center, 0.3f, 0.7f, 1f);

            if (Age == Delay)
                Detonate();
        }

        private void Detonate()
        {
            bool big = Projectile.ai[2] >= 1f;
            SoundEngine.PlaySound(big ? SoundID.Item122 : SoundID.Item14, Projectile.Center);
            CometShake.Punch(Projectile.Center, big ? 9f : 6f, 8f, 24, 1500f, "AscendantBlast");

            int count = (int)MathHelper.Clamp(Radius / 5f, 20f, 70f);
            for (int i = 0; i < count; i++)
            {
                float a = MathHelper.TwoPi * i / count;
                Dust d = Dust.NewDustPerfect(Projectile.Center + a.ToRotationVector2() * Radius * 0.15f,
                    i % 3 == 0 ? DustID.YellowStarDust : DustID.BlueCrystalShard, a.ToRotationVector2() * Main.rand.NextFloat(4f, 11f),
                    80, default, Main.rand.NextFloat(1.2f, 1.9f));
                d.noGravity = true;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            int t = Age - Delay;
            if (t < 0 || t > DamageTicks)
                return false;

            float grow = MathHelper.Clamp((t + 1f) / 4f, 0f, 1f);
            float r = Radius * grow;
            Vector2 c = Projectile.Center;
            float nx = MathHelper.Clamp(c.X, targetHitbox.Left, targetHitbox.Right);
            float ny = MathHelper.Clamp(c.Y, targetHitbox.Top, targetHitbox.Bottom);
            return Vector2.DistanceSquared(c, new Vector2(nx, ny)) <= r * r;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 c = Projectile.Center;
            float r = Radius;
            bool supernova = Projectile.ai[2] >= 1f;

            if (Age < Delay && Delay > 0)
            {
                // Telegraph: outline of the danger zone + a ring contracting toward the detonation moment.
                float p = Age / (float)Delay;
                float pulse = 0.7f + 0.3f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 18f);
                Color warn = supernova ? new Color(255, 120, 70, 0) : new Color(255, 170, 110, 0);
                AscendantFx.Glow(c, r * 2f / 64f, warn * (0.05f + 0.12f * p));
                AscendantFx.Ring(c, r, 3f, warn * (0.35f + 0.5f * p) * pulse);
                AscendantFx.Ring(c, r * (1f - p), 2f, new Color(200, 235, 255, 0) * (0.3f + 0.6f * p));
            }
            else
            {
                float t = MathHelper.Clamp((Age - Delay) / (float)ExplosionTicks, 0f, 1f);
                float fade = 1f - t;
                float size = r * (0.35f + 0.85f * (1f - (1f - t) * (1f - t)));
                AscendantFx.Glow(c, size * 2.4f / 64f, new Color(90, 200, 255, 0) * (0.8f * fade));
                AscendantFx.Glow(c, size * 1.3f / 64f, new Color(235, 252, 255, 0) * fade);
                AscendantFx.Ring(c, size * 0.95f, 5f, new Color(200, 240, 255, 0) * fade);
            }
            return false;
        }
    }
}

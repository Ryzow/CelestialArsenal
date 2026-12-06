using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    /// <summary>
    /// Crystalline sword slash used by Astral Judgment.
    /// ai[0] = kind (0 = short melee arc that stays where it was cut, 1 = travelling horizontal energy wave)
    /// ai[1] = direction angle in radians.
    /// Drawn entirely with the shared glow texture, so the texture below is only a valid placeholder path.
    /// </summary>
    public class AscendantSlashProjectile : ModProjectile
    {
        public override string Texture => "CelestialArsenal/Content/NPCs/Bosses/StellarCoreGlow";

        private const int ArcLife = 16;
        private const int WaveLife = 85;

        private bool IsWave => Projectile.ai[0] >= 1f;
        private int Age => (int)Projectile.localAI[0];

        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 60;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = ArcLife;
            Projectile.light = 0.6f;
        }

        public override void AI()
        {
            if (!NPC.AnyNPCs(ModContent.NPCType<StellarGolemAscendant>()))
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.localAI[0] == 0f)
            {
                // Same on every machine: the kind is synced through ai[0].
                if (IsWave)
                {
                    Projectile.timeLeft = WaveLife;
                    Projectile.Resize(44, 130);
                }
            }
            Projectile.localAI[0]++;
            Projectile.rotation = Projectile.ai[1];

            Vector2 forward = Projectile.ai[1].ToRotationVector2();
            Vector2 side = new Vector2(-forward.Y, forward.X);
            if (IsWave)
            {
                if (Main.rand.NextBool(2))
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center + side * Main.rand.NextFloat(-62f, 62f),
                        DustID.BlueCrystalShard, -forward * 1.5f, 80, default, 1.2f);
                    d.noGravity = true;
                }
            }
            else if (Age <= 10)
            {
                for (int i = 0; i < 2; i++)
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center + forward * 20f + side * Main.rand.NextFloat(-50f, 50f),
                        DustID.BlueTorch, forward * Main.rand.NextFloat(1f, 4f), 80, default, 1.3f);
                    d.noGravity = true;
                }
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (IsWave)
                return null; // regular rotated-free hitbox (44x130, a tall blade travelling sideways)

            // Short arc: dangerous only during the middle of its life, so the windup reads clearly.
            if (Age < 2 || Age > 12)
                return false;
            Rectangle zone = Utils.CenteredRectangle(Projectile.Center, new Vector2(124f, 104f));
            return zone.Intersects(targetHitbox);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float life = IsWave ? WaveLife : ArcLife;
            float t = MathHelper.Clamp(Age / life, 0f, 1f);
            float fade = IsWave ? MathHelper.Clamp((1f - t) * 3f, 0f, 1f) * MathHelper.Clamp(Age / 6f, 0f, 1f)
                                : (float)Math.Sin(MathHelper.Clamp(Age / (float)ArcLife, 0f, 1f) * MathHelper.Pi);

            Vector2 forward = Projectile.ai[1].ToRotationVector2();
            float baseAngle = Projectile.ai[1];

            // A crescent made of tangential light shards, bulging in the direction of travel.
            int shards = IsWave ? 18 : 14;
            float radius = IsWave ? 86f : 62f;
            float span = IsWave ? 0.95f : 1.25f;
            Vector2 pivot = Projectile.Center - forward * (IsWave ? radius * 0.55f : radius * 0.45f);
            if (!IsWave)
            {
                // The arc sweeps through its span as it ages.
                baseAngle += MathHelper.Lerp(-0.5f, 0.5f, t);
            }

            for (int i = 0; i < shards; i++)
            {
                float k = i / (float)(shards - 1) * 2f - 1f;          // -1..1 across the crescent
                float a = baseAngle + k * span;
                Vector2 p = pivot + a.ToRotationVector2() * radius;
                float taper = 1f - Math.Abs(k) * 0.65f;
                float tangent = a + MathHelper.PiOver2;
                AscendantFx.Shard(p, 46f * taper + 10f, 14f * taper + 3f, tangent, new Color(80, 190, 255, 0) * (0.65f * fade));
                AscendantFx.Shard(p, 30f * taper + 6f, 5f * taper + 1.5f, tangent, new Color(235, 250, 255, 0) * (0.95f * fade));
            }
            return false;
        }
    }
}

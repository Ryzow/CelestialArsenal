using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    // Duri menjalar dari kaki boss menuju target. ai[0] = target X, ai[1] = delay berantai.
    // Texture sprite sheet: 4 frame vertikal, masing-masing 160x128.
    public class StellarCrystalSpikeProjectile : ModProjectile
    {
        private const int FrameWidth = 160;
        private const int FrameHeight = 128;
        private const float SpriteScale = 0.42f;

        private float Progress
        {
            get
            {
                float total = Math.Max(1f, Projectile.localAI[0]);
                float travelled = Math.Abs(Projectile.Center.X - Projectile.localAI[1]);
                return MathHelper.Clamp(travelled / total, 0f, 1f);
            }
        }

        private float HeightFactor => 0.28f + 0.92f * Progress;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 100;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = false;
        }

        public override void AI()
        {
            // Delayed chain: spikes emerge one after another from the same stomp.
            if (Projectile.localAI[2] < Projectile.ai[1])
            {
                Projectile.localAI[2]++;
                Projectile.velocity = Vector2.Zero;
                Projectile.alpha = 255;
                return;
            }

            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = Math.Max(48f, Math.Abs(Projectile.ai[0] - Projectile.Center.X));
                Projectile.localAI[1] = Projectile.Center.X;
                Projectile.alpha = 0;
            }

            Projectile.Center += Projectile.velocity;
            Projectile.height = Math.Max(16, (int)(FrameHeight * SpriteScale * HeightFactor * 0.72f));

            // Re-sample the floor as the wave travels. This keeps the spike grounded on
            // uneven terrain instead of drawing a flat row through hills/platform gaps.
            float groundY = FindGroundSurface(Projectile.Center.X, Projectile.ai[2]);
            Projectile.position.Y = groundY - Projectile.height;

            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }

            // Sparks become denser and brighter near the target, emphasizing the final eruption.
            int sparkChance = Progress > 0.78f ? 1 : (Progress > 0.45f ? 2 : 4);
            if (Main.rand.NextBool(sparkChance))
            {
                Vector2 sparkPos = new Vector2(Projectile.Center.X, Projectile.position.Y + 8f);
                Dust dust = Dust.NewDustPerfect(sparkPos, DustID.BlueCrystalShard,
                    new Vector2(Main.rand.NextFloat(-2.6f, 2.6f), Main.rand.NextFloat(-4.8f, -1f)),
                    65, default, Main.rand.NextFloat(0.9f, Progress > 0.8f ? 1.8f : 1.35f));
                dust.noGravity = true;
            }

            bool reachedTarget = Math.Abs(Projectile.Center.X - Projectile.ai[0]) <= Math.Abs(Projectile.velocity.X) + 4f;
            if (reachedTarget)
            {
                // Final impact sparks at the target end of the travelling spike trail.
                for (int i = 0; i < 9; i++)
                {
                    Vector2 velocity = new Vector2(Main.rand.NextFloat(-4.2f, 4.2f), Main.rand.NextFloat(-6.5f, -2f));
                    Dust burst = Dust.NewDustPerfect(new Vector2(Projectile.Center.X, groundY - 8f),
                        DustID.BlueCrystalShard, velocity, 55, default, Main.rand.NextFloat(1.1f, 1.8f));
                    burst.noGravity = true;
                }
                Projectile.Kill();
                return;
            }

            // Fail-safe for unusually long distances or blocked arenas.
            if (Projectile.timeLeft < 8)
                Projectile.Kill();
        }

        private static float FindGroundSurface(float worldX, float fallbackY)
        {
            int tileX = Math.Clamp((int)(worldX / 16f), 10, Main.maxTilesX - 11);
            int startY = Math.Clamp((int)(fallbackY / 16f) - 12, 10, Main.maxTilesY - 40);
            int endY = Math.Min(startY + 52, Main.maxTilesY - 10);
            for (int y = startY; y < endY; y++)
            {
                Tile tile = Main.tile[tileX, y];
                if (tile != null && tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType])
                    return y * 16f;
            }
            return fallbackY;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Projectile.alpha > 0)
                return false;
            return projHitbox.Intersects(targetHitbox);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.alpha > 0)
                return false;

            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            Rectangle frame = new Rectangle(0, Projectile.frame * FrameHeight, FrameWidth, FrameHeight);
            Vector2 origin = new Vector2(FrameWidth * 0.5f, FrameHeight);
            Vector2 drawPos = new Vector2(Projectile.Center.X, Projectile.ai[2]) - Main.screenPosition;
            float heightScale = SpriteScale * HeightFactor;
            SpriteEffects effects = Projectile.velocity.X < 0f ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Main.EntitySpriteDraw(texture, drawPos, frame, new Color(190, 245, 255, 0),
                Projectile.rotation, origin, new Vector2(SpriteScale, heightScale), effects, 0);
            return false;
        }
    }
}

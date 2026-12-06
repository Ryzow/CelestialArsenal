using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    // Gelombang kristal yang merayap di tanah. Texture: StellarShockwaveProjectile.png = strip 4 frame (49x46)
    public class StellarShockwaveProjectile : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 40;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.timeLeft = 130;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.light = 0.5f;
            DrawOriginOffsetY = -3;
        }

        public override void AI()
        {
            // jatuh ke tanah lalu merayap sepanjang permukaan
            Projectile.velocity.Y += 0.5f;
            if (Projectile.velocity.Y > 10f)
                Projectile.velocity.Y = 10f;

            if (++Projectile.frameCounter >= 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Projectile.type];
            }

            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Bottom + new Vector2(Main.rand.Next(-14, 15), -2f),
                    DustID.BlueCrystalShard, new Vector2(0f, -1.5f), 100, default, 1.2f);
                d.noGravity = true;
            }
        }

        // Berhenti jika menabrak dinding; tidak hancur karena menyentuh tanah
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.Kill();
            return false;
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    // Bola bintang milik boss (musuh). Texture: StellarOrbProjectile.png = strip 4 frame (32x32)
    public class StellarOrbProjectile : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.timeLeft = 360;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.light = 0.7f;
        }

        public override void AI()
        {
            // makin cepat perlahan sampai kecepatan maksimum
            if (Projectile.velocity.Length() < 10f)
                Projectile.velocity *= 1.012f;

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Projectile.type];
            }

            Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f),
                Main.rand.NextBool(3) ? DustID.YellowStarDust : DustID.BlueTorch, -Projectile.velocity * 0.1f, 100, default, 1.1f);
            d.noGravity = true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.Center);
            for (int i = 0; i < 12; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch,
                    Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.3f);
                d.noGravity = true;
            }
        }
    }
}

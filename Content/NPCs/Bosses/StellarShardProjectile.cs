using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    // Pecahan kristal milik boss (musuh). Texture: StellarShardProjectile.png = strip 4 frame (34x32)
    public class StellarShardProjectile : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.light = 0.4f;
        }

        public override void AI()
        {
            // melengkung seperti dilempar ke atas lalu jatuh
            if (Projectile.velocity.Y < 14f)
                Projectile.velocity.Y += 0.22f;

            // ujung kristal (sprite menghadap kanan atas) searah gerak
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Projectile.type];
            }

            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueCrystalShard, Vector2.Zero, 100, default, 1f);
                d.noGravity = true;
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 6; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueCrystalShard,
                    Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.1f);
                d.noGravity = true;
            }
        }
    }
}

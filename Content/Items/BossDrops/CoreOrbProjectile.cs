using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Bola inti dari Stellar Core Staff (milik pemain). Texture: CoreOrbProjectile.png = strip 4 frame (32x32)
    public class CoreOrbProjectile : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.light = 0.7f;
        }

        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Projectile.type];
            }

            // Mengejar musuh terdekat dengan lembut
            NPC target = null;
            float best = 380f;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.CanBeChasedBy(Projectile))
                    continue;
                float dist = Vector2.Distance(Projectile.Center, npc.Center);
                if (dist < best)
                {
                    best = dist;
                    target = npc;
                }
            }
            if (target != null)
            {
                float speed = Projectile.velocity.Length();
                Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * speed;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.05f);
            }

            Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), DustID.BlueTorch,
                -Projectile.velocity * 0.1f, 100, default, 1.1f);
            d.noGravity = true;
        }

        // Meledak jadi 6 bintang pengejar
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.Center);
            for (int i = 0; i < 14; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.YellowStarDust,
                    Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.3f);
                d.noGravity = true;
            }

            if (Projectile.owner != Main.myPlayer)
                return;

            for (int i = 0; i < 6; i++)
            {
                Vector2 vel = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 6f + Main.rand.NextFloat(0.3f)) * 8f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel,
                    ModContent.ProjectileType<StarfallStarProjectile>(), (int)(Projectile.damage * 0.5f), 1f, Projectile.owner);
            }
        }
    }
}

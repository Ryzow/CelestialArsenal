using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Buffs;

namespace CelestialArsenal.Content.Items.Pets
{
    // Pet bintang bercahaya. Texture: StarlingProjectile.png = strip 4 frame (30x30 per frame)
    public class StarlingProjectile : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            Main.projPet[Projectile.type] = true;
            ProjectileID.Sets.LightPet[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }
            if (player.HasBuff(ModContent.BuffType<StarlingBuff>()))
                Projectile.timeLeft = 2;

            // Melayang di dekat bahu player sambil naik-turun
            float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.2f + Projectile.whoAmI) * 6f;
            Vector2 target = player.Center + new Vector2(-42f * player.direction, -52f + bob);
            Vector2 delta = target - Projectile.Center;

            if (delta.Length() > 1200f)
            {
                Projectile.Center = target;
                Projectile.netUpdate = true;
            }

            Projectile.velocity = delta * 0.1f;
            if (Projectile.velocity.Length() > 14f)
                Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 14f;
            Projectile.rotation = Projectile.velocity.X * 0.04f;

            if (++Projectile.frameCounter >= 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Projectile.type];
            }

            Lighting.AddLight(Projectile.Center, 0.9f, 0.8f, 0.4f);

            if (Main.rand.NextBool(14))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f),
                    DustID.YellowStarDust, new Vector2(0f, 0.5f), 100, default, 0.8f);
                d.noGravity = true;
            }
        }
    }
}

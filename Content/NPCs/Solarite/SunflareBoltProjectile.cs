using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs
{
    // Bola api Sunflare Wisp. Texture: SunflareBoltProjectile.png (16x16)
    public class SunflareBoltProjectile : ModProjectile
    {
        public override string Texture => "CelestialArsenal/Content/NPCs/Solarite/SunflareBoltProjectile";

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.timeLeft = 260;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
        }

        public override void AI()
        {
            Projectile.rotation += 0.25f;
            Lighting.AddLight(Projectile.Center, 0.7f, 0.35f, 0.08f);
            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.OrangeTorch, Vector2.Zero, 100, default, 1.2f);
                d.noGravity = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 180);
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Gelombang api dari Solarite Blade. Texture: SolarWaveProjectile.png (24x26)
    public class SolarWaveProjectile : ModProjectile
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Weapons/SolarWaveProjectile";

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 40;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 12;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.velocity *= 0.985f;
            Projectile.alpha = (int)(255f * (1f - Projectile.timeLeft / 40f) * 0.8f);
            Lighting.AddLight(Projectile.Center, 0.8f, 0.4f, 0.1f);
            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), DustID.OrangeTorch, Projectile.velocity * 0.2f, 100, default, 1.2f);
                d.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 240);
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Texture: StellarChakramProjectile.png (32x32)
    public class StellarChakramProjectile : ModProjectile
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/StellarChakramProjectile";

        private int starCooldown;

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.aiStyle = ProjAIStyleID.Boomerang; // gerak boomerang bawaan game
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void PostAI()
        {
            if (starCooldown > 0)
                starCooldown--;

            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height,
                    DustID.YellowStarDust, 0f, 0f, 100, default, 0.9f);
                d.noGravity = true;
            }
        }

        // Tiap kena musuh melepas bintang pengejar (gratis, jeda 25 tick)
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer || starCooldown > 0)
                return;

            starCooldown = 25;
            Vector2 vel = Main.rand.NextVector2CircularEdge(1f, 1f) * 9f;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, vel,
                ModContent.ProjectileType<StarfallStarProjectile>(), (int)(Projectile.damage * 0.5f), 1f, Projectile.owner);
        }
    }
}

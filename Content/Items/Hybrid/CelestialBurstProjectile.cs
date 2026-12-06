using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Ledakan energi sesaat (tanpa sprite sendiri, hanya dust).
    // ai[0] = 0 -> ledakan kristal kecil, 1 -> Celestial Surge (besar)
    public class CelestialBurstProjectile : ModProjectile
    {
        public override string Texture => "CelestialArsenal/Content/Items/Weapons/OreBoltProjectile";

        private bool Large => Projectile.ai[0] == 1f;

        public override void SetDefaults()
        {
            Projectile.width = 110;
            Projectile.height = 110;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 6;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (Large)
            {
                Vector2 center = Projectile.Center;
                Projectile.width = 190;
                Projectile.height = 190;
                Projectile.Center = center;
            }
        }

        public override void AI()
        {
            if (Projectile.localAI[0] != 0f)
                return;
            Projectile.localAI[0] = 1f;

            Lighting.AddLight(Projectile.Center, Large ? new Vector3(1f, 0.6f, 0.9f) : new Vector3(0.4f, 0.7f, 1f));
            if (Main.dedServ)
                return;

            SoundEngine.PlaySound(Large ? SoundID.Item74 : SoundID.Item27, Projectile.Center);

            int count = Large ? 44 : 22;
            float radius = Large ? 95f : 55f;
            for (int i = 0; i < count; i++)
            {
                Vector2 dir = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / count);
                Dust d = Dust.NewDustPerfect(Projectile.Center + dir * radius * 0.35f,
                    i % 2 == 0 ? DustID.PinkFairy : DustID.BlueTorch, dir * (Large ? 7f : 4.5f), 100, default, Large ? 1.5f : 1.2f);
                d.noGravity = true;
            }
            for (int i = 0; i < (Large ? 12 : 6); i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.YellowStarDust,
                    Main.rand.NextVector2Circular(5f, 5f), 100, default, 1.3f);
                d.noGravity = true;
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X >= Projectile.Center.X ? 1 : -1;
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }
}

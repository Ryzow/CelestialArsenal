using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Gelombang sabit energi (menembus). Texture: HybridWaveProjectile.png (32x32, putih; diwarnai lewat kode)
    // ai[0] = 1 -> versi besar, ai[1] = indeks warna (OreBoltProjectile.Colors)
    public class HybridWaveProjectile : ModProjectile
    {
        public static int Spawn(IEntitySource source, Vector2 position, Vector2 velocity, int damage, float knockback,
            int owner, bool large, int colorIndex)
        {
            int index = Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<HybridWaveProjectile>(),
                damage, knockback, owner, large ? 1f : 0f, colorIndex);
            if (index >= 0 && index < Main.maxProjectiles)
                Main.projectile[index].penetrate = large ? 5 : 3;
            return index;
        }

        private bool Large => Projectile.ai[0] == 1f;
        private Color Tint => OreBoltProjectile.Colors[Math.Clamp((int)Projectile.ai[1], 0, OreBoltProjectile.Colors.Length - 1)];

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Projectile.penetrate = 3;
            Projectile.timeLeft = 45;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (Large)
            {
                Vector2 center = Projectile.Center;
                Projectile.width = 44;
                Projectile.height = 44;
                Projectile.Center = center;
            }
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.velocity *= 0.985f;
            Lighting.AddLight(Projectile.Center, Tint.ToVector3() * 0.6f);

            if (Projectile.timeLeft < 12)
                Projectile.alpha = (int)MathHelper.Lerp(255f, 0f, Projectile.timeLeft / 12f);

            if (!Main.dedServ && Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f),
                    DustID.PinkFairy, -Projectile.velocity * 0.15f, 100, default, 1f);
                d.noGravity = true;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return true;
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < 8; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PinkFairy,
                    Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.1f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            Vector2 origin = tex.Size() / 2f;
            float scale = Large ? 1.5f : 1f;
            float fade = 1f - Projectile.alpha / 255f;

            Color outer = Tint * (0.6f * fade);
            outer.A = 0;
            Color inner = Color.Lerp(Tint, Color.White, 0.65f) * fade;
            inner.A = 0;

            // jejak pendek di belakang
            for (int i = 1; i <= 3; i++)
            {
                Vector2 trail = pos - Projectile.velocity.SafeNormalize(Vector2.Zero) * (i * 7f * scale);
                Main.EntitySpriteDraw(tex, trail, null, outer * (0.35f / i), Projectile.rotation, origin, scale * 1.05f, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(tex, pos, null, outer, Projectile.rotation, origin, scale * 1.25f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(tex, pos, null, inner, Projectile.rotation, origin, scale, SpriteEffects.None, 0);
            return false;
        }
    }
}

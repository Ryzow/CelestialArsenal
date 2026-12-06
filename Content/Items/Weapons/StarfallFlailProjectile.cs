using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Bola flail. Texture: StarfallFlailProjectile.png (24x24), rantai: StarfallFlailChain.png (6x10)
    public class StarfallFlailProjectile : ModProjectile
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/StarfallFlailProjectile";

        private int starCooldown;

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = ProjAIStyleID.Flail; // gerak flail bawaan game
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Projectile.ownerHitCheck = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void PostAI()
        {
            if (starCooldown > 0)
                starCooldown--;

            if (Main.rand.NextBool(4))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height,
                    DustID.YellowStarDust, 0f, 0f, 100, default, 0.9f);
                d.noGravity = true;
            }
        }

        // Tiap kena musuh melepas satu bintang pengejar (jeda 30 tick, butuh mana)
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer || starCooldown > 0)
                return;

            Player player = Main.player[Projectile.owner];
            if (!CometMana.TryPay(player, ModContent.GetInstance<CelestialArsenalConfig>().StarManaCost))
                return;

            starCooldown = 30;
            Vector2 vel = Main.rand.NextVector2CircularEdge(1f, 1f) * 9f;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, vel,
                ModContent.ProjectileType<StarfallStarProjectile>(),
                (int)(Projectile.damage * 0.6f), 1f, Projectile.owner);
        }

        // Gambar rantai dari tangan player ke bola, lalu bolanya
        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            Texture2D chain = ModContent.Request<Texture2D>("CelestialArsenal/Content/Items/PreHardmode/Weapons/StarfallFlailChain").Value;
            Texture2D ball = TextureAssets.Projectile[Type].Value;

            Vector2 start = player.MountedCenter;
            Vector2 diff = Projectile.Center - start;
            float length = diff.Length();
            if (length > 1f)
            {
                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Vector2 dir = diff / length;
                for (float dist = chain.Height; dist < length - 8f; dist += chain.Height)
                {
                    Vector2 pos = start + dir * dist;
                    Main.EntitySpriteDraw(chain, pos - Main.screenPosition, null, Lighting.GetColor(pos.ToTileCoordinates()),
                        rotation, chain.Size() * 0.5f, 1f, SpriteEffects.None, 0);
                }
            }

            Main.EntitySpriteDraw(ball, Projectile.Center - Main.screenPosition, null, Color.White,
                Projectile.rotation, ball.Size() * 0.5f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}

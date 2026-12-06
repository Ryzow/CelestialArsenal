using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Legendary crystalline blade. Every swing fires a celestial energy slash; every third swing fires a fan of three.
    // Texture: AstralVerdict.png (56x56)
    public class AstralVerdict : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/AstralVerdict";
        private int swings;

        public override void SetDefaults()
        {
            Item.width = 56;
            Item.height = 56;

            Item.damage = 68;
            Item.DamageType = DamageClass.Melee;
            Item.knockBack = 6.5f;
            Item.crit = 8;
            Item.scale = 1.15f;

            Item.useTime = 21;
            Item.useAnimation = 21;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(gold: 8);
            Item.rare = ItemRarityID.Pink;

            Item.shoot = ModContent.ProjectileType<AstralVerdictSlashProjectile>();
            Item.shootSpeed = 15f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            swings++;
            int count = swings % 3 == 0 ? 3 : 1;
            for (int i = 0; i < count; i++)
            {
                float offset = count == 1 ? 0f : (i - 1) * 0.2f;
                Projectile.NewProjectile(source, position, velocity.RotatedBy(offset), type,
                    (int)(damage * (count == 1 ? 1f : 0.7f)), knockback, player.whoAmI);
            }
            return false;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.BlueCrystalShard, 0f, 0f, 100, default, 1.1f);
                d.noGravity = true;
            }
        }
    }
}

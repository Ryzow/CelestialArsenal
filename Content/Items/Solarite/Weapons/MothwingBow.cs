using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    public class MothwingBow : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Weapons/MothwingBow";

        private int shots;

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 40;
            Item.damage = 36;
            Item.DamageType = DamageClass.Ranged;
            Item.knockBack = 2f;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 21;
            Item.useAnimation = 21;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item5;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 8.5f;
            Item.useAmmo = AmmoID.Arrow;
            Item.value = Item.sellPrice(silver: 75) * 4;
            Item.rare = ItemRarityID.LightRed;
        }

        // Anak panah kedua melesat sedikit menyamping
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity.RotatedBy(0.1f), type, damage, knockback, player.whoAmI);

            // Setiap tembakan ke-4 melepas percikan cahaya pengejar
            if (++shots % 4 == 0)
            {
                int i = Projectile.NewProjectile(source, position, velocity * 0.8f, ModContent.ProjectileType<SunflareStaffBolt>(), (int)(damage * 0.8f), knockback, player.whoAmI, 1f, 1f);
                Main.projectile[i].DamageType = DamageClass.Ranged;
            }
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<MothScale>(), 12)
                .AddIngredient(ModContent.ItemType<SolariteBar>(), 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

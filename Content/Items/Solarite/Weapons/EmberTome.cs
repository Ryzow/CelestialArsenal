using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    public class EmberTome : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Weapons/EmberTome";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 32;
            Item.damage = 29;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 10;
            Item.knockBack = 2f;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item8;
            Item.shoot = ModContent.ProjectileType<SunflareStaffBolt>();
            Item.shootSpeed = 7f;
            Item.value = Item.sellPrice(silver: 70) * 4;
            Item.rare = ItemRarityID.LightRed;
        }

        // Tiga bola api kecil yang mengejar musuh
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = -1; i <= 1; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.2f), type, damage, knockback, player.whoAmI, 1f, 1f);
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<FlareEssence>(), 6)
                .AddIngredient(ModContent.ItemType<SolariteBar>(), 5)
                .AddIngredient(ItemID.Book, 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

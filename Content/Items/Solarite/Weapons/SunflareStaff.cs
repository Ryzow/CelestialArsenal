using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    public class SunflareStaff : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Weapons/SunflareStaff";

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 36;
            Item.damage = 49;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 7;
            Item.knockBack = 3f;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item20;
            Item.shoot = ModContent.ProjectileType<SunflareStaffBolt>();
            Item.shootSpeed = 8f;
            Item.value = Item.sellPrice(silver: 80) * 4;
            Item.rare = ItemRarityID.LightRed;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<FlareEssence>(), 8)
                .AddIngredient(ModContent.ItemType<SolariteBar>(), 8)
                .AddIngredient(ItemID.FallenStar, 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

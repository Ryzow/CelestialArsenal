using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Materials
{
    public class RadiantAlloy : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Materials/RadiantAlloy";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 20) * 4;
            Item.rare = ItemRarityID.LightRed;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<SolariteBar>(), 1)
                .AddIngredient(ModContent.ItemType<FlareEssence>(), 1)
                .AddIngredient(ModContent.ItemType<SunGel>(), 2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

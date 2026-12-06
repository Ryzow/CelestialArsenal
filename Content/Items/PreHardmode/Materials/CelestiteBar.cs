using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Materials
{
    // Texture: CelestiteBar.png (22x18)
    public class CelestiteBar : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/CelestiteBar";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 59;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<CelestiteBarTile>());
            Item.width = 22;
            Item.height = 18;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 10);
            Item.rare = ItemRarityID.Orange;
        }

        // 5 Celestite Ore -> 1 Celestite Bar di Furnace
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<CelestiteOre>(), 5)
                .AddTile(TileID.Furnaces)
                .Register();
        }
    }
}

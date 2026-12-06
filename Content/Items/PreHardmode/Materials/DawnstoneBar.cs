using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Materials
{
    // Texture: DawnstoneBar.png (22x18)
    public class DawnstoneBar : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/DawnstoneBar";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 61;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<DawnstoneBarTile>());
            Item.width = 22;
            Item.height = 18;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 1, copper: 20);
            Item.rare = ItemRarityID.White;
        }

        // 3 Dawnstone Ore -> 1 Dawnstone Bar di Furnace
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<DawnstoneOre>(), 3)
                .AddTile(TileID.Furnaces)
                .Register();
        }
    }
}

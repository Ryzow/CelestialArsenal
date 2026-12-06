using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Materials
{
    // Texture: MoonsilverBar.png (22x18)
    public class MoonsilverBar : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/MoonsilverBar";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 63;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<MoonsilverBarTile>());
            Item.width = 22;
            Item.height = 18;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 2, copper: 40);
            Item.rare = ItemRarityID.Blue;
        }

        // 3 Moonsilver Ore -> 1 Moonsilver Bar di Furnace
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<MoonsilverOre>(), 3)
                .AddTile(TileID.Furnaces)
                .Register();
        }
    }
}

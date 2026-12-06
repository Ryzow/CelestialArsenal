using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Materials
{
    // Texture: AstraliteBar.png (22x18)
    public class AstraliteBar : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/Materials/AstraliteBar";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 69;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AstraliteBarTile>());
            Item.width = 22;
            Item.height = 18;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 20);
            Item.rare = ItemRarityID.LightRed;
        }

        // 5 Astralite Ore -> 1 Astralite Bar di Furnace
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AstraliteOre>(), 5)
                .AddTile(TileID.Furnaces)
                .Register();
        }
    }
}

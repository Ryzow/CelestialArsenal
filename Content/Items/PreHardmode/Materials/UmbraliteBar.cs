using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Materials
{
    // Texture: UmbraliteBar.png (22x18)
    public class UmbraliteBar : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/UmbraliteBar";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 67;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<UmbraliteBarTile>());
            Item.width = 22;
            Item.height = 18;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 10) * 4;
            Item.rare = ItemRarityID.LightPurple;
        }

        // 4 Umbralite Ore -> 1 Umbralite Bar di Adamantite/Titanium Forge
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<UmbraliteOre>(), 4)
                .AddTile(TileID.AdamantiteForge)
                .Register();
        }
    }
}

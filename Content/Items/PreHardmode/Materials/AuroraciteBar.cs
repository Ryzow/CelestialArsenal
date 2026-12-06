using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Materials
{
    // Texture: AuroraciteBar.png (22x18)
    public class AuroraciteBar : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/AuroraciteBar";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 65;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AuroraciteBarTile>());
            Item.width = 22;
            Item.height = 18;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 4, copper: 80) * 4;
            Item.rare = ItemRarityID.Pink;
        }

        // 4 Auroracite Ore -> 1 Auroracite Bar di Adamantite/Titanium Forge
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AuroraciteOre>(), 4)
                .AddTile(TileID.AdamantiteForge)
                .Register();
        }
    }
}

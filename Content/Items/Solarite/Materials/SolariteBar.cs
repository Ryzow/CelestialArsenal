using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Materials
{
    // Texture: SolariteBar.png (22x18)
    public class SolariteBar : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Materials/SolariteBar";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 58;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<SolariteBarTile>());
            Item.width = 22;
            Item.height = 18;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 8) * 4;
            Item.rare = ItemRarityID.LightRed;
        }

        // 4 Solarite Ore -> 1 Solarite Bar di Hellforge
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<SolariteOre>(), 4)
                .AddTile(TileID.Hellforge)
                .Register();
        }
    }
}

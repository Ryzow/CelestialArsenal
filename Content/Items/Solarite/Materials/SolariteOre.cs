using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Materials
{
    // Texture: SolariteOre.png (16x16)
    public class SolariteOre : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Materials/SolariteOre";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 57;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<SolariteOreTile>());
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 1, copper: 50) * 4;
            Item.rare = ItemRarityID.LightRed;
        }
    }
}

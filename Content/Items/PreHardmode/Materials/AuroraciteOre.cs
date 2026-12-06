using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Materials
{
    // Texture: AuroraciteOre.png (16x16)
    public class AuroraciteOre : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/AuroraciteOre";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 64;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AuroraciteOreTile>());
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 1, copper: 20) * 4;
            Item.rare = ItemRarityID.Pink;
        }
    }
}

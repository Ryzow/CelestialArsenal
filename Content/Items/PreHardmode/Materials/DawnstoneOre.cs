using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Materials
{
    // Texture: DawnstoneOre.png (16x16)
    public class DawnstoneOre : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/DawnstoneOre";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 60;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<DawnstoneOreTile>());
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(copper: 40);
            Item.rare = ItemRarityID.White;
        }
    }
}

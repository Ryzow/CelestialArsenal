using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Materials
{
    // Texture: UmbraliteOre.png (16x16)
    public class UmbraliteOre : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/UmbraliteOre";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 66;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<UmbraliteOreTile>());
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 2, copper: 50) * 4;
            Item.rare = ItemRarityID.LightPurple;
        }
    }
}

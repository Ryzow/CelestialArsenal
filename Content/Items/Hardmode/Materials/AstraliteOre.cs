using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Materials
{
    // Texture: AstraliteOre.png (16x16)
    public class AstraliteOre : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/Materials/AstraliteOre";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 68;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AstraliteOreTile>());
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 4);
            Item.rare = ItemRarityID.LightRed;
        }
    }
}

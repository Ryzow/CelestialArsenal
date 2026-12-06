using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Materials
{
    // Cangkang Meteorite Crawler. Texture: CrawlerShell.png (16x14)
    public class CrawlerShell : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/CrawlerShell";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 14;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 5);
            Item.rare = ItemRarityID.Orange;
        }
    }
}

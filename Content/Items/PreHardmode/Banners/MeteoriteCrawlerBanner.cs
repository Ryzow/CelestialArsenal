using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Banners
{
    // Banner Meteorite Crawler. Texture: MeteoriteCrawlerBanner.png (12x36)
    public class MeteoriteCrawlerBanner : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Banners/MeteoriteCrawlerBanner";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<MonsterBanner>(), (int)MonsterBanner.StyleID.MeteoriteCrawler);
            Item.width = 12;
            Item.height = 36;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.buyPrice(silver: 10);
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Banners
{
    // Banner Starbound Slime. Texture: StarboundSlimeBanner.png (12x36)
    public class StarboundSlimeBanner : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Banners/StarboundSlimeBanner";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<MonsterBanner>(), (int)MonsterBanner.StyleID.StarboundSlime);
            Item.width = 12;
            Item.height = 36;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.buyPrice(silver: 10);
        }
    }
}

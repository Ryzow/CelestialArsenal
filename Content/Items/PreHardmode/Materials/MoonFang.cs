using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Materials
{
    // Drop Moonfang Prowler. Texture: MoonFang.png (12x18)
    public class MoonFang : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/MoonFang";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.width = 12;
            Item.height = 18;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 12);
            Item.rare = ItemRarityID.Blue;
        }
    }
}

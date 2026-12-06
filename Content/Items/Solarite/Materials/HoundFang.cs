using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Materials
{
    public class HoundFang : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Materials/HoundFang";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.width = 14;
            Item.height = 22;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 5) * 4;
            Item.rare = ItemRarityID.LightRed;
        }
    }
}

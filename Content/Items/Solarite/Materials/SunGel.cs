using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Materials
{
    public class SunGel : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Materials/SunGel";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 14;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(copper: 40) * 4;
            Item.rare = ItemRarityID.LightRed;
        }
    }
}

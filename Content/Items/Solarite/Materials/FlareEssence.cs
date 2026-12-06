using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Materials
{
    public class FlareEssence : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Materials/FlareEssence";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 20;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 8) * 4;
            Item.rare = ItemRarityID.LightRed;
        }
    }
}

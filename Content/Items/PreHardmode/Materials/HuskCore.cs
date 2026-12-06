using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Materials
{
    // Inti Comet Husk. Texture: HuskCore.png (14x14)
    public class HuskCore : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/HuskCore";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.width = 14;
            Item.height = 14;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 5);
            Item.rare = ItemRarityID.Orange;
        }
    }
}

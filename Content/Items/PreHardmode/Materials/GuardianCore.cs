using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Materials
{
    // Drop Dawnstone Guardian. Texture: GuardianCore.png (20x20)
    public class GuardianCore : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/GuardianCore";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 50);
            Item.rare = ItemRarityID.Green;
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Materials
{
    // Drop Dawnmote dan Dawnstone Guardian. Texture: DawnShard.png (14x18)
    public class DawnShard : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/DawnShard";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.width = 14;
            Item.height = 18;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 8);
            Item.rare = ItemRarityID.White;
        }
    }
}

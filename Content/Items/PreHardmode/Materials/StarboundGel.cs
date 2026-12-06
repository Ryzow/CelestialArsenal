using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Materials
{
    // Gel dari Starbound Slime. Texture: StarboundGel.png (14x12)
    public class StarboundGel : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/StarboundGel";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.width = 14;
            Item.height = 12;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 5);
            Item.rare = ItemRarityID.Orange;
        }
    }
}

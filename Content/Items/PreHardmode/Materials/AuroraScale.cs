using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Materials
{
    // Drop Aurora Sprite dan Frostlight Acolyte (setelah Eye of Cthulhu). Texture: AuroraScale.png (16x16)
    public class AuroraScale : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/AuroraScale";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 20);
            Item.rare = ItemRarityID.Green;
        }
    }
}

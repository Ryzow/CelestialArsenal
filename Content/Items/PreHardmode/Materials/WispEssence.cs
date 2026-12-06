using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Materials
{
    // Esensi Celestite Wisp. Texture: WispEssence.png (14x16)
    public class WispEssence : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Materials/WispEssence";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.width = 14;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 5);
            Item.rare = ItemRarityID.Orange;
        }
    }
}

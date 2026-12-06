using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Main crafting material of the Ascendant. Guaranteed from defeating Humanoid Ascendant. Texture: AscendantStarCore.png (24x24)
    public class AscendantStarCore : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/AscendantStarCore";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
            ItemID.Sets.ItemNoGravity[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(gold: 2);
            Item.rare = ItemRarityID.Pink;
        }

        public override void PostUpdate() => Lighting.AddLight(Item.Center, 0.3f, 0.6f, 0.9f);
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Crafting material for future celestial equipment. Texture: FragmentsOfEternity.png (22x24)
    public class FragmentsOfEternity : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/FragmentsOfEternity";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 75);
            Item.rare = ItemRarityID.Pink;
        }

        public override void PostUpdate() => Lighting.AddLight(Item.Center, 0.2f, 0.4f, 0.7f);
    }
}

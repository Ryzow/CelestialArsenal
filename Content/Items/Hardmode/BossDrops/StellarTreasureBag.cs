using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.NPCs.Bosses;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Treasure Bag (Expert dan Master). Texture: StellarTreasureBag.png (25x32)
    public class StellarTreasureBag : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/StellarTreasureBag";
        public override void SetStaticDefaults()
        {
            ItemID.Sets.BossBag[Type] = true;
            ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
            Item.ResearchUnlockCount = 3;
        }

        public override void SetDefaults()
        {
            Item.width = 25;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
        }

        public override bool CanRightClick() => true;

        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.OneFromOptions(1,
                ModContent.ItemType<AethelredGreatblade>(),
                ModContent.ItemType<StellarCoreStaff>(),
                ModContent.ItemType<StellarChakram>()));
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<HeartOfTheGolem>(), 1));
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<StellarCore>(), 1, 9, 13));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<StellarGolem>()));
        }
    }
}

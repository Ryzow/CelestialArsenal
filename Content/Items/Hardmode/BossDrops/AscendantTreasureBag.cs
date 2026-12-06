using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Expert/Master bag from Humanoid Ascendant. Star Core + Fragments drop directly from the boss in every mode;
    // the bag adds the gear drops at higher odds than Classic. Texture: AscendantTreasureBag.png (25x32, recolor of StellarTreasureBag)
    public class AscendantTreasureBag : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/AscendantTreasureBag";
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
            // Astral Verdict - 25% chance
            itemLoot.Add(ItemDropRule.Common(
                ModContent.ItemType<AstralVerdict>(), 4, 1, 1));

            // Ascendant Mantle - 40% chance
            itemLoot.Add(ItemDropRule.Common(
                ModContent.ItemType<AscendantMantle>(), 5, 1, 1));

            // Fragments of Eternity - 4-8 guaranteed
            itemLoot.Add(ItemDropRule.Common(
                ModContent.ItemType<FragmentsOfEternity>(), 1, 4, 8));
        }
    }
}

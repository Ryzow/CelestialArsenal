using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Items.Weapons;
using CelestialArsenal.Content.NPCs.Bosses;

namespace CelestialArsenal.Content.Items.BossDrops
{
    public class DuskbladeTreasureBag : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/DuskbladeTreasureBag";

        public override void SetStaticDefaults()
        {
            ItemID.Sets.BossBag[Type] = true;
            Item.ResearchUnlockCount = 3;
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
        }

        public override bool CanRightClick() => true;

        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<UmbraliteReaper>(), 1));
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<DuskbladeCrest>(), 1));
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<UmbraliteBar>(), 1, 20, 30));
            itemLoot.Add(ItemDropRule.Common(ItemID.SoulofNight, 1, 15, 25));
            itemLoot.Add(ItemDropRule.Common(ItemID.SoulofFright, 1, 10, 16));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<DuskbladeKnight>()));
        }
    }
}

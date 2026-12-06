using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.NPCs.Bosses;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Summons Stellar Golem: Ascendant. Post-Moon Lord boss; it only exists as the disguised twist of the Stellar Golem fight until then. Texture: AscendantSigil.png (32x32)
    public class AscendantSigil : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/AscendantSigil";
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 14;
            ItemID.Sets.ItemNoGravity[Type] = true;
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.Cyan;
            Item.useAnimation = 45;
            Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
        }

        public override bool CanUseItem(Player player)
        {
            return NPC.downedMoonlord
                && !NPC.AnyNPCs(ModContent.NPCType<StellarGolemAscendant>())
                && !NPC.AnyNPCs(ModContent.NPCType<StellarGolem>());
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Roar, player.position);
                int type = ModContent.NPCType<StellarGolemAscendant>();

                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.SpawnOnPlayer(player.whoAmI, type);
                else
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            }
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<StellarCore>(), 8)
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 15)
                .AddIngredient(ItemID.FallenStar, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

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
    // Item pemanggil Duskblade Knight. Hanya dapat dipakai malam hari setelah ketiga mech boss dikalahkan.
    public class DuskSigil : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/DuskSigil";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 3;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 14;
        }

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 32;
            Item.maxStack = 20;
            Item.value = Item.sellPrice(gold: 2);
            Item.rare = ItemRarityID.Lime;
            Item.useAnimation = 40;
            Item.useTime = 40;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
        }

        public override bool CanUseItem(Player player)
        {
            return !Main.dayTime && HardmodeProgression.Stage3 && !NPC.AnyNPCs(ModContent.NPCType<DuskbladeKnight>());
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Roar, player.position);
                int type = ModContent.NPCType<DuskbladeKnight>();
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
                .AddIngredient(ModContent.ItemType<UmbraliteBar>(), 12)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddIngredient(ItemID.SoulofFright, 6)
                .AddIngredient(ItemID.SoulofSight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

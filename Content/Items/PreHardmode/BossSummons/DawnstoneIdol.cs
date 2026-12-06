using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.NPCs.MiniBosses;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Memanggil Dawnstone Guardian. Siang hari, setelah Eye of Cthulhu, sebelum Hardmode. Texture: DawnstoneIdol.png (20x34)
    public class DawnstoneIdol : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/BossSummons/DawnstoneIdol";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 3;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 34;
            Item.maxStack = 20;
            Item.value = Item.sellPrice(silver: 50);
            Item.rare = ItemRarityID.Green;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
        }

        public override bool CanUseItem(Player player)
        {
            return Main.dayTime && Main.hardMode
                && !NPC.AnyNPCs(ModContent.NPCType<DawnstoneGuardian>());
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Roar, player.position);
                int type = ModContent.NPCType<DawnstoneGuardian>();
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
                .AddIngredient(ModContent.ItemType<DawnstoneBar>(), 8)
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 4)
                .AddIngredient(ModContent.ItemType<DawnShard>(), 6)
                .AddIngredient(ModContent.ItemType<MoonFang>(), 3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

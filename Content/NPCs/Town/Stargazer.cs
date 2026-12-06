using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.Accessories;
using CelestialArsenal.Content.Items.Consumables;
using CelestialArsenal.Content.Items.Weapons;
using CelestialArsenal.Content.Items.Armor;

namespace CelestialArsenal.Content.NPCs.Town
{
    // NPC kota: astronom penjual item Starfall.
    // Texture: Stargazer.png (40x1400, 25 frame seperti template ExamplePerson), Stargazer_Head.png (16x16)
    [AutoloadHead]
    public class Stargazer : ModNPC
    {
        public const string ShopName = "Shop";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.ExtraFramesCount[Type] = 9;
            NPCID.Sets.AttackFrameCount[Type] = 4;
            NPCID.Sets.DangerDetectRange[Type] = 700;
            NPCID.Sets.AttackType[Type] = 0;
            NPCID.Sets.AttackTime[Type] = 90;
            NPCID.Sets.AttackAverageChance[Type] = 30;
            NPCID.Sets.HatOffsetY[Type] = 4;

            // Suka hutan dan Wizard, tidak suka gurun dan Demolitionist
            NPC.Happiness
                .SetBiomeAffection<ForestBiome>(AffectionLevel.Like)
                .SetBiomeAffection<DesertBiome>(AffectionLevel.Dislike)
                .SetNPCAffection(NPCID.Wizard, AffectionLevel.Love)
                .SetNPCAffection(NPCID.Merchant, AffectionLevel.Like)
                .SetNPCAffection(NPCID.Demolitionist, AffectionLevel.Dislike);
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 15;
            NPC.lifeMax = 250;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;
            AnimationType = NPCID.Guide;
        }

        // Pindah ke kota setelah Eye of Cthulhu kalah (0.4.0; sebelumnya setelah boss jahat pertama)
        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            return NPC.downedBoss1;
        }

        public override List<string> SetNPCNameList()
        {
            return new List<string> { "Orion", "Altair", "Vega", "Lyra", "Castor", "Sirius" };
        }

        public override string GetChat()
        {
            WeightedRandom<string> chat = new WeightedRandom<string>();
            for (int i = 1; i <= 4; i++)
                chat.Add(Language.GetTextValue("Mods.CelestialArsenal.Dialogue.Stargazer.StandardDialogue" + i));
            chat.Add(Language.GetTextValue("Mods.CelestialArsenal.Dialogue.Stargazer.EyeDialogue"));
            if (NPC.downedBoss2)
                chat.Add(Language.GetTextValue("Mods.CelestialArsenal.Dialogue.Stargazer.CelestiteDialogue"), 2.0);
            if (StarfallNightSystem.Active)
                chat.Add(Language.GetTextValue("Mods.CelestialArsenal.Dialogue.Stargazer.StarfallNightDialogue"), 4.0);
            return chat;
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            button = Language.GetTextValue("LegacyInterface.28");
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
                shopName = ShopName;
        }

        public override void AddShops()
        {
            new NPCShop(Type, ShopName)
                // Setelah Eye of Cthulhu (saat Stargazer datang)
                .Add(ItemID.FallenStar)
                .Add<StarfallBlade>()
                .Add<StarfallLance>()
                // Setelah Eater of Worlds / Brain of Cthulhu
                .Add<StarfallHood>(Condition.DownedEowOrBoc)
                .Add<StarfallGreathelm>(Condition.DownedEowOrBoc)
                .Add<StarfallSpellhat>(Condition.DownedEowOrBoc)
                .Add<StarfallVisor>(Condition.DownedEowOrBoc)
                .Add<StarfallHornedMask>(Condition.DownedEowOrBoc)
                .Add<StarfallCuirass>(Condition.DownedEowOrBoc)
                .Add<StarfallGreaves>(Condition.DownedEowOrBoc)
                .Add<StarfallCharm>(Condition.DownedEowOrBoc)
                .Add<StarlightElixir>(Condition.DownedEowOrBoc)
                .Register();
        }

        // Menembakkan bintang saat membela diri
        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 24;
            knockback = 2f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 20;
            randExtraCooldown = 12;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ModContent.ProjectileType<StarfallStarProjectile>();
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 8f;
            randomOffset = 1f;
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.Banners;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.NPCs
{
    // Slime kosmik yang muncul di permukaan pada malam hari.
    // Texture: StarboundSlime.png = strip 12 frame (36x33): 0-3 diam, 4-7 melayang, 8-10 menyerang, 11 terkena hit
    public class StarboundSlime : ModNPC
    {
        private int hitTimer;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 12;
        }

        public override void SetDefaults()
        {
            NPC.width = 30;
            NPC.height = 24;
            NPC.damage = 22;
            NPC.defense = 5;
            NPC.lifeMax = 60;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 150f;
            NPC.knockBackResist = 0.4f;
            NPC.aiStyle = NPCAIStyleID.Slime;
            AIType = NPCID.BlueSlime;
            Banner = Type;
            BannerItem = ModContent.ItemType<StarboundSlimeBanner>();
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            // Lebih sering muncul saat Starfall Night
            return !Main.dayTime && spawnInfo.Player.ZoneOverworldHeight ? 0.3f * StarfallNightSystem.SpawnBoost : 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarboundGel>(), 1, 1, 3));
            npcLoot.Add(ItemDropRule.Common(ItemID.FallenStar, 5));
            // Celestite baru ada setelah boss jahat pertama kalah
            npcLoot.Add(ItemDropRule.ByCondition(new DownedEvilBossDropCondition(), ModContent.ItemType<CelestiteOre>(), 12, 1, 2));
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            hitTimer = 8;
            int count = NPC.life <= 0 ? 24 : 5;
            for (int i = 0; i < count; i++)
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height,
                    i % 3 == 0 ? DustID.YellowStarDust : DustID.BlueTorch, hit.HitDirection * 2f, -2f, 100, default, 1.1f);
                d.noGravity = true;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            int frame;
            if (hitTimer > 0)
            {
                hitTimer--;
                frame = 11;
            }
            else if (NPC.velocity.Y < -3f)
                frame = 8 + (int)(NPC.frameCounter / 4 % 3);
            else if (NPC.velocity.Y != 0f)
                frame = 4 + (int)(NPC.frameCounter / 6 % 4);
            else
                frame = (int)(NPC.frameCounter / 10 % 4);

            NPC.frame.Y = frame * frameHeight;
        }

        public override void PostAI()
        {
            Lighting.AddLight(NPC.Center, 0.1f, 0.15f, 0.35f);
        }
    }
}

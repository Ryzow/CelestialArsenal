using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.Banners;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.NPCs
{
    // Zombie berbatu yang terbakar api biru. Muncul di permukaan saat malam setelah Eye of Cthulhu dikalahkan.
    // Texture: CometHusk.png = strip 12 frame (38x50): 0-3 diam, 4-7 berjalan, 8-10 menyerang, 11 terkena hit
    public class CometHusk : ModNPC
    {
        private const float MaxSpeed = 1.7f;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 12;
        }

        public override void SetDefaults()
        {
            NPC.width = 24;
            NPC.height = 46;
            NPC.damage = 30;
            NPC.defense = 12;
            NPC.lifeMax = 130;
            NPC.HitSound = SoundID.NPCHit2;
            NPC.DeathSound = SoundID.NPCDeath2;
            NPC.value = 300f;
            NPC.knockBackResist = 0.4f;
            NPC.aiStyle = NPCAIStyleID.Fighter;
            AIType = NPCID.Zombie;
            Banner = Type;
            BannerItem = ModContent.ItemType<CometHuskBanner>();
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            return !Main.dayTime && spawnInfo.Player.ZoneOverworldHeight && NPC.downedBoss1 ? 0.3f : 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<HuskCore>(), 1, 1, 1));
            // Celestite baru ada setelah boss jahat pertama kalah
            npcLoot.Add(ItemDropRule.ByCondition(new DownedEvilBossDropCondition(), ModContent.ItemType<CelestiteOre>(), 3, 2, 4));
            npcLoot.Add(ItemDropRule.Common(ItemID.FallenStar, 6));
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            int count = NPC.life <= 0 ? 26 : 5;
            for (int i = 0; i < count; i++)
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height,
                    i % 3 == 0 ? DustID.BlueTorch : DustID.Stone, hit.HitDirection * 2f, -2f, 100, default, 1.1f);
                d.noGravity = i % 3 == 0;
            }
        }

        public override void PostAI()
        {
            if (Main.rand.NextBool(8))
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, 8, DustID.BlueTorch, 0f, -1.5f, 100, default, 1f);
                d.noGravity = true;
            }
        }

        // Setelah AI bawaan (loncat, pintu, lereng) berjalan, pastikan makhluk ini
        // selalu mengejar player terdekat dan tidak berjalan lurus ke satu arah saja
        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
                return;

            int dir = target.Center.X > NPC.Center.X ? 1 : -1;
            NPC.direction = dir;
            NPC.spriteDirection = dir;

            if (Math.Sign(NPC.velocity.X) != dir)
                NPC.velocity.X *= 0.85f;
            NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X + dir * 0.08f, -MaxSpeed, MaxSpeed);
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            Player target = Main.player[NPC.target];
            int frame;
            if (target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 60f)
                frame = 8 + (int)(NPC.frameCounter / 6 % 3);
            else if (System.Math.Abs(NPC.velocity.X) > 0.2f)
                frame = 4 + (int)(NPC.frameCounter / 6 % 4);
            else
                frame = (int)(NPC.frameCounter / 10 % 4);

            NPC.frame.Y = frame * frameHeight;
        }
    }
}

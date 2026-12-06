using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Banners;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.NPCs
{
    // Makhluk batu meteor. Muncul di area Meteorite dan jarang di bawah tanah. Mengejar player terdekat.
    // Texture: MeteoriteCrawler.png = strip 12 frame (36x34): 0-3 diam, 4-7 berjalan, 8-10 menyerang, 11 terkena hit
    public class MeteoriteCrawler : ModNPC
    {
        private const float MaxSpeed = 2.3f;

        private int hitTimer;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 12;
        }

        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 22;
            NPC.damage = 24;
            NPC.defense = 9;
            NPC.lifeMax = 75;
            NPC.HitSound = SoundID.NPCHit2;
            NPC.DeathSound = SoundID.NPCDeath2;
            NPC.value = 200f;
            NPC.knockBackResist = 0.5f;
            NPC.aiStyle = NPCAIStyleID.Fighter;
            AIType = NPCID.Zombie;
            Banner = Type;
            BannerItem = ModContent.ItemType<MeteoriteCrawlerBanner>();
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (spawnInfo.Player.ZoneMeteor)
                return 1.2f;
            if (spawnInfo.Player.ZoneDirtLayerHeight || spawnInfo.Player.ZoneRockLayerHeight)
                return 0.04f;
            return 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CrawlerShell>(), 1, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ItemID.Meteorite, 3, 3, 6));
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            hitTimer = 8;
            int count = NPC.life <= 0 ? 20 : 4;
            for (int i = 0; i < count; i++)
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height,
                    i % 2 == 0 ? DustID.Torch : DustID.Stone, hit.HitDirection * 2f, -2f, 100, default, 1.1f);
                d.noGravity = i % 2 == 0;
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
            if (hitTimer > 0)
            {
                hitTimer--;
                frame = 11;
            }
            else if (target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 56f)
                frame = 8 + (int)(NPC.frameCounter / 6 % 3);
            else if (System.Math.Abs(NPC.velocity.X) > 0.2f)
                frame = 4 + (int)(NPC.frameCounter / 6 % 4);
            else
                frame = (int)(NPC.frameCounter / 10 % 4);

            NPC.frame.Y = frame * frameHeight;
        }
    }
}

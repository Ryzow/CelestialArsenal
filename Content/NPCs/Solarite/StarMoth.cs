using System;
using Microsoft.Xna.Framework;
using Terraria;
using CelestialArsenal.Common;
using Terraria.ID;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.NPCs;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.NPCs
{
    // Texture: StarMoth.png = strip 8 frame (kepakan sayap)
    public class StarMoth : ModNPC
    {
        public override string Texture => "CelestialArsenal/Content/NPCs/Solarite/StarMoth";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;
        }

        public override void SetDefaults()
        {
            NPC.width = 28;
            NPC.height = 20;
            NPC.damage = 48;
            NPC.defense = 17;
            NPC.lifeMax = 240;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath4;
            NPC.value = 1200f;
            NPC.knockBackResist = 0.6f;
            NPC.noGravity = true;
            NPC.aiStyle = NPCAIStyleID.Bat;
            AIType = NPCID.CaveBat;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!HardmodeProgression.Stage1)
                return 0f;
            return !Main.dayTime && spawnInfo.Player.ZoneOverworldHeight ? 0.2f : 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MothScale>(), 2, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ItemID.FallenStar, 8));
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Confused, 150);
        }

        public override void PostAI()
        {
            Lighting.AddLight(NPC.Center, 0.35f, 0.15f, 0.4f);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            int count = NPC.life <= 0 ? 16 : 3;
            for (int i = 0; i < count; i++)
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, i % 2 == 0 ? DustID.PurpleTorch : DustID.YellowStarDust, hit.HitDirection * 2f, -1f, 100, default, 1f);
                d.noGravity = true;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            NPC.frame.Y = (int)(NPC.frameCounter / 3 % 8) * frameHeight;
            NPC.spriteDirection = NPC.direction;
        }
    }
}

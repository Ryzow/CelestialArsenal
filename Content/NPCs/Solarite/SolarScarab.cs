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
    // Texture: SolarScarab.png = strip 8 frame (animasi berjalan)
    public class SolarScarab : ModNPC
    {
        public override string Texture => "CelestialArsenal/Content/NPCs/Solarite/SolarScarab";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;
        }

        public override void SetDefaults()
        {
            NPC.width = 28;
            NPC.height = 20;
            NPC.damage = 53;
            NPC.defense = 20;
            NPC.lifeMax = 360;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 1600f;
            NPC.knockBackResist = 0.5f;
            NPC.aiStyle = NPCAIStyleID.Fighter;
            AIType = NPCID.Zombie;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!HardmodeProgression.Stage1)
                return 0f;
            return spawnInfo.Player.ZoneDirtLayerHeight || spawnInfo.Player.ZoneRockLayerHeight ? 0.22f : 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ScarabCarapace>(), 2, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SolariteOre>(), 4, 2, 5));
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Slow, 120);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            int count = NPC.life <= 0 ? 20 : 4;
            for (int i = 0; i < count; i++)
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.OrangeTorch, hit.HitDirection * 2f, -2f, 100, default, 1.1f);
                d.noGravity = i % 2 == 0;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            if (Math.Abs(NPC.velocity.X) > 0.2f)
            {
                NPC.frameCounter++;
                NPC.frame.Y = (int)(NPC.frameCounter / 5 % 8) * frameHeight;
            }
            else
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = 0;
            }
        }
    }
}

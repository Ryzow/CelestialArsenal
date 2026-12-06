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
    // Texture: SunbakedSlime.png = strip 8 frame (denyut gel)
    public class SunbakedSlime : ModNPC
    {
        public override string Texture => "CelestialArsenal/Content/NPCs/Solarite/SunbakedSlime";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;
        }

        public override void SetDefaults()
        {
            NPC.width = 28;
            NPC.height = 20;
            NPC.damage = 43;
            NPC.defense = 19;
            NPC.lifeMax = 330;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 960f;
            NPC.knockBackResist = 0.4f;
            NPC.aiStyle = NPCAIStyleID.Slime;
            AIType = NPCID.BlueSlime;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!HardmodeProgression.Stage1)
                return 0f;
            return Main.dayTime && spawnInfo.Player.ZoneOverworldHeight ? 0.18f : 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SunGel>(), 1, 2, 5));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SolariteOre>(), 5, 1, 3));
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.OnFire, 150);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            int count = NPC.life <= 0 ? 16 : 3;
            for (int i = 0; i < count; i++)
                Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.OrangeTorch, hit.HitDirection * 2f, -1f, 100, default, 1f);
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            int f = (int)(NPC.frameCounter / 6 % 4);
            if (NPC.velocity.Y != 0f)
                f += 4;
            NPC.frame.Y = f * frameHeight;
        }
    }
}

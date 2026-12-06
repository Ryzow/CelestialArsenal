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
    // Texture: AshenHound.png = strip 8 frame (animasi berjalan)
    public class AshenHound : ModNPC
    {
        public override string Texture => "CelestialArsenal/Content/NPCs/Solarite/AshenHound";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;
        }

        public override void SetDefaults()
        {
            NPC.width = 36;
            NPC.height = 24;
            NPC.damage = 62;
            NPC.defense = 18;
            NPC.lifeMax = 450;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 2000f;
            NPC.knockBackResist = 0.35f;
            NPC.aiStyle = NPCAIStyleID.Fighter;
            AIType = NPCID.Wolf;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!HardmodeProgression.Stage1)
                return 0f;
            return !Main.dayTime && spawnInfo.Player.ZoneOverworldHeight ? 0.14f : 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<HoundFang>(), 2, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SunGel>(), 3, 1, 2));
        }

        // Menerkam pemain yang berada dalam jarak dekat
        public override void PostAI()
        {
            NPC.localAI[0]++;
            Player t = Main.player[NPC.target];
            if (NPC.localAI[0] > 100f && NPC.velocity.Y == 0f && t.active && !t.dead
                && Math.Abs(t.Center.X - NPC.Center.X) < 230f && Math.Abs(t.Center.Y - NPC.Center.Y) < 110f)
            {
                NPC.localAI[0] = 0f;
                NPC.velocity = new Vector2(Math.Sign(t.Center.X - NPC.Center.X) * 7f, -6.5f);
                NPC.netUpdate = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.OnFire, 120);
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
                NPC.frame.Y = (int)(NPC.frameCounter / 4 % 8) * frameHeight;
            }
            else
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = 0;
            }
        }
    }
}

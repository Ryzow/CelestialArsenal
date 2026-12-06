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
    // Texture: SunflareWisp.png = strip 8 frame. Menembakkan SunflareBoltProjectile.
    public class SunflareWisp : ModNPC
    {
        public override string Texture => "CelestialArsenal/Content/NPCs/Solarite/SunflareWisp";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;
        }

        public override void SetDefaults()
        {
            NPC.width = 24;
            NPC.height = 24;
            NPC.damage = 43;
            NPC.defense = 18;
            NPC.lifeMax = 420;
            NPC.HitSound = SoundID.NPCHit3;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.value = 2400f;
            NPC.knockBackResist = 0.5f;
            NPC.noGravity = true;
            NPC.noTileCollide = false;
            NPC.aiStyle = -1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!HardmodeProgression.Stage1)
                return 0f;
            return spawnInfo.Player.ZoneRockLayerHeight ? 0.12f : 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FlareEssence>(), 2, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SunGel>(), 2, 1, 3));
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player t = Main.player[NPC.target];
            Lighting.AddLight(NPC.Center, 0.8f, 0.4f, 0.1f);
            if (!t.active || t.dead)
            {
                NPC.velocity.Y -= 0.1f;
                NPC.EncourageDespawn(60);
                return;
            }

            // Melayang di samping dan sedikit di atas pemain
            Vector2 dest = t.Center + new Vector2(NPC.Center.X < t.Center.X ? -240f : 240f, -110f);
            Vector2 d = dest - NPC.Center;
            float len = d.Length();
            if (len > 1f)
                d /= len;
            float speed = Math.Min(len * 0.05f, 3.2f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, d * speed, 0.06f);
            NPC.direction = t.Center.X > NPC.Center.X ? 1 : -1;
            NPC.spriteDirection = NPC.direction;

            NPC.ai[0]++;
            if (NPC.ai[0] >= 110f)
            {
                NPC.ai[0] = 0f;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    // Tembakan genap: 3 bola menyebar, tembakan ganjil: 1 bola
                    NPC.ai[1]++;
                    int count = NPC.ai[1] % 2 == 0 ? 3 : 1;
                    Vector2 v = (t.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * 7f;
                    for (int i = 0; i < count; i++)
                    {
                        float spread = count == 1 ? 0f : (i - 1) * 0.3f;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, v.RotatedBy(spread),
                            ModContent.ProjectileType<SunflareBoltProjectile>(), 52, 0f, Main.myPlayer);
                    }
                }
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            int count = NPC.life <= 0 ? 20 : 4;
            for (int i = 0; i < count; i++)
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.OrangeTorch, hit.HitDirection * 2f, -1f, 100, default, 1.2f);
                d.noGravity = true;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            NPC.frame.Y = (int)(NPC.frameCounter / 5 % 8) * frameHeight;
        }
    }
}

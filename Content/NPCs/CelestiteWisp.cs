using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Banners;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Items.Pets;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.NPCs
{
    // Roh kristal yang melayang dan menembakkan bola energi. Muncul di dekat ore Celestite.
    // Texture: CelestiteWisp.png = strip 12 frame (44x35): 0-3 diam, 4-7 melayang, 8-9 menyerang, 11 terkena hit
    public class CelestiteWisp : ModNPC
    {
        private int hitTimer;
        private int attackTimer;
        private int attackAnim;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 12;
        }

        public override void SetDefaults()
        {
            NPC.width = 30;
            NPC.height = 30;
            NPC.damage = 18;
            NPC.defense = 3;
            NPC.lifeMax = 60;
            NPC.HitSound = SoundID.NPCHit3;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.value = 250f;
            NPC.knockBackResist = 0.6f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = false;
            Banner = Type;
            BannerItem = ModContent.ItemType<CelestiteWispBanner>();
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            // Muncul dekat ore Celestite (kawah, vena dan lingkaran di langit)
            int ore = ModContent.TileType<CelestiteOreTile>();
            if (spawnInfo.SpawnTileType == ore)
                return 1.0f;
            if (Main.SceneMetrics.GetTileCount((ushort)ore) >= 25)
                return 0.5f;
            return 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<WispEssence>(), 1, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarlingOrb>(), 25));
            npcLoot.Add(ItemDropRule.Common(ItemID.FallenStar, 4));
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.1f; // melayang pergi
                NPC.EncourageDespawn(60);
                return;
            }

            Vector2 toPlayer = target.Center - NPC.Center;
            float dist = toPlayer.Length();
            Vector2 desired = Vector2.Zero;
            if (dist > 240f)
                desired = toPlayer.SafeNormalize(Vector2.Zero) * 3.2f;
            else if (dist < 150f)
                desired = -toPlayer.SafeNormalize(Vector2.Zero) * 1.8f;
            desired.Y += (float)Math.Sin(Main.GameUpdateCount * 0.05f + NPC.whoAmI) * 0.5f;
            NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.05f);
            NPC.spriteDirection = NPC.direction = toPlayer.X > 0f ? 1 : -1;

            Lighting.AddLight(NPC.Center, 0.1f, 0.5f, 0.7f);

            // Menembakkan bola energi tiap 2,5 detik
            if (attackAnim > 0)
                attackAnim--;
            if (++attackTimer >= 150 && dist < 520f && Collision.CanHitLine(NPC.position, NPC.width, NPC.height, target.position, target.width, target.height))
            {
                attackTimer = 0;
                attackAnim = 20;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Vector2 vel = toPlayer.SafeNormalize(Vector2.UnitX) * 6f;

                    // 1 dari 4 tembakan adalah bola ungu: jika kena, player berpindah ke dekat Wisp
                    // (ai[0], ai[1] = posisi Wisp, ai[2] = 1 untuk bola teleport)
                    float teleport = Main.rand.NextBool(4) ? 1f : 0f;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
                        ModContent.ProjectileType<CelestiteBoltProjectile>(), NPC.GetAttackDamage_ForProjectiles(14f, 14f), 1f,
                        Main.myPlayer, NPC.Center.X, NPC.Center.Y, teleport);
                }
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            hitTimer = 8;
            int count = NPC.life <= 0 ? 24 : 5;
            for (int i = 0; i < count; i++)
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.BlueTorch,
                    hit.HitDirection * 2f, -1f, 100, default, 1.2f);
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
            else if (attackAnim > 0)
                frame = attackAnim > 10 ? 8 : 9;
            else if (NPC.velocity.Length() > 0.6f)
                frame = 4 + (int)(NPC.frameCounter / 6 % 4);
            else
                frame = (int)(NPC.frameCounter / 10 % 4);

            NPC.frame.Y = frame * frameHeight;
        }
    }
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.Accessories;
using CelestialArsenal.Content.Items.Armor;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.NPCs.Mobs
{
    // MINI BOSS Hardmode (awal Hardmode). Texture: CometboundRavager.png (72x60 x 8 frame), ikon bar: CometboundRavager_Head_Boss.png
    // Serangan: Triple Rush, Meteor Call, Ground Pound, Boulder Barrage (lemparan batu komet berlapis), Comet Wall (gelombang letusan ke depan).
    public class CometboundRavager : MiniBossMob
    {
        protected override Locomotion Move => Locomotion.Walker;
        protected override int AttackCount => 5;
        protected override bool AnnounceSpawn => true;
        protected override int ColorIndex => 5;
        protected override float Speed => 2.4f;
        protected override int MoveTime => 75;
        protected override int Windup(int id) => id == 0 ? 22 : id == 1 ? 34 : id == 2 ? 26 : id == 3 ? 28 : 30;
        protected override int Duration(int id) => id == 0 ? 102 : id == 1 ? 70 : id == 2 ? 46 : id == 3 ? 50 : 64;

        protected override void Configure()
        {
            Stats(54, 44, 6500, 28, 72, 20000f, 0.05f);
            NPC.boss = true;
            NPC.npcSlots = 6f;
        }

        protected override void Perform(int id, int t, Player target)
        {
            switch (id)
            {
                case 0: // Triple Rush
                    {
                        int seg = t % 34;
                        if (seg == 0)
                        {
                            NPC.direction = NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
                            NPC.velocity.X = Dir * (Enraged ? 13f : 11f);
                        }
                        if (seg < 24) SetContact(1.6f);
                        NPC.velocity.X *= 0.96f;
                        break;
                    }
                case 1: // Meteor Call
                    NPC.velocity.X *= 0.9f;
                    if (t >= 10 && t <= 60 && t % 10 == 0)
                        Shoot(target.Center + new Vector2(Main.rand.NextFloat(-200f, 200f), -420f), new Vector2(0f, 7.5f), 0.9f, 1);
                    break;
                case 2: // Ground Pound
                    if (t == 0) { NPC.velocity = new Vector2(Dir * 3f, -10f); NPC.localAI[0] = 0f; }
                    if (t > 12 && Grounded && NPC.localAI[0] == 0f)
                    {
                        NPC.localAI[0] = 1f;
                        for (int side = -1; side <= 1; side += 2)
                            for (int i = 0; i < 3; i++)
                                Shoot(NPC.Bottom + new Vector2(0f, -10f), new Vector2(side * (5f + i * 1.5f), -3f - i), 0.9f, 1);
                        for (int k = 0; k < 20; k++) ColorDust(NPC.Bottom, Main.rand.NextVector2Circular(6f, 2f));
                    }
                    break;
                case 3: // Boulder Barrage
                    NPC.velocity.X *= 0.85f;
                    if (t == 0 || t == 16 || t == 32)
                        for (int k = -2; k <= 2; k++)
                            Shoot(NPC.Top, new Vector2(Dir * (5f + k * 1.6f), -9f - Math.Abs(k) * 1.5f), 0.9f, 1);
                    break;
                default: // Comet Wall
                    NPC.velocity.X *= 0.85f;
                    if (t < 40 && t % 5 == 0)
                        Shoot(NPC.Bottom + new Vector2(Dir * (70f + t * 9f), -6f), new Vector2(0f, -9f), 0.9f, 1);
                    break;
            }
        }

        public override float SpawnChance(NPCSpawnInfo s)
            => HardmodeProgression.Stage1 && !NPC.AnyNPCs(Type) && !Main.dayTime && s.Player.ZoneOverworldHeight && Safe(s) && Main.tileSolid[s.SpawnTileType] ? 0.05f : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<HuskCore>(), 1, 2, 4));
            npcLoot.Add(ItemDropRule.Common(ItemID.FallenStar, 1, 3, 6));
            npcLoot.Add(ItemDropRule.Common(ItemID.SoulofNight, 1, 2, 4));
        }
    }
}

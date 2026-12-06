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
    // Roh kecil fajar. Siang hari di permukaan. Texture: Dawnling.png (48x44 x 8 frame, gaya gelap berduri)
    // Serangan: Spark Fan (kipas percikan), Sundive (menukik). Enraged: lebih banyak percikan + cincin.
    public class Dawnling : MiniBossMob
    {
        protected override Locomotion Move => Locomotion.Flyer;
        protected override int AttackCount => 2;
        protected override int ColorIndex => 0;
        protected override float Speed => 3.2f;
        protected override int MoveTime => 80;
        protected override int Windup(int id) => id == 0 ? 22 : 28;
        protected override int Duration(int id) => id == 0 ? 20 : 34;

        protected override void Configure()
        {
            Stats(32, 30, 1100, 32, 72, 6500f, 0.3f);
        }

        protected override void Perform(int id, int t, Player target)
        {
            if (id == 0)
            {
                if (t == 0)
                    Fan(NPC.Center, To(target), Enraged ? 5 : 3, 0.28f, 7.5f, 0.8f);
            }
            else
            {
                if (t == 0) NPC.velocity = To(target) * (Enraged ? 12f : 10f);
                SetContact(1.5f);
                if (t % 3 == 0) ColorDust(NPC.Center, -NPC.velocity * 0.1f);
                if (t == 33 && Enraged) Ring(NPC.Center, 6, 5f, 0.6f);
            }
        }

        public override float SpawnChance(NPCSpawnInfo s)
            => PostGolemPreMoonLord && Main.dayTime && s.Player.ZoneOverworldHeight && Safe(s) ? 0.22f : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
npcLoot.Add(ItemDropRule.Common(ItemID.FallenStar, 6));
            npcLoot.Add(ItemDropRule.OneFromOptions(40, ModContent.ItemType<DawnstoneBlade>(), ModContent.ItemType<DawnstoneBow>()));
        }
    }
}

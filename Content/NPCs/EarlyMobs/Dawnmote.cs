using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.Accessories;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.NPCs.Mobs;

namespace CelestialArsenal.Content.NPCs.EarlyMobs
{

    // Roh fajar kecil. Siang hari di permukaan, muncul sejak awal sampai akhir game (stat naik mengikuti progres).
    // Texture: Dawnmote.png (36x33 x 8 frame). Serangan: Spark Fan (kipas percikan), Sundive (menukik).
    public class Dawnmote : MiniBossMob
    {
        protected override Locomotion Move => Locomotion.Flyer;
        protected override int AttackCount => 2;
        protected override int ColorIndex => 0;
        protected override float Speed => 2.6f;
        protected override int MoveTime => 90;
        protected override int Windup(int id) => id == 0 ? 24 : 30;
        protected override int Duration(int id) => id == 0 ? 18 : 30;

        protected override void Configure()
        {
            Stats(24, 22, 80, 4, 16, 150f, 0.5f);
            ScaleWithProgress(1000, 38, 100, 9000f);
        }

        protected override void Perform(int id, int t, Player target)
        {
            if (id == 0)
            {
                if (t == 0)
                    Fan(NPC.Center, To(target), Enraged ? 3 : 2, 0.3f, 6.2f, 0.9f);
            }
            else
            {
                if (t == 0) NPC.velocity = To(target) * (Enraged ? 9f : 7.5f);
                SetContact(1.4f);
                if (t % 3 == 0) ColorDust(NPC.Center, -NPC.velocity * 0.1f);
            }
        }

        public override float SpawnChance(NPCSpawnInfo s)
            => Main.dayTime && s.Player.ZoneOverworldHeight && Safe(s) ? 0.2f : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<DawnShard>(), 2, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ItemID.FallenStar, 10));
        }
    }
}

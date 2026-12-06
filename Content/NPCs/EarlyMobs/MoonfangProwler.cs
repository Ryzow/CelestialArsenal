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

    // Pemburu gua kecil. Di gua, muncul sejak awal sampai akhir game (stat naik mengikuti progres).
    // Texture: MoonfangProwler.png (54x33 x 8 frame). Serangan: Pounce (menerkam), Moon Howl (cincin bola mengejar).
    public class MoonfangProwler : MiniBossMob
    {
        protected override Locomotion Move => Locomotion.Walker;
        protected override int AttackCount => 2;
        protected override int ColorIndex => 1;
        protected override float Speed => 2.6f;
        protected override int MoveTime => 70;
        protected override int Windup(int id) => id == 0 ? 24 : 32;
        protected override int Duration(int id) => id == 0 ? 40 : 22;

        protected override void Configure()
        {
            Stats(40, 22, 150, 6, 24, 250f, 0.4f);
            ScaleWithProgress(1300, 42, 112, 10000f);
        }

        protected override void Perform(int id, int t, Player target)
        {
            if (id == 0)
            {
                if (t == 0) NPC.velocity = new Vector2(Dir * (Enraged ? 8.5f : 7f), -7f);
                if (t < 36) SetContact(1.5f);
            }
            else
            {
                if (t == 0) Ring(NPC.Center, Enraged ? 8 : 6, 3.4f, 0.6f, 3);
                NPC.velocity.X *= 0.9f;
            }
        }

        public override float SpawnChance(NPCSpawnInfo s)
            => Underground(s) && Safe(s) && Main.tileSolid[s.SpawnTileType] ? 0.16f : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MoonFang>(), 2, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ItemID.FallenStar, 12));
        }
    }
}

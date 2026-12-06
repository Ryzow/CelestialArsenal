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
    // Pemburu gua berbulu perak. Berjalan empat kaki. Texture: Moonstalker.png (72x44 x 8 frame, gaya gelap berduri)
    // Serangan: Pounce (lompat menerkam), Moon Howl (cincin bola mengejar), Rending Lunge (terjang cepat).
    public class Moonstalker : MiniBossMob
    {
        protected override Locomotion Move => Locomotion.Walker;
        protected override int AttackCount => 3;
        protected override int ColorIndex => 1;
        protected override float Speed => 3f;
        protected override int MoveTime => 60;
        protected override int Windup(int id) => id == 0 ? 24 : id == 1 ? 34 : 16;
        protected override int Duration(int id) => id == 0 ? 42 : id == 1 ? 24 : 26;

        protected override void Configure()
        {
            Stats(54, 30, 1450, 38, 82, 8000f, 0.2f);
        }

        protected override void Perform(int id, int t, Player target)
        {
            if (id == 0)
            {
                if (t == 0) NPC.velocity = new Vector2(Dir * (Enraged ? 10f : 8.5f), -8f);
                if (t < 38) SetContact(1.6f);
            }
            else if (id == 1)
            {
                if (t == 0) Ring(NPC.Center, 8, 3.6f, 0.6f, 3);
                if (t == 12 && Enraged) Ring(NPC.Center, 8, 3.6f, 0.6f, 3, MathHelper.Pi / 8f);
                NPC.velocity.X *= 0.9f;
            }
            else
            {
                if (t == 0) NPC.velocity.X = Dir * (Enraged ? 12f : 10f);
                if (t < 20) SetContact(1.4f);
                NPC.velocity.X *= 0.97f;
            }
        }

        public override float SpawnChance(NPCSpawnInfo s)
            => PostGolemPreMoonLord && Underground(s) && Safe(s) && Main.tileSolid[s.SpawnTileType] ? 0.14f : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MoonsilverBar>(), 12, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MoonsilverStaff>(), 40));
        }
    }
}

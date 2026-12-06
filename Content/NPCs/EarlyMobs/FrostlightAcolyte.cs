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

    // Penjaga es kecil. Gua es, setelah Eye of Cthulhu sampai akhir game (stat naik mengikuti progres).
    // Texture: FrostlightAcolyte.png (36x60 x 8 frame). Serangan: Shard Burst (kipas pecahan es), Cross Sweep (salib cahaya).
    public class FrostlightAcolyte : MiniBossMob
    {
        protected override Locomotion Move => Locomotion.Walker;
        protected override int AttackCount => 2;
        protected override int ColorIndex => 6;
        protected override float Speed => 2.2f;
        protected override int MoveTime => 80;
        protected override float PreferredRange => 260f;
        protected override int Windup(int id) => id == 0 ? 26 : 32;
        protected override int Duration(int id) => id == 0 ? 24 : 26;

        protected override void Configure()
        {
            Stats(21, 45, 1300, 26, 66, 3000f, 0.35f);
            ScaleWithProgress(1450, 44, 115, 11000f);
        }

        protected override void Perform(int id, int t, Player target)
        {
            if (id == 0)
            {
                if (t == 0) Fan(NPC.Center, To(target), Enraged ? 5 : 3, 0.2f, 6.5f, 0.85f);
            }
            else
            {
                if (t == 0) Ring(NPC.Center, Enraged ? 8 : 4, 5.5f, 0.8f, 0, MathHelper.PiOver4);
            }
        }

        public override float SpawnChance(NPCSpawnInfo s)
            => HardmodeProgression.Stage2 && s.Player.ZoneSnow && Underground(s) && Safe(s) ? 0.15f : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AuroraScale>(), 2, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ItemID.FallenStar, 10));
        }
    }
}

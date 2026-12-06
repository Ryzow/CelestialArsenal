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

    // Ubur-ubur cahaya utara kecil. Malam di permukaan, setelah Eye of Cthulhu sampai akhir game (stat naik mengikuti progres).
    // Lebih sering muncul saat Starfall Night. Texture: AuroraSprite.png (36x50 x 8 frame).
    // Serangan: Ribbon Rain (hujan pita cahaya), Aurora Blink (teleport lalu menembak).
    public class AuroraSprite : MiniBossMob
    {
        protected override Locomotion Move => Locomotion.Flyer;
        protected override int AttackCount => 2;
        protected override int ColorIndex => 2;
        protected override float Speed => 2.2f;
        protected override Vector2 HoverOffset => new Vector2(200f, -150f);
        protected override int Windup(int id) => id == 0 ? 26 : 30;
        protected override int Duration(int id) => id == 0 ? 48 : 34;

        protected override void Configure()
        {
            Stats(22, 40, 1100, 24, 62, 2500f, 0.4f);
            ScaleWithProgress(1250, 40, 105, 9500f);
        }

        protected override void Perform(int id, int t, Player target)
        {
            if (id == 0)
            {
                if (t % 8 == 0 && t >= 6)
                    Shoot(target.Center + new Vector2(Main.rand.NextFloat(-220f, 220f), -340f), new Vector2(0f, 5.5f), 0.8f, 1);
            }
            else
            {
                if (t == 0) Blink(target, new Vector2(200f, -70f));
                if (t == 12) Fan(NPC.Center, To(target), 3, 0.25f, 6.2f, 0.8f);
                if (t == 22 && Enraged) Ring(NPC.Center, 6, 4f, 0.7f);
            }
        }

        public override float SpawnChance(NPCSpawnInfo s)
            => HardmodeProgression.Stage2 && !Main.dayTime && s.Player.ZoneOverworldHeight && Safe(s)
                ? 0.16f * StarfallNightSystem.SpawnBoost : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AuroraScale>(), 2, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarboundGel>(), 3, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ItemID.FallenStar, 8));
        }
    }
}

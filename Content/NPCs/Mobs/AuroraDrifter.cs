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
    // Ubur-ubur cahaya utara, malam hari di permukaan (setelah Eye of Cthulhu). Texture: AuroraDrifter.png (52x72 x 8 frame, gaya gelap berduri)
    // Serangan: Ribbon Rain (hujan pita cahaya di atas pemain), Aurora Blink (teleport lalu menembak).
    public class AuroraDrifter : MiniBossMob
    {
        protected override Locomotion Move => Locomotion.Flyer;
        protected override int AttackCount => 2;
        protected override int ColorIndex => 2;
        protected override float Speed => 2f;
        protected override Vector2 HoverOffset => new Vector2(240f, -190f);
        protected override int Windup(int id) => id == 0 ? 26 : 30;
        protected override int Duration(int id) => id == 0 ? 54 : 34;

        protected override void Configure()
        {
            Stats(30, 54, 1250, 34, 76, 7000f, 0.25f);
        }

        protected override void Perform(int id, int t, Player target)
        {
            if (id == 0)
            {
                if (t % 6 == 0 && t >= 6)
                    Shoot(target.Center + new Vector2(Main.rand.NextFloat(-260f, 260f), -380f), new Vector2(0f, 6f), 0.8f, 1);
            }
            else
            {
                if (t == 0) Blink(target, new Vector2(220f, -80f));
                if (t == 12) Fan(NPC.Center, To(target), 5, 0.22f, 7f, 0.8f);
                if (t == 22 && Enraged) Ring(NPC.Center, 8, 4.5f, 0.7f);
            }
        }

        public override float SpawnChance(NPCSpawnInfo s)
            => PostGolemPreMoonLord && NPC.downedBoss1 && !Main.dayTime && s.Player.ZoneOverworldHeight && Safe(s) ? 0.18f : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarboundGel>(), 2, 1, 3));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AuroraciteSabre>(), 40));
        }
    }
}

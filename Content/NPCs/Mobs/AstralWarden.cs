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
    // Penjaga kristal bintang, di gua (setelah Stellar Golem). Texture: AstralWarden.png (64x84 x 8 frame, gaya gelap berduri)
    // Serangan: Orb Cage (sangkar bola), Shard Spiral (pusaran), Starfall Columns (tiga kolom bintang jatuh).
    public class AstralWarden : MiniBossMob
    {
        protected override Locomotion Move => Locomotion.Flyer;
        protected override int AttackCount => 3;
        protected override int ColorIndex => 4;
        protected override float Speed => 1.8f;
        protected override Vector2 HoverOffset => new Vector2(200f, -60f);
        protected override int Windup(int id) => id == 0 ? 34 : id == 1 ? 28 : 30;
        protected override int Duration(int id) => id == 0 ? 70 : id == 1 ? 96 : 64;

        protected override void Configure()
        {
            Stats(38, 64, 2200, 48, 105, 12000f, 0.05f);
        }

        protected override void Perform(int id, int t, Player target)
        {
            NPC.velocity *= 0.96f;
            if (id == 0)
            {
                if (t == 0)
                {
                    const int count = 14;
                    float gap = Main.rand.NextFloat(MathHelper.TwoPi);
                    for (int i = 0; i < count; i++)
                    {
                        float a = MathHelper.TwoPi * i / count;
                        if (Math.Abs(MathHelper.WrapAngle(a - gap)) < 0.45f) continue;
                        Vector2 dir = a.ToRotationVector2();
                        Shoot(target.Center + dir * 280f, -dir * 4.2f, 0.9f, 5);
                    }
                }
            }
            else if (id == 1)
            {
                if (t % 4 == 0)
                {
                    int arms = Enraged ? 4 : 3;
                    for (int k = 0; k < arms; k++)
                        Shoot(NPC.Center, (t * 0.11f + k * MathHelper.TwoPi / arms).ToRotationVector2() * 5.4f, 0.7f);
                }
            }
            else if (t % 16 == 0 && t <= 32)
            {
                for (int k = -1; k <= 1; k++)
                    Shoot(new Vector2(target.Center.X + k * 150f + Main.rand.NextFloat(-30f, 30f), target.Center.Y - 440f),
                        new Vector2(0f, 8.5f), 0.9f);
            }
        }

        public override float SpawnChance(NPCSpawnInfo s)
            => PostGolemPreMoonLord && s.Player.ZoneRockLayerHeight && Safe(s) ? 0.1f : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
npcLoot.Add(ItemDropRule.Common(ItemID.FallenStar, 1, 2, 5));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StellarCore>(), 10));
            npcLoot.Add(ItemDropRule.OneFromOptions(40, ModContent.ItemType<AstraliteGreatsword>(),
                ModContent.ItemType<AstraliteSentinelStaff>(), ModContent.ItemType<AstraliteEmblem>()));
        }
    }
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Buffs;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Dasar minion early pre-Hardmode: melayang di dekat pemilik dan menembakkan bolt ore ke musuh.
    // Pola sama dengan Astral Sentinel, tetapi lebih lemah dan dengan parameter sendiri.
    public abstract class EarlyOreMinion : ModProjectile
    {
        protected abstract int OwnerBuff { get; }
        protected abstract int ColorIdx { get; }
        protected virtual int ShotDelay => 50;
        protected virtual int Bolts => 1;
        protected virtual float BoltSpeed => 10f;
        protected virtual int BoltPierce => 1;
        protected virtual float SightRange => 640f;

        public override void SetStaticDefaults()
        {
            Main.projPet[Projectile.type] = true;
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.friendly = false;          // semua damage lewat bolt
            Projectile.minion = true;
            Projectile.minionSlots = 1f;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override bool? CanCutTiles() => false;
        public override bool MinionContactDamage() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!CheckActive(owner))
                return;

            Color c = OreBoltProjectile.Colors[ColorIdx];
            Lighting.AddLight(Projectile.Center, c.R / 255f * 0.5f, c.G / 255f * 0.5f, c.B / 255f * 0.5f);
            Projectile.rotation += 0.05f;

            // Target: prioritaskan target yang ditandai pemilik
            NPC target = null;
            NPC marked = Projectile.OwnerMinionAttackTargetNPC;
            if (marked != null && marked.CanBeChasedBy(this) && Vector2.Distance(marked.Center, owner.Center) < 1200f)
            {
                target = marked;
            }
            else
            {
                float best = SightRange;
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];
                    if (!npc.CanBeChasedBy(this))
                        continue;
                    float d = Vector2.Distance(npc.Center, Projectile.Center);
                    if (d < best && Collision.CanHitLine(Projectile.position, Projectile.width, Projectile.height, npc.position, npc.width, npc.height))
                    {
                        best = d;
                        target = npc;
                    }
                }
            }

            // Posisi melayang di atas pemilik, tiap minion berbeda sudut
            int count = Math.Max(1, owner.ownedProjectileCounts[Projectile.type]);
            float angle = Main.GameUpdateCount * 0.03f + Projectile.minionPos * MathHelper.TwoPi / count;
            Vector2 goal = owner.Center + new Vector2(0f, -64f) + new Vector2(56f, 0f).RotatedBy(angle) * new Vector2(1f, 0.45f);
            if (target != null)
                goal = target.Center + new Vector2(-owner.direction * 130f, -100f);

            Vector2 toGoal = goal - Projectile.Center;
            float dist = toGoal.Length();
            if (dist > 2000f)
            {
                Projectile.Center = owner.Center;
                Projectile.velocity = Vector2.Zero;
                Projectile.netUpdate = true;
            }
            else
            {
                float speed = MathHelper.Clamp(dist * 0.12f, 0f, target != null ? 12f : 10f);
                Vector2 desired = dist > 4f ? toGoal / dist * speed : Vector2.Zero;
                Projectile.velocity = (Projectile.velocity * 11f + desired) / 12f;
            }

            // Menembak
            if (target != null)
            {
                Projectile.localAI[0]++;
                if (Projectile.localAI[0] >= ShotDelay && Projectile.owner == Main.myPlayer)
                {
                    Projectile.localAI[0] = 0f;
                    Vector2 dir = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX);
                    for (int i = 0; i < Bolts; i++)
                    {
                        float spread = (i - (Bolts - 1) * 0.5f) * 0.18f;
                        OreBoltProjectile.Spawn(Projectile.GetSource_FromThis(), Projectile.Center, dir.RotatedBy(spread) * BoltSpeed,
                            Projectile.damage, Projectile.knockBack, Projectile.owner, ColorIdx, true, BoltPierce, DamageClass.Summon);
                    }
                    SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.5f }, Projectile.Center);
                }
            }
            else
            {
                Projectile.localAI[0] = Math.Min(Projectile.localAI[0] + 1f, ShotDelay - 10);
            }

            if (Main.rand.NextBool(6))
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f),
                    OreBoltProjectile.Dusts[ColorIdx], Vector2.Zero, 100, default, 0.9f);
                dust.noGravity = true;
            }
        }

        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(OwnerBuff);
                return false;
            }
            if (owner.HasBuff(OwnerBuff))
                Projectile.timeLeft = 2;
            return true;
        }
    }

    // Moonsilver Wisp: minion awal, satu bolt bulan tiap 50 tick. Texture: MoonsilverWispProjectile.png (24x24)
    public class MoonsilverWispProjectile : EarlyOreMinion
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/MoonsilverWispProjectile";
        protected override int OwnerBuff => ModContent.BuffType<MoonsilverWispBuff>();
        protected override int ColorIdx => 1;
        protected override int ShotDelay => 50;
    }

    // Aurora Familiar: minion setelah Guardian, dua bolt aurora tiap 42 tick. Texture: AuroraFamiliarProjectile.png (24x24)
    public class AuroraFamiliarProjectile : EarlyOreMinion
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/AuroraFamiliarProjectile";
        protected override int OwnerBuff => ModContent.BuffType<AuroraFamiliarBuff>();
        protected override int ColorIdx => 2;
        protected override int ShotDelay => 42;
        protected override int Bolts => 2;
        protected override float BoltSpeed => 10.5f;
        protected override float SightRange => 700f;
    }
}

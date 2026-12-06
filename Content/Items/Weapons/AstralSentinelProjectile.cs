using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Buffs;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Minion bintang: melayang di dekat pemilik dan menembakkan bolt Astralite ke musuh.
    // Texture: AstralSentinelProjectile.png (24x24)
    public class AstralSentinelProjectile : ModProjectile
    {
        private const int ShotDelay = 45;
        private const float SightRange = 720f;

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
            Projectile.friendly = false;          // tidak melukai saat bersentuhan; semua damage lewat bolt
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

            Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.4f);
            Projectile.rotation += 0.05f;

            // Cari target: prioritaskan target yang ditandai pemilik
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
                    float dist = Vector2.Distance(npc.Center, Projectile.Center);
                    if (dist < best && Collision.CanHitLine(Projectile.position, Projectile.width, Projectile.height, npc.position, npc.width, npc.height))
                    {
                        best = dist;
                        target = npc;
                    }
                }
            }

            // Posisi melayang: lingkaran di atas pemilik, tiap minion berbeda sudut
            int count = Math.Max(1, owner.ownedProjectileCounts[Projectile.type]);
            float angle = Main.GameUpdateCount * 0.025f + Projectile.minionPos * MathHelper.TwoPi / count;
            Vector2 idle = owner.Center + new Vector2(0f, -70f) + new Vector2(60f, 0f).RotatedBy(angle) * new Vector2(1f, 0.45f);

            Vector2 goal = idle;
            if (target != null)
            {
                // Melayang di atas-belakang target sambil menembak
                goal = target.Center + new Vector2(-owner.direction * 150f, -120f);
            }

            Vector2 toGoal = goal - Projectile.Center;
            float dist2 = toGoal.Length();
            if (dist2 > 2200f)
            {
                Projectile.Center = owner.Center;
                Projectile.velocity = Vector2.Zero;
                Projectile.netUpdate = true;
            }
            else
            {
                float speed = MathHelper.Clamp(dist2 * 0.12f, 0f, target != null ? 14f : 11f);
                Vector2 desired = dist2 > 4f ? toGoal / dist2 * speed : Vector2.Zero;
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
                    OreBoltProjectile.Spawn(Projectile.GetSource_FromThis(), Projectile.Center, dir * 11f,
                        Projectile.damage, Projectile.knockBack, Projectile.owner, 4, true, 1, DamageClass.Summon);
                    SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.6f }, Projectile.Center);
                }
            }
            else
            {
                Projectile.localAI[0] = Math.Min(Projectile.localAI[0] + 1f, ShotDelay - 10);
            }

            if (Main.rand.NextBool(6))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f),
                    DustID.PinkFairy, Vector2.Zero, 100, default, 0.9f);
                d.noGravity = true;
            }
        }

        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(ModContent.BuffType<AstralSentinelBuff>());
                return false;
            }
            if (owner.HasBuff(ModContent.BuffType<AstralSentinelBuff>()))
                Projectile.timeLeft = 2;
            return true;
        }
    }
}

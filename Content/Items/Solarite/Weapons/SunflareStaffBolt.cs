using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Bola api milik pemain. ai[0] = 1 -> mengejar musuh. ai[1] = 1 -> bola kecil (tidak pecah lagi).
    // Bola induk (Sunflare Staff) pecah menjadi 4 percikan pengejar saat mengenai sesuatu.
    public class SunflareStaffBolt : ModProjectile
    {
        public override string Texture => "CelestialArsenal/Content/NPCs/Solarite/SunflareBoltProjectile";

        private bool Child => Projectile.ai[1] == 1f;
        private bool Homing => Projectile.ai[0] == 1f;

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 140;
            Projectile.extraUpdates = 1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                if (Child)
                {
                    Projectile.scale = 0.65f;
                    Projectile.timeLeft = 90;
                }
            }

            Projectile.rotation += 0.3f;
            Lighting.AddLight(Projectile.Center, 0.7f * Projectile.scale, 0.35f * Projectile.scale, 0.08f);
            Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.OrangeTorch, Vector2.Zero, 100, default, 1.1f * Projectile.scale);
            d.noGravity = true;

            if (Homing)
            {
                NPC best = null;
                float bestDist = 380f;
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC n = Main.npc[i];
                    if (!n.CanBeChasedBy(Projectile))
                        continue;
                    float dist = Vector2.Distance(Projectile.Center, n.Center);
                    if (dist < bestDist && Collision.CanHitLine(Projectile.position, Projectile.width, Projectile.height, n.position, n.width, n.height))
                    {
                        bestDist = dist;
                        best = n;
                    }
                }
                if (best != null)
                {
                    float speed = Math.Max(Projectile.velocity.Length(), 6f);
                    Vector2 desired = (best.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * speed;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.09f);
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.OrangeTorch, 0f, 0f, 100, default, 1.2f);
                d.noGravity = true;
                d.velocity *= 1.5f;
            }

            if (!Child && !Homing && Projectile.owner == Main.myPlayer)
            {
                for (int i = 0; i < 4; i++)
                {
                    Vector2 v = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 4f + Main.rand.NextFloat(0.5f)) * 6f;
                    Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, v, Type,
                        Projectile.damage / 2, Projectile.knockBack, Projectile.owner, 1f, 1f);
                }
            }
        }
    }
}

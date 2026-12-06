using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    /// <summary>
    /// One of the six floating crystalline blades of Astral Dominion.
    /// ai[0] = boss NPC index, ai[1] = blade slot (0-5),
    /// ai[2] = mode (0 = orbiting the boss, 1 = aiming / telegraph, 2 = launched).
    /// The server spawns the blade and flips the mode (with a projectile net update);
    /// the orbit position itself is derived from the global tick so every client agrees.
    /// </summary>
    public class AscendantBladeProjectile : ModProjectile
    {
        public override string Texture => "CelestialArsenal/Content/NPCs/Bosses/StellarCoreGlow";

        public const int BladeCount = 6;
        private const float OrbitRadius = 88f;

        private int Mode => (int)Projectile.ai[2];

        public static float OrbitAngle => Main.GameUpdateCount * 0.065f;

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 900;
            Projectile.light = 0.5f;
        }

        public override bool CanHitPlayer(Player target) => Mode == 2;

        public override void AI()
        {
            if (Mode < 2)
            {
                if (!StellarGolemBase.TryGetBoss((int)Projectile.ai[0], out StellarGolemBase golem, out NPC boss) || !golem.DominionActive)
                {
                    // Boss gone, phase change, withdrawal or death: orbiting blades vanish with it.
                    Projectile.Kill();
                    return;
                }

                Projectile.localAI[0]++;
                float grow = MathHelper.Clamp(Projectile.localAI[0] / 10f, 0f, 1f);
                float a = OrbitAngle + Projectile.ai[1] * MathHelper.TwoPi / BladeCount;
                Vector2 core = StellarGolemBase.HumanoidCore(boss);
                Projectile.Center = core + new Vector2((float)Math.Cos(a) * OrbitRadius, (float)Math.Sin(a) * OrbitRadius * 0.6f - 8f) * grow;
                Projectile.velocity = Vector2.Zero;

                if (Mode == 1)
                {
                    int ti = boss.target;
                    if (ti >= 0 && ti < Main.maxPlayers && Main.player[ti].active)
                        Projectile.rotation = (Main.player[ti].Center - Projectile.Center).ToRotation();
                }
                else
                {
                    Projectile.rotation = a;
                }
                return;
            }

            // Launched.
            if (Projectile.localAI[1] == 0f)
            {
                Projectile.localAI[1] = 1f;
                Projectile.timeLeft = 110;     // timeLeft is not synced, so every machine sets it itself
                Projectile.tileCollide = true;
                SoundEngine.PlaySound(SoundID.Item9, Projectile.Center);
            }

            if (Projectile.velocity.Length() < 22f)
                Projectile.velocity *= 1.015f;
            if (Projectile.velocity != Vector2.Zero)
                Projectile.rotation = Projectile.velocity.ToRotation();

            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity * 0.5f, DustID.BlueTorch,
                    -Projectile.velocity * 0.08f, 90, default, 1.2f);
                d.noGravity = true;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 dir = Projectile.rotation.ToRotationVector2();
            float point = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
                Projectile.Center - dir * 24f, Projectile.Center + dir * 24f, 14f, ref point);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueCrystalShard,
                    Main.rand.NextVector2Circular(3.5f, 3.5f), 80, default, 1.2f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 dir = Projectile.rotation.ToRotationVector2();
            float flash = Mode == 1 ? 0.7f + 0.3f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 40f) : 1f;
            Color glow = Mode == 1 ? new Color(255, 150, 90, 0) : new Color(80, 190, 255, 0);

            if (Mode == 1)
            {
                // Telegraph: a thin line toward the player shows where this blade is about to fly.
                AscendantFx.Line(Projectile.Center, Projectile.Center + dir * 640f, 2f, new Color(255, 160, 110, 0) * 0.45f);
            }

            AscendantFx.Shard(Projectile.Center, 66f, 20f, Projectile.rotation, glow * (0.7f * flash));
            AscendantFx.Shard(Projectile.Center, 52f, 8f, Projectile.rotation, new Color(235, 250, 255, 0) * flash);
            AscendantFx.Shard(Projectile.Center + dir * 24f, 18f, 12f, Projectile.rotation, new Color(255, 255, 255, 0) * flash);
            return false;
        }
    }
}

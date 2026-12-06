using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.NPCs.Bosses;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Friendly celestial slash fired by Astral Verdict. Drawn with the shared glow texture.
    public class AstralVerdictSlashProjectile : ModProjectile
    {
        public override string Texture => "CelestialArsenal/Content/NPCs/Bosses/StellarCoreGlow";

        public override void SetDefaults()
        {
            Projectile.width = 44;
            Projectile.height = 44;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 50;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 12;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 0.9f);
            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(14f, 14f), DustID.BlueCrystalShard,
                    -Projectile.velocity * 0.1f, 90, default, 1.1f);
                d.noGravity = true;
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueCrystalShard, Main.rand.NextVector2Circular(3f, 3f), 90, default, 1.2f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = Math.Min(1f, Projectile.timeLeft / 14f);
            Vector2 fwd = Projectile.rotation.ToRotationVector2();
            for (int i = 0; i < 9; i++)
            {
                float k = i / 8f * 2f - 1f;
                float a = Projectile.rotation + k * 1.0f;
                Vector2 p = Projectile.Center - fwd * 20f + a.ToRotationVector2() * 34f;
                float taper = 1f - Math.Abs(k) * 0.6f;
                AscendantFx.Shard(p, 30f * taper + 8f, 9f * taper + 2f, a + MathHelper.PiOver2, new Color(90, 200, 255, 0) * (0.7f * fade));
                AscendantFx.Shard(p, 20f * taper + 4f, 3f * taper + 1f, a + MathHelper.PiOver2, new Color(240, 252, 255, 0) * fade);
            }
            return false;
        }
    }
}

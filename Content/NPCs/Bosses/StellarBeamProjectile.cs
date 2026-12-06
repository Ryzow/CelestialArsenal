using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    // Sinar bintang dari dada boss. Texture: StellarBeamProjectile.png (32x24, ditarik sepanjang sinar).
    // ai[0] = sudut, ai[1] = indeks NPC boss, ai[2] = putaran sudut per tick (fase 2)
    public class StellarBeamProjectile : ModProjectile
    {
        public const int ChargeTime = 50;   // garis peringatan (belum melukai)
        public const int FireTime = 45;     // sinar menyala
        private const float Length = 1100f;

        private int Time => ChargeTime + FireTime - Projectile.timeLeft;

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = ChargeTime + FireTime;
            Projectile.hide = false;
        }

        public override void AI()
        {
            int bossIndex = (int)Projectile.ai[1];
            if (bossIndex < 0 || bossIndex >= Main.maxNPCs)
            {
                Projectile.Kill();
                return;
            }

            NPC boss = Main.npc[bossIndex];
            if (!boss.active || boss.type != ModContent.NPCType<StellarGolem>() || boss.ai[0] == 7f || boss.ai[0] == 8f || (boss.ModNPC is StellarGolem g && !g.IsColossalForm))
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = StellarGolemBase.CorePosition(boss);
            Projectile.velocity = Vector2.Zero;

            if (Time > ChargeTime)
            {
                Projectile.ai[0] += Projectile.ai[2];

                // cahaya di sepanjang sinar
                Vector2 dir = Projectile.ai[0].ToRotationVector2();
                Vector2 beamEnd = Projectile.Center + dir * Length;
                for (float d = 0f; d < Length; d += 90f)
                    Lighting.AddLight(Projectile.Center + dir * d, 0.25f, 0.8f, 1f);
                Lighting.AddLight(beamEnd, 0.45f, 0.9f, 1f);

                if (Main.rand.NextBool(2))
                {
                    Dust dust = Dust.NewDustPerfect(Projectile.Center + dir * Main.rand.NextFloat(40f, Length * 0.6f),
                        DustID.BlueTorch, Main.rand.NextVector2Circular(2f, 2f), 100, default, 1.4f);
                    dust.noGravity = true;
                }
                if (Main.rand.NextBool(3))
                {
                    Dust tipSpark = Dust.NewDustPerfect(beamEnd + Main.rand.NextVector2Circular(9f, 9f),
                        DustID.BlueCrystalShard, Main.rand.NextVector2Circular(3f, 3f), 70, default, 1.25f);
                    tipSpark.noGravity = true;
                }
            }
            else
            {
                Lighting.AddLight(Projectile.Center, 0.3f, 0.7f, 1f);
            }
        }

        // Hanya melukai saat sinar sudah menyala
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Time <= ChargeTime)
                return false;

            Vector2 start = Projectile.Center;
            Vector2 end = start + Projectile.ai[0].ToRotationVector2() * Length;
            float point = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, end, 26f, ref point);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 start = Projectile.Center - Main.screenPosition;
            float rot = Projectile.ai[0];

            if (Time <= ChargeTime)
            {
                // garis peringatan tipis yang makin terang
                float a = 0.2f + 0.6f * (Time / (float)ChargeTime);
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, start, new Rectangle(0, 0, 1, 1),
                    new Color(90, 220, 255, 0) * a, rot, Vector2.Zero, new Vector2(Length, 3f), SpriteEffects.None, 0);
                return false;
            }

            Texture2D tex = TextureAssets.Projectile[Type].Value;
            int fireTime = Time - ChargeTime;
            float grow = Math.Min(1f, fireTime / 6f);
            float shrink = Math.Min(1f, (FireTime - fireTime) / 8f);
            float fade = grow * shrink;
            float scaleY = 52f * fade * (1f + 0.08f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 40f)) / tex.Height;

            Main.EntitySpriteDraw(tex, start, null, new Color(255, 255, 255, 0) * fade, rot,
                new Vector2(0f, tex.Height * 0.5f), new Vector2(Length / tex.Width, scaleY), SpriteEffects.None, 0);
            Main.EntitySpriteDraw(tex, start, null, new Color(120, 220, 255, 0) * (0.6f * fade), rot,
                new Vector2(0f, tex.Height * 0.5f), new Vector2(Length / tex.Width, scaleY * 1.5f), SpriteEffects.None, 0);

            // A dedicated star-shaped cap makes the beam endpoint visible instead of ending as a flat rectangle.
            Texture2D tip = ModContent.Request<Texture2D>("CelestialArsenal/Content/NPCs/Bosses/StellarBeamEnd").Value;
            Vector2 direction = rot.ToRotationVector2();
            Vector2 tipWorld = Projectile.Center + direction * Length;
            Vector2 tipScreen = tipWorld - Main.screenPosition;
            float pulse = 1f + 0.12f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 18f);
            Vector2 tipOrigin = tip.Size() * 0.5f;
            // The endpoint follows the exact same grow/fade envelope as the beam body.
            // This avoids a floating star remaining visible after the rectangular beam fades.
            Main.EntitySpriteDraw(tip, tipScreen, null, new Color(75, 205, 255, 0) * (0.72f * fade),
                rot, tipOrigin, 0.95f * pulse * fade, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(tip, tipScreen, null, Color.White * fade,
                rot, tipOrigin, 0.58f * pulse * fade, SpriteEffects.None, 0);
            return false;
        }
    }
}

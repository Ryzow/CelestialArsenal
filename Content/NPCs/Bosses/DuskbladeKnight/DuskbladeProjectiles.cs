using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.CameraModifiers;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    // Shadow Slash: a dark crescent that cuts straight through everything. Assets/Attacks/ShadowSlash.png (56x56),
    // trail: Assets/Effects/SlashTrail.png
    public class DuskSlashProjectile : ModProjectile
    {
        public override string Texture => DuskbladeKnight.AssetPath + "Attacks/ShadowSlash";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 80;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0.7f, 0.25f, 0.8f);
            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(16f, 16f), DustID.PurpleTorch,
                    -Projectile.velocity * 0.15f, 100, default, 1.4f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Texture2D trail = ModContent.Request<Texture2D>(DuskbladeKnight.AssetPath + "Effects/SlashTrail").Value;
            // the sprite is a "(" crescent: turn it so the rounded side leads
            float rot = Projectile.rotation + MathHelper.Pi;
            for (int i = Projectile.oldPos.Length - 1; i >= 1; i--)
            {
                if (Projectile.oldPos[i] == Vector2.Zero)
                    continue;
                float k = 1f - i / (float)Projectile.oldPos.Length;
                Vector2 pos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                Main.EntitySpriteDraw(trail, pos, null, new Color(190, 100, 255, 0) * (0.5f * k), Projectile.rotation + MathHelper.Pi,
                    new Vector2(trail.Width, trail.Height / 2f), new Vector2(1.2f, 1.8f * k + 0.4f), SpriteEffects.None, 0);
            }
            Vector2 center = Projectile.Center - Main.screenPosition;
            Vector2 origin = tex.Size() / 2f;
            Main.EntitySpriteDraw(tex, center, null, new Color(200, 90, 255, 0) * 0.55f, rot, origin, 1.25f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(tex, center, null, new Color(255, 255, 255, 0), rot, origin, 1f, SpriteEffects.None, 0);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.4f);
                d.noGravity = true;
            }
        }
    }

    // Eclipse Barrage bolt. ai[0] = 0 straight, 1 homing (phase 2). Assets/Attacks/EclipseBarrage.png (24x24)
    public class EclipseBoltProjectile : ModProjectile
    {
        public override string Texture => DuskbladeKnight.AssetPath + "Attacks/EclipseBarrage";

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            Projectile.ai[1]++;
            Projectile.rotation += 0.2f;
            Lighting.AddLight(Projectile.Center, 0.55f, 0.2f, 0.7f);

            // phase 2 bolts curve towards the nearest player for the first second, then fly straight
            if (Projectile.ai[0] == 1f && Projectile.ai[1] > 12f && Projectile.ai[1] < 70f)
            {
                int idx = Player.FindClosest(Projectile.position, Projectile.width, Projectile.height);
                Player p = Main.player[idx];
                if (p.active && !p.dead)
                {
                    float speed = Projectile.velocity.Length();
                    Vector2 want = (p.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * speed;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, want, 0.045f);
                    Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitY) * speed;
                }
            }

            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, -Projectile.velocity * 0.1f, 100, default, 1.1f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            Vector2 origin = tex.Size() / 2f;
            Main.EntitySpriteDraw(tex, pos, null, new Color(190, 90, 255, 0) * 0.6f, Projectile.rotation, origin, 1.35f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(tex, pos, null, Color.White, Projectile.rotation, origin, 1f, SpriteEffects.None, 0);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10 with { Volume = 0.5f }, Projectile.Center);
            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.3f);
                d.noGravity = true;
            }
        }
    }

    // Voidfall Strike: a marked patch of ground, then a column of void crashes down on it.
    // ai[0] = telegraph delay in ticks, ai[1] = width multiplier (0 -> 1). Assets/Attacks/VoidfallStrike.png (40x160),
    // flash: Assets/Effects/ImpactEffect.png. The projectile centre is the point on the ground.
    public class VoidfallProjectile : ModProjectile
    {
        public override string Texture => DuskbladeKnight.AssetPath + "Attacks/VoidfallStrike";

        private const int StrikeTicks = 16;
        private const float ColumnHeight = 640f;
        private const float ColumnHalfWidth = 36f;

        private float Age { get => Projectile.localAI[0]; set => Projectile.localAI[0] = value; }
        private float Delay => Projectile.ai[0] <= 0f ? 50f : Projectile.ai[0];
        private bool Striking => Age >= Delay && Age < Delay + StrikeTicks;

        public override void SetDefaults()
        {
            Projectile.width = 70;
            Projectile.height = 20;
            Projectile.hostile = false;       // only dangerous while the column is falling
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 400;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = false;
        }

        public override bool? CanCutTiles() => false;

        public override void AI()
        {
            Age++;
            Lighting.AddLight(Projectile.Center, 0.4f, 0.15f, 0.55f);

            if (Age < Delay)
            {
                // telegraph: dust pulled into the marked spot
                if (Age % 3 == 0)
                {
                    Vector2 off = new Vector2(Main.rand.NextFloat(-ColumnHalfWidth, ColumnHalfWidth), 0f);
                    Dust d = Dust.NewDustPerfect(Projectile.Center + off, DustID.PurpleTorch, new Vector2(0f, -Main.rand.NextFloat(1f, 3f)), 100, default, 1.2f);
                    d.noGravity = true;
                }
            }
            else if (Age == Delay)
            {
                Projectile.hostile = true;
                SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.7f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f }, Projectile.Center);
                if (!Main.dedServ)
                    Main.instance.CameraModifiers.Add(new PunchCameraModifier(Projectile.Center, Vector2.UnitY, 6f, 6f, 14, 1600f, "Voidfall"));
                for (int i = 0; i < 24; i++)
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center + new Vector2(Main.rand.NextFloat(-30f, 30f), 0f), DustID.PurpleTorch,
                        new Vector2(Main.rand.NextFloat(-5f, 5f), -Main.rand.NextFloat(2f, 12f)), 100, default, 1.8f);
                    d.noGravity = true;
                }
            }
            else if (Age >= Delay + StrikeTicks)
            {
                Projectile.hostile = false;
                if (Age >= Delay + StrikeTicks + 10)
                    Projectile.Kill();
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!Striking)
                return false;
            float w = ColumnHalfWidth * (Projectile.ai[1] > 0f ? Projectile.ai[1] : 1f);
            Rectangle column = new Rectangle((int)(Projectile.Center.X - w), (int)(Projectile.Center.Y - ColumnHeight), (int)(w * 2f), (int)ColumnHeight + 24);
            return column.Intersects(targetHitbox);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D col = TextureAssets.Projectile[Type].Value;
            Texture2D magic = TextureAssets.MagicPixel.Value;
            Vector2 ground = Projectile.Center - Main.screenPosition;
            float time = (float)Main.GameUpdateCount;

            if (Age < Delay)
            {
                // ground marker + faint vertical outline, brightening as the strike approaches
                float k = Age / Delay;
                float pulse = 0.5f + 0.5f * (float)Math.Sin(time * (0.2f + k * 0.4f));
                float a = (0.25f + 0.6f * k) * (0.7f + 0.3f * pulse);
                Main.EntitySpriteDraw(magic, ground, new Rectangle(0, 0, 1, 1), new Color(190, 90, 255, 0) * a, 0f,
                    new Vector2(0.5f, 0.5f), new Vector2(ColumnHalfWidth * 2.2f, 5f), SpriteEffects.None, 0);
                Main.EntitySpriteDraw(magic, ground, new Rectangle(0, 0, 1, 1), new Color(255, 190, 255, 0) * (a * 0.8f), 0f,
                    new Vector2(0.5f, 0.5f), new Vector2(ColumnHalfWidth * 2.2f * k, 3f), SpriteEffects.None, 0);
                Main.EntitySpriteDraw(magic, ground + new Vector2(-ColumnHalfWidth, 0f), new Rectangle(0, 0, 1, 1), new Color(190, 90, 255, 0) * (a * 0.35f), 0f,
                    new Vector2(0.5f, 1f), new Vector2(2f, ColumnHeight * 0.6f * k), SpriteEffects.None, 0);
                Main.EntitySpriteDraw(magic, ground + new Vector2(ColumnHalfWidth, 0f), new Rectangle(0, 0, 1, 1), new Color(190, 90, 255, 0) * (a * 0.35f), 0f,
                    new Vector2(0.5f, 1f), new Vector2(2f, ColumnHeight * 0.6f * k), SpriteEffects.None, 0);
            }
            else if (Age < Delay + StrikeTicks + 10)
            {
                float t = Age - Delay;
                float fade = t < StrikeTicks ? 1f : 1f - (t - StrikeTicks) / 10f;
                float width = (ColumnHalfWidth * 2f * (Projectile.ai[1] > 0f ? Projectile.ai[1] : 1f)) / col.Width * (1.05f + 0.1f * (float)Math.Sin(time * 0.9f));
                Vector2 origin = new Vector2(col.Width / 2f, col.Height);
                Vector2 scale = new Vector2(width, ColumnHeight / col.Height);
                Main.EntitySpriteDraw(col, ground, null, new Color(190, 90, 255, 0) * (0.6f * fade), 0f, origin, scale * new Vector2(1.5f, 1f), SpriteEffects.None, 0);
                Main.EntitySpriteDraw(col, ground, null, new Color(255, 255, 255, 0) * fade, 0f, origin, scale, SpriteEffects.None, 0);

                Texture2D impact = ModContent.Request<Texture2D>(DuskbladeKnight.AssetPath + "Effects/ImpactEffect").Value;
                Main.EntitySpriteDraw(impact, ground, null, new Color(255, 200, 255, 0) * fade, time * 0.05f, impact.Size() / 2f, 1.6f + t * 0.08f, SpriteEffects.None, 0);
            }
            return false;
        }
    }
}

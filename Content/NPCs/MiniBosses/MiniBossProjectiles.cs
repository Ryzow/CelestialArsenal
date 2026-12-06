using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.MiniBosses
{
    // Shared building blocks for the Hardmode mini-boss projectiles. Every boss has its own concrete classes
    // (own texture, colours, debuff and behaviour overrides) built on these three bases:
    //   MBBolt       - mover with several behaviours (straight, homing, lob, falling, explosive, meteor, ground crawler, charged)
    //   MBZoneBlast  - telegraphed ground mark, then an explosion (circle), an eruption (column) or an expanding void (growing circle)
    //   MBLineBeam   - telegraphed beam attached to the boss that sweeps for a while
    // Hostile projectile damage is set by the spawning boss (server only), so every attack syncs through normal projectile sync.
    public static class MB
    {
        public const string Dir = "CelestialArsenal/Content/NPCs/MiniBosses/";
        public static void Puff(Vector2 pos, Vector2 vel, Color c, float scale = 1.2f)
        {
            Dust d = Dust.NewDustPerfect(pos, DustID.RainbowMk2, vel, 0, c, scale);
            d.noGravity = true;
        }
        public static void Shake(Vector2 pos, float s, int frames)
        {
            if (!Main.dedServ)
                Main.instance.CameraModifiers.Add(new PunchCameraModifier(pos, Main.rand.NextVector2Unit(), s, 6f, frames, 1800f, "MiniBoss"));
        }
        public static void Line(SpriteBatch sb, Vector2 a, Vector2 b, Color c, float thick)
        {
            Vector2 d = b - a;
            sb.Draw(TextureAssets.MagicPixel.Value, a - Main.screenPosition, new Rectangle(0, 0, 1, 1), c, d.ToRotation(),
                new Vector2(0f, 0.5f), new Vector2(d.Length(), thick), SpriteEffects.None, 0f);
        }
        public static void Ring(SpriteBatch sb, Vector2 center, float r, Color c, float dot = 3f, int n = 28)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            for (int i = 0; i < n; i++)
            {
                Vector2 p = center + (MathHelper.TwoPi * i / n).ToRotationVector2() * r;
                sb.Draw(px, p - Main.screenPosition, new Rectangle(0, 0, 1, 1), c, 0f, new Vector2(0.5f), dot, SpriteEffects.None, 0f);
            }
        }
    }

    // ---------------------------------------------------------------- MBBolt
    // ai[0] = mode, ai[1] = age (ticks)
    //   0 straight | 1 homing (first ~70 ticks) | 2 lob (gravity) | 3 falling (accelerates downward) | 5 explosive (blast on death)
    //   6 meteor (gravity, blast when it hits something) | 7 ground crawler (hugs the ground, pierces) | 8 charged (large, pierces)
    public abstract class MBBolt : ModProjectile
    {
        protected abstract Color Tint { get; }
        protected virtual int DebuffType => 0;
        protected virtual int DebuffTime => 120;
        protected virtual bool AlignToVelocity => true;
        protected virtual int BlastType => -1;
        protected virtual float BlastRadius => 120f;
        protected virtual float Size => 1f;

        protected int Mode => (int)Projectile.ai[0];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 7;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 360;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            Projectile.ai[1]++;
            float age = Projectile.ai[1];
            switch (Mode)
            {
                case 1:
                    if (age > 8f && age < 70f)
                    {
                        Player t = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
                        if (t.active && !t.dead)
                        {
                            float sp = Projectile.velocity.Length();
                            Vector2 want = (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * sp;
                            Projectile.velocity = Vector2.Lerp(Projectile.velocity, want, 0.05f).SafeNormalize(Vector2.UnitY) * sp;
                        }
                    }
                    break;
                case 2:
                case 6:
                    Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + (Mode == 6 ? 0.22f : 0.17f), 15f);
                    break;
                case 3:
                    Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.32f, 16f);
                    break;
                case 7:
                    Projectile.penetrate = -1;
                    Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.5f, 10f);
                    break;
                case 8:
                    Projectile.penetrate = -1;
                    Projectile.tileCollide = false;
                    break;
            }

            Projectile.rotation = AlignToVelocity ? Projectile.velocity.ToRotation() : Projectile.rotation + 0.22f;
            Lighting.AddLight(Projectile.Center, Tint.ToVector3() * 0.6f);
            if (Main.rand.NextBool(3))
                MB.Puff(Projectile.Center, -Projectile.velocity * 0.08f, Tint, 1.1f * Size);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Mode == 7)
            {
                // crawler: keep sliding along the floor, die on walls
                if (Projectile.velocity.X == 0f)
                    return true;
                Projectile.velocity.Y = 0f;
                return false;
            }
            return true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (DebuffType > 0)
                target.AddBuff(DebuffType, DebuffTime);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
                MB.Puff(Projectile.Center, Main.rand.NextVector2Circular(4f, 4f), Tint, 1.3f * Size);
            if ((Mode == 5 || Mode == 6) && BlastType > 0 && Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, BlastType, Projectile.damage, 0f, Main.myPlayer, 4f, BlastRadius, 0f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 origin = tex.Size() / 2f;
            float sc = Size * (Mode == 8 ? 1.6f : 1f);
            for (int i = Projectile.oldPos.Length - 1; i >= 1; i--)
            {
                if (Projectile.oldPos[i] == Vector2.Zero) continue;
                float k = 1f - i / (float)Projectile.oldPos.Length;
                Main.EntitySpriteDraw(tex, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, null,
                    new Color(Tint.R, Tint.G, Tint.B, 0) * (0.35f * k), Projectile.rotation, origin, sc * (0.6f + 0.4f * k), SpriteEffects.None, 0);
            }
            Vector2 pos = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(tex, pos, null, new Color(Tint.R, Tint.G, Tint.B, 0) * 0.55f, Projectile.rotation, origin, sc * 1.3f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(tex, pos, null, Color.White, Projectile.rotation, origin, sc, SpriteEffects.None, 0);
            return false;
        }
    }

    // ---------------------------------------------------------------- MBZoneBlast
    // ai[0] = delay before the blast (ticks), ai[1] = radius / half width (px), ai[2] = shape: 0 circle, 1 column (erupts upward), 2 growing circle
    // The projectile centre is the point on the ground (column) or the centre of the circle.
    public abstract class MBZoneBlast : ModProjectile
    {
        protected abstract Color Core { get; }
        protected abstract Color Edge { get; }
        protected virtual int DebuffType => 0;
        protected virtual int DebuffTime => 150;
        protected virtual float ColumnHeight => 520f;
        private const int BurstTicks = 14;

        private float Age { get => Projectile.localAI[0]; set => Projectile.localAI[0] = value; }
        private float Delay => Math.Max(1f, Projectile.ai[0]);
        private float Radius => Projectile.ai[1] <= 0f ? 100f : Projectile.ai[1];
        private int Shape => (int)Projectile.ai[2];
        private bool Bursting => Age >= Delay && Age < Delay + BurstTicks;

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override bool? CanCutTiles() => false;

        public override void AI()
        {
            Age++;
            Lighting.AddLight(Projectile.Center, Core.ToVector3() * (Age >= Delay ? 1.2f : 0.3f));
            if (Age < Delay)
            {
                if (Age % 3 == 0)
                    MB.Puff(Projectile.Center + Main.rand.NextVector2Circular(Radius * 0.8f, Shape == 1 ? 6f : Radius * 0.8f), new Vector2(0f, -1.5f), Edge, 1.1f);
                return;
            }
            if (Age == Delay)
            {
                Projectile.hostile = true;
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.7f }, Projectile.Center);
                MB.Shake(Projectile.Center, 5f, 12);
                for (int i = 0; i < 26; i++)
                    MB.Puff(Projectile.Center, Main.rand.NextVector2Circular(8f, 8f) + (Shape == 1 ? new Vector2(0f, -Main.rand.NextFloat(2f, 9f)) : Vector2.Zero), Core, 1.6f);
            }
            if (Age >= Delay + BurstTicks)
            {
                Projectile.hostile = false;
                if (Age >= Delay + BurstTicks + 8)
                    Projectile.Kill();
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!Bursting)
                return false;
            if (Shape == 1)
                return new Rectangle((int)(Projectile.Center.X - Radius), (int)(Projectile.Center.Y - ColumnHeight), (int)(Radius * 2f), (int)ColumnHeight + 16).Intersects(targetHitbox);
            float r = Shape == 2 ? Radius * MathHelper.Clamp((Age - Delay) / 9f, 0.15f, 1f) : Radius;
            Vector2 c = Projectile.Center;
            Vector2 closest = Vector2.Clamp(c, targetHitbox.TopLeft(), targetHitbox.BottomRight());
            return Vector2.DistanceSquared(c, closest) < r * r;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (DebuffType > 0)
                target.AddBuff(DebuffType, DebuffTime);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            SpriteBatch sb = Main.spriteBatch;
            Texture2D px = TextureAssets.MagicPixel.Value;
            Texture2D burst = TextureAssets.Projectile[Type].Value;
            Vector2 c = Projectile.Center;
            Vector2 sc = c - Main.screenPosition;
            float time = Main.GameUpdateCount;

            if (Age < Delay)
            {
                float k = Age / Delay;
                float a = (0.3f + 0.6f * k) * (0.75f + 0.25f * (float)Math.Sin(time * (0.2f + 0.4f * k)));
                if (Shape == 1)
                {
                    sb.Draw(px, sc, new Rectangle(0, 0, 1, 1), (Edge with { A = 0 }) * a, 0f, new Vector2(0.5f), new Vector2(Radius * 2f, 5f), SpriteEffects.None, 0f);
                    sb.Draw(px, sc, new Rectangle(0, 0, 1, 1), (Core with { A = 0 }) * (a * 0.8f), 0f, new Vector2(0.5f), new Vector2(Radius * 2f * k, 3f), SpriteEffects.None, 0f);
                    for (int s = -1; s <= 1; s += 2)
                        sb.Draw(px, sc + new Vector2(s * Radius, 0f), new Rectangle(0, 0, 1, 1), (Edge with { A = 0 }) * (a * 0.35f), 0f, new Vector2(0.5f, 1f), new Vector2(2f, ColumnHeight * 0.5f * k), SpriteEffects.None, 0f);
                }
                else
                {
                    MB.Ring(sb, c, Radius, (Edge with { A = 0 }) * a, 3f, 32);
                    MB.Ring(sb, c, Radius * k, (Core with { A = 0 }) * (a * 0.9f), 2.5f, 24);
                }
            }
            else if (Age < Delay + BurstTicks + 8)
            {
                float t = Age - Delay;
                float fade = t < BurstTicks ? 1f : 1f - (t - BurstTicks) / 8f;
                if (Shape == 1)
                {
                    float w = Radius * 2f * (1f + 0.12f * (float)Math.Sin(time));
                    sb.Draw(px, sc, new Rectangle(0, 0, 1, 1), (Edge with { A = 0 }) * (0.6f * fade), 0f, new Vector2(0.5f, 1f), new Vector2(w * 1.25f, ColumnHeight), SpriteEffects.None, 0f);
                    sb.Draw(px, sc, new Rectangle(0, 0, 1, 1), (Core with { A = 0 }) * fade, 0f, new Vector2(0.5f, 1f), new Vector2(w * 0.7f, ColumnHeight), SpriteEffects.None, 0f);
                }
                float r = Shape == 2 ? Radius * MathHelper.Clamp(t / 9f, 0.15f, 1f) : Radius;
                float s2 = r * 2f / burst.Width * 1.05f;
                Main.EntitySpriteDraw(burst, sc, null, (Edge with { A = 0 }) * (0.7f * fade), time * 0.04f, burst.Size() / 2f, s2 * 1.15f, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(burst, sc, null, new Color(255, 255, 255, 0) * fade, -time * 0.03f, burst.Size() / 2f, s2 * 0.8f, SpriteEffects.None, 0);
            }
            return false;
        }
    }

    // ---------------------------------------------------------------- MBLineBeam
    // ai[0] = start angle, ai[1] = angular speed per tick while firing, ai[2] = index of the boss it is attached to
    // The beam is a thin telegraph line first (not dangerous), then a thick beam that sweeps.
    public abstract class MBLineBeam : ModProjectile
    {
        protected abstract Color Core { get; }
        protected abstract Color Edge { get; }
        protected virtual int DebuffType => 0;
        protected virtual float Length => 1000f;
        protected virtual int TeleTicks => 34;
        protected virtual int FireTicks => 46;

        private float Age { get => Projectile.localAI[0]; set => Projectile.localAI[0] = value; }
        private float Angle { get => Projectile.localAI[1]; set => Projectile.localAI[1] = value; }
        private bool Firing => Age >= TeleTicks;

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 200;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = false;
        }

        public override bool? CanCutTiles() => false;

        private Vector2 Origin()
        {
            int i = (int)Projectile.ai[2];
            if (i >= 0 && i < Main.maxNPCs && Main.npc[i].active)
                return Main.npc[i].Center;
            return Projectile.Center;
        }

        public override void AI()
        {
            if (Age == 0f)
                Angle = Projectile.ai[0];
            Age++;
            Projectile.Center = Origin();
            if (!(Projectile.ai[2] >= 0f && Projectile.ai[2] < Main.maxNPCs && Main.npc[(int)Projectile.ai[2]].active))
            {
                Projectile.Kill();
                return;
            }
            if (Firing)
            {
                Angle += Projectile.ai[1];
                Projectile.hostile = true;
                if (Age == TeleTicks)
                    SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.8f }, Projectile.Center);
                if (Age % 3 == 0)
                    MB.Puff(Projectile.Center + Angle.ToRotationVector2() * Main.rand.NextFloat(60f, Length), Main.rand.NextVector2Circular(2f, 2f), Core, 1.3f);
                if (Age >= TeleTicks + FireTicks)
                    Projectile.Kill();
            }
            Lighting.AddLight(Projectile.Center + Angle.ToRotationVector2() * 120f, Core.ToVector3() * (Firing ? 1f : 0.2f));
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!Firing)
                return false;
            float pt = 0f;
            Vector2 a = Projectile.Center, b = a + Angle.ToRotationVector2() * Length;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), a, b, 34f, ref pt);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (DebuffType > 0)
                target.AddBuff(DebuffType, 150);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            SpriteBatch sb = Main.spriteBatch;
            Vector2 a = Projectile.Center;
            Vector2 b = a + Angle.ToRotationVector2() * Length;
            if (!Firing)
            {
                float k = Age / TeleTicks;
                float blink = 0.55f + 0.45f * (float)Math.Sin(Main.GameUpdateCount * (0.3f + k * 0.5f));
                MB.Line(sb, a, b, (Edge with { A = 0 }) * (0.55f * k * blink), 2f + 3f * k);
            }
            else
            {
                float t = Age - TeleTicks;
                float fade = t < 6f ? t / 6f : t > FireTicks - 8 ? (FireTicks - t) / 8f : 1f;
                fade = MathHelper.Clamp(fade, 0f, 1f);
                float w = 36f * (1f + 0.1f * (float)Math.Sin(Main.GameUpdateCount * 0.8f));
                MB.Line(sb, a, b, (Edge with { A = 0 }) * (0.55f * fade), w * 1.5f);
                MB.Line(sb, a, b, (Core with { A = 0 }) * fade, w);
                MB.Line(sb, a, b, new Color(255, 255, 255, 0) * fade, w * 0.4f);
            }
            return false;
        }
    }
}

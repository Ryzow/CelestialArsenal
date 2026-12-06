using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Mobs
{
    // Peluru musuh serbaguna untuk 10 mob baru (0.3.5). Tekstur dipakai bersama dengan OreBoltProjectile.
    // ai[0] = indeks warna, ai[1] = mode:
    //   0 lurus | 1 jatuh melengkung (gravitasi) | 2 makin cepat | 3 mengejar pelan | 5 diam dulu 50 tick lalu meluncur
    public class MobBoltProjectile : ModProjectile
    {
        public override string Texture => "CelestialArsenal/Content/Items/Weapons/OreBoltProjectile";

        public static readonly Color[] Palette =
        {
            new Color(255, 190, 100),  // 0 Dawn
            new Color(170, 215, 255),  // 1 Moon
            new Color(90, 255, 190),   // 2 Aurora
            new Color(170, 110, 255),  // 3 Umbral
            new Color(255, 120, 200),  // 4 Astral
            new Color(120, 200, 255),  // 5 Comet
            new Color(150, 255, 255),  // 6 Ice
            new Color(255, 230, 120),  // 7 Gold
            new Color(210, 90, 200),   // 8 Dusk
            new Color(255, 205, 255),  // 9 Nova
        };

        private Color Pal => Palette[Math.Clamp((int)Projectile.ai[0], 0, Palette.Length - 1)];
        private int Mode => (int)Projectile.ai[1];

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, Pal.ToVector3() * 0.5f);
            Projectile.rotation += 0.2f;
            float tick = Projectile.localAI[2]++;

            switch (Mode)
            {
                case 1:
                    Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.16f, 11f);
                    break;
                case 2:
                    if (Projectile.velocity.Length() < 15f)
                        Projectile.velocity *= 1.028f;
                    break;
                case 3:
                    if (tick < 150f)
                    {
                        Player best = null;
                        float bd = 700f;
                        for (int i = 0; i < Main.maxPlayers; i++)
                        {
                            Player p = Main.player[i];
                            if (!p.active || p.dead) continue;
                            float d = Vector2.Distance(p.Center, Projectile.Center);
                            if (d < bd) { bd = d; best = p; }
                        }
                        if (best != null)
                        {
                            float speed = Math.Max(Projectile.velocity.Length(), 4.5f);
                            Vector2 want = (best.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * speed;
                            Projectile.velocity = Vector2.Lerp(Projectile.velocity, want, 0.03f);
                        }
                    }
                    break;
                case 5:
                    if (tick == 0f)
                    {
                        Projectile.localAI[0] = Projectile.velocity.X;
                        Projectile.localAI[1] = Projectile.velocity.Y;
                        Projectile.velocity = Vector2.Zero;
                    }
                    else if (tick == 50f)
                    {
                        Projectile.velocity = new Vector2(Projectile.localAI[0], Projectile.localAI[1]);
                    }
                    break;
            }

            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, -Projectile.velocity * 0.1f, 0, Pal, 1f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            Vector2 origin = tex.Size() / 2f;
            Color outer = Pal * 0.55f; outer.A = 0;
            Color inner = Color.Lerp(Pal, Color.White, 0.6f) * 0.95f; inner.A = 0;
            float pulse = Mode == 5 && Projectile.localAI[2] < 50f ? 1.1f + 0.3f * (float)Math.Sin(Projectile.localAI[2] * 0.4f) : 1f;
            Main.EntitySpriteDraw(tex, pos, null, outer, Projectile.rotation, origin, 1.7f * pulse, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(tex, pos, null, inner, Projectile.rotation, origin, 0.85f, SpriteEffects.None, 0);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.Center);
            for (int i = 0; i < 8; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2,
                    Main.rand.NextVector2Circular(3f, 3f), 0, Pal, 1.2f);
                d.noGravity = true;
            }
        }
    }
}

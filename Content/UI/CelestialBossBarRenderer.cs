using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.UI
{
    // Menggambar boss bar Celestial. Textur dipisah (frame / back / fill / glow); fill digambar lewat kode.
    // Seluruh data HP, shield, ikon dan boss yang dilacak berasal dari sistem boss bar vanilla/tML,
    // jadi logika HP boss tidak diubah sama sekali.
    public static class CelestialBossBarRenderer
    {
        public const int FrameW = 512, FrameH = 64;
        public const int ChannelX = 56, ChannelY = 22, ChannelW = 400, ChannelH = 20;
        public const int IconX = 30, IconY = 32, IconBox = 26;
        private const string TexPath = "CelestialArsenal/Content/UI/BossBar/CelestialBossBar";

        private static Asset<Texture2D> frame, glow, back, fill;

        // ---- status penelusuran satu bar yang sedang aktif ----
        private static int trackedNpc = -1;
        private static float shown, trail, lastLife;
        private static int trailDelay;
        private static float fade;
        private static uint lastDrawTick;
        private static bool hasLast;

        // ---- bayangan untuk fade-out saat boss mati / menghilang ----
        private static BossBarDrawParams lastParams;
        private static string lastName;
        private static CelestialBossBarTheme lastTheme;
        private static bool ghostStarted;
        private static float ghostAlpha;

        public static bool Enabled
        {
            get
            {
                var cfg = ModContent.GetInstance<CelestialArsenalClientConfig>();
                return cfg == null || cfg.UseCelestialBossBar;
            }
        }

        private static bool ShowName
        {
            get
            {
                var cfg = ModContent.GetInstance<CelestialArsenalClientConfig>();
                return cfg == null || cfg.ShowBossBarName;
            }
        }

        private static bool EnsureLoaded()
        {
            if (Main.dedServ)
                return false;
            frame ??= ModContent.Request<Texture2D>(TexPath + "Frame", AssetRequestMode.ImmediateLoad);
            glow ??= ModContent.Request<Texture2D>(TexPath + "Glow", AssetRequestMode.ImmediateLoad);
            back ??= ModContent.Request<Texture2D>(TexPath + "Back", AssetRequestMode.ImmediateLoad);
            fill ??= ModContent.Request<Texture2D>(TexPath + "Fill", AssetRequestMode.ImmediateLoad);
            return true;
        }

        public static void Unload()
        {
            frame = glow = back = fill = null;
            hasLast = false;
            trackedNpc = -1;
        }

        // Dipanggil dari GlobalBossBar.PreDraw (sekali per frame untuk boss yang dilacak vanilla)
        public static void DrawTracked(SpriteBatch sb, NPC npc, BossBarDrawParams p)
        {
            if (!EnsureLoaded())
                return;

            float life = p.LifeMax > 0f ? MathHelper.Clamp(p.Life, 0f, p.LifeMax) : 0f;

            // Boss baru / bar baru muncul -> reset animasi dan fade-in
            if (trackedNpc != npc.whoAmI || Main.GameUpdateCount - lastDrawTick > 5 || !hasLast)
            {
                trackedNpc = npc.whoAmI;
                shown = trail = lastLife = life;
                trailDelay = 0;
                fade = 0f;
            }

            // Transisi halus: fill mengejar HP, jejak pucat menyusul setelah jeda singkat
            if (life < lastLife)
                trailDelay = 24;
            lastLife = life;
            shown += (life - shown) * 0.2f;
            if (Math.Abs(life - shown) < 0.5f)
                shown = life;
            if (trail < shown)
                trail = shown;
            else if (trailDelay > 0)
                trailDelay--;
            else
                trail = Math.Max(shown, trail - p.LifeMax * 0.006f);
            fade = Math.Min(1f, fade + 1f / 20f);

            CelestialBossBarTheme theme = CelestialBossBarTheme.For(npc);
            string name = npc.GivenOrTypeName;

            p.Life = shown;
            Draw(sb, p, name, theme, trail, fade, true);

            lastParams = p;
            lastName = name;
            lastTheme = theme;
            lastDrawTick = Main.GameUpdateCount;
            hasLast = true;
            ghostStarted = false;
        }

        // Fade-out ketika bar vanilla berhenti digambar (boss mati / pergi)
        public static void DrawGhost(SpriteBatch sb)
        {
            if (!hasLast || Main.hideUI || Main.gameMenu || !EnsureLoaded())
                return;
            if (Main.GameUpdateCount - lastDrawTick <= 2)
                return;
            if (!ghostStarted)
            {
                ghostStarted = true;
                ghostAlpha = fade;
            }
            ghostAlpha -= 1f / 36f;
            if (ghostAlpha <= 0f)
            {
                hasLast = false;
                return;
            }
            Draw(sb, lastParams, lastName, lastTheme, lastParams.Life, ghostAlpha, false);
        }

        private static float FitScale()
        {
            float avail = Main.screenWidth / Math.Max(0.5f, Main.UIScale) - 24f;
            if (avail >= FrameW)
                return 1f;
            return MathHelper.Clamp((float)Math.Floor(avail / FrameW * 4f) / 4f, 0.5f, 1f);
        }

        private static void Draw(SpriteBatch sb, BossBarDrawParams p, string name, CelestialBossBarTheme theme,
            float trailLife, float alpha, bool interactive)
        {
            float scale = FitScale();
            Vector2 topLeft = p.BarCenter - new Vector2(FrameW, FrameH) * 0.5f * scale;
            topLeft = new Vector2((float)Math.Round(topLeft.X), (float)Math.Round(topLeft.Y));
            Vector2 ch = topLeft + new Vector2(ChannelX, ChannelY) * scale;
            ch = new Vector2((float)Math.Round(ch.X), (float)Math.Round(ch.Y));

            float frac = p.LifeMax > 0f ? MathHelper.Clamp(p.Life / p.LifeMax, 0f, 1f) : 0f;
            Texture2D px = TextureAssets.MagicPixel.Value;

            // 1) latar channel
            sb.Draw(back.Value, ch, null, Color.White * alpha, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

            // 2) jejak damage (pucat), digambar di belakang fill
            int w = FillWidth(frac);
            int tw = FillWidth(p.LifeMax > 0f ? MathHelper.Clamp(trailLife / p.LifeMax, 0f, 1f) : 0f);
            if (tw > w)
            {
                Rectangle src = new Rectangle(w, 0, tw - w, ChannelH);
                sb.Draw(fill.Value, ch + new Vector2(w * scale, 0f), src, new Color(235, 242, 255) * (0.5f * alpha),
                    0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            }

            // 3) fill (tekstur netral, diwarnai menurut HP)
            Color tint = theme.HealthTint(frac);
            if (w > 0)
            {
                Rectangle src = new Rectangle(0, 0, w, ChannelH);
                sb.Draw(fill.Value, ch, src, tint * alpha, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

                // denyut merah saat HP rendah (tidak menutupi jumlah HP)
                if (frac < 0.25f)
                {
                    float pulse = 0.5f + 0.5f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 8f);
                    Color o = new Color(255, 60, 60, 0) * (0.35f * pulse * alpha);
                    sb.Draw(fill.Value, ch, src, o, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
                }

                // ujung fill yang bersinar
                if (w >= 4)
                {
                    Color tip = new Color(255, 255, 255, 0) * (0.75f * alpha);
                    sb.Draw(px, new Rectangle((int)(ch.X + (w - 2) * scale), (int)ch.Y, Math.Max(1, (int)Math.Ceiling(2 * scale)), (int)(ChannelH * scale)), tip);
                }
            }

            // 4) shield (pilar Lunar dsb.): garis perak tipis di tepi atas channel
            if (p.ShieldMax > 0f && p.Shield > 0f)
            {
                int sw = FillWidth(MathHelper.Clamp(p.Shield / p.ShieldMax, 0f, 1f));
                sb.Draw(px, new Rectangle((int)ch.X, (int)(ch.Y + scale), (int)(sw * scale), Math.Max(1, (int)(4 * scale))),
                    new Color(215, 230, 255) * (0.9f * alpha));
            }

            // 5) frame + glow aksen (bertindak sebagai varian per boss)
            sb.Draw(frame.Value, topLeft, null, Color.White * alpha, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            float glowPulse = 0.8f + 0.2f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.2f);
            Color g = new Color(theme.Accent.R, theme.Accent.G, theme.Accent.B, 0) * (glowPulse * alpha);
            sb.Draw(glow.Value, topLeft, null, g, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

            // 6) ikon boss di soket kiri
            if (p.IconTexture != null)
            {
                Rectangle iconFrame = p.IconFrame.Width > 0 ? p.IconFrame : p.IconTexture.Bounds;
                float fit = Math.Min(1f, (float)IconBox / Math.Max(iconFrame.Width, iconFrame.Height));
                Vector2 iconPos = topLeft + new Vector2(IconX, IconY) * scale;
                sb.Draw(p.IconTexture, iconPos, iconFrame, p.IconColor * alpha, 0f, iconFrame.Size() / 2f,
                    fit * scale * Math.Max(0.01f, p.IconScale), SpriteEffects.None, 0f);
            }

            // 7) nama boss di atas bar
            if (ShowName && !string.IsNullOrEmpty(name))
            {
                float titleY = Math.Max(26f, topLeft.Y + 1f);
                Utils.DrawBorderString(sb, name, new Vector2(topLeft.X + FrameW * 0.5f * scale, titleY), theme.Title * alpha,
                    Math.Max(0.8f, scale), 0.5f, 1f);
            }

            // 8) angka HP saat kursor berada di channel (seperti bar vanilla)
            if (interactive && p.ShowText)
            {
                Rectangle rect = new Rectangle((int)ch.X, (int)ch.Y, (int)(ChannelW * scale), (int)(ChannelH * scale));
                if (rect.Contains(Main.MouseScreen.ToPoint()))
                {
                    float cur = p.ShieldMax > 0f && p.Shield > 0f ? p.Shield : p.Life;
                    float max = p.ShieldMax > 0f && p.Shield > 0f ? p.ShieldMax : p.LifeMax;
                    Utils.DrawBorderString(sb, (int)cur + " / " + (int)max, rect.Center.ToVector2(), Color.White * alpha,
                        0.9f * Math.Max(0.8f, scale), 0.5f, 0.5f);
                }
            }
        }

        // lebar fill dalam piksel tekstur: genap, tidak pernah melebihi channel
        private static int FillWidth(float fraction)
        {
            int w = (int)(ChannelW * MathHelper.Clamp(fraction, 0f, 1f));
            w -= w % 2;
            if (fraction > 0f && w < 2)
                w = 2;
            return Math.Min(w, ChannelW);
        }
    }
}

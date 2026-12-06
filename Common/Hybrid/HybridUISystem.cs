using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace CelestialArsenal.Common.Hybrid
{
    // Bar Celestial Energy di atas kepala pemain lokal.
    // Textur (Common/Hybrid/Assets/UI): Frame 80x20, Surge frame 80x20, Fill 60x8 (netral, di-tint kode), Crystal 12x36 (3 keadaan).
    // Semua state animasi disimpan di field statis, tidak ada alokasi per frame.
    public class HybridUISystem : ModSystem
    {
        private const string Path = "CelestialArsenal/Common/Hybrid/Assets/UI/CelestialEnergy";
        private const string SurgePath = "CelestialArsenal/Common/Hybrid/Assets/UI/CelestialSurgeFrame";
        private const int FrameW = 80, FrameH = 20;
        private const int ChX = 10, ChY = 6, ChW = 60, ChH = 8;
        private const int CrystalX = 34, CrystalY = -7, CrystalSize = 12;

        private static Asset<Texture2D> frame, surgeFrame, fill, crystal;

        // keyframe warna fill (0 / 25 / 50 / 75 / 100 %)
        private static readonly Color[] stageColors =
        {
            new Color(70, 110, 215),     // 0-24%: biru langit redup
            new Color(85, 165, 255),     // 25-49%: biru lebih terang
            new Color(175, 228, 255),    // 50-74%: biru-putih kristal
            new Color(150, 115, 255),    // 75-99%: ungu-biru intens
            new Color(255, 238, 255),    // 100%: radian (berdenyut)
        };
        private static readonly Color surgeLow = new Color(255, 205, 105);
        private static readonly Color surgeHigh = new Color(255, 252, 230);

        private static float shown, alpha, surgeBlend, flash;
        private static bool wasFull;

        public override void Unload()
        {
            frame = surgeFrame = fill = crystal = null;
        }

        private static bool EnsureLoaded()
        {
            if (Main.dedServ)
                return false;
            frame ??= ModContent.Request<Texture2D>(Path + "Frame", AssetRequestMode.ImmediateLoad);
            surgeFrame ??= ModContent.Request<Texture2D>(SurgePath, AssetRequestMode.ImmediateLoad);
            fill ??= ModContent.Request<Texture2D>(Path + "Fill", AssetRequestMode.ImmediateLoad);
            crystal ??= ModContent.Request<Texture2D>(Path + "Crystal", AssetRequestMode.ImmediateLoad);
            return true;
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
            if (index < 0)
                return;
            layers.Insert(index, new LegacyGameInterfaceLayer("CelestialArsenal: Celestial Energy", delegate
            {
                DrawBar(Main.spriteBatch);
                return true;
            }, InterfaceScaleType.Game));
        }

        private static Color EnergyColor(float f)
        {
            f = MathHelper.Clamp(f, 0f, 1f);
            float scaled = f * 4f;
            int i = Math.Min(3, (int)scaled);
            Color c = Color.Lerp(stageColors[i], stageColors[i + 1], scaled - i);
            if (f >= 0.995f)   // siap: denyut radian
            {
                float pulse = 0.5f + 0.5f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 7f);
                c = Color.Lerp(stageColors[4], new Color(205, 175, 255), pulse * 0.6f);
            }
            return c;
        }

        private static void DrawBar(SpriteBatch sb)
        {
            Player p = Main.LocalPlayer;
            if (p == null || !p.active || p.dead || Main.hideUI)
            {
                alpha = 0f;
                return;
            }
            HybridPlayer hp = p.GetModPlayer<HybridPlayer>();
            alpha = MathHelper.Clamp(alpha + (hp.ShowBar ? 0.12f : -0.12f), 0f, 1f);
            if (alpha <= 0.01f || !EnsureLoaded())
                return;

            bool surge = hp.InSurge;
            surgeBlend = MathHelper.Clamp(surgeBlend + (surge ? 0.1f : -0.1f), 0f, 1f);
            float target = surge ? hp.SurgeLeft01 : hp.Energy01;
            shown += (target - shown) * 0.2f;
            if (Math.Abs(target - shown) < 0.004f)
                shown = target;

            // efek saat energi mencapai 100%
            bool full = !surge && hp.Energy >= HybridPlayer.MaxEnergy - 0.01f;
            if (full && !wasFull)
                flash = 1f;
            wasFull = full;
            flash = Math.Max(0f, flash - 0.05f);

            Vector2 top = p.Top - Main.screenPosition;
            Vector2 origin = new Vector2((float)Math.Round(top.X - FrameW * 0.5f), (float)Math.Round(top.Y - 40f));
            Vector2 channel = origin + new Vector2(ChX, ChY);
            Texture2D px = TextureAssets.MagicPixel.Value;

            // 1) latar channel kosong
            sb.Draw(px, new Rectangle((int)channel.X, (int)channel.Y, ChW, ChH), new Color(6, 10, 24) * (0.92f * alpha));

            // 2) fill (tekstur netral diwarnai menurut tahap energi / Surge)
            Color tint = EnergyColor(shown);
            if (surgeBlend > 0f)
            {
                float pulse = 0.5f + 0.5f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 10f);
                tint = Color.Lerp(tint, Color.Lerp(surgeLow, surgeHigh, pulse), surgeBlend);
            }
            int w = (int)(ChW * shown);
            if (shown > 0f && w < 2)
                w = 2;
            w = Math.Min(w, ChW);
            if (w > 0)
            {
                sb.Draw(fill.Value, channel, new Rectangle(0, 0, w, ChH), tint * alpha);

                // 75-99%: pita cahaya bergerak di atas fill
                if (!surge && shown >= 0.75f && w > 8)
                {
                    int sx = (int)((Main.GlobalTimeWrappedHourly * 36f) % w);
                    int sw = Math.Min(3, w - sx);
                    sb.Draw(px, new Rectangle((int)channel.X + sx, (int)channel.Y, sw, ChH), new Color(255, 255, 255, 0) * (0.45f * alpha));
                }
                // ujung fill yang bersinar
                if (w >= 3)
                    sb.Draw(px, new Rectangle((int)channel.X + w - 1, (int)channel.Y, 1, ChH), new Color(255, 255, 255, 0) * (0.7f * alpha));
                // kilatan saat penuh
                if (flash > 0f)
                    sb.Draw(px, new Rectangle((int)channel.X, (int)channel.Y, w, ChH), new Color(255, 255, 255, 0) * (flash * 0.8f * alpha));
            }

            // 3) frame; frame Surge keemasan digambar di atasnya dengan alpha transisi (tidak tembus pandang)
            sb.Draw(frame.Value, origin, Color.White * alpha);
            if (surgeBlend > 0f)
                sb.Draw(surgeFrame.Value, origin, Color.White * (alpha * surgeBlend));

            // 4) kristal tengah: redup (<50%), terang (50-99%), radian (penuh / Surge)
            int state = surge || full ? 2 : (shown >= 0.5f ? 1 : 0);
            Vector2 cPos = origin + new Vector2(CrystalX, CrystalY);
            Rectangle src = new Rectangle(0, state * CrystalSize, CrystalSize, CrystalSize);
            sb.Draw(crystal.Value, cPos, src, Color.White * alpha);
            if (state == 2)
            {
                float pulse = 0.5f + 0.5f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 6f);
                Color glow = surge ? new Color(255, 215, 120, 0) : new Color(255, 150, 240, 0);
                sb.Draw(crystal.Value, cPos, src, glow * (0.5f * pulse * alpha));
            }

            // 5) percikan saat energi baru mencapai 100%
            if (flash > 0f)
            {
                Vector2 c = cPos + new Vector2(CrystalSize * 0.5f);
                float d = (1f - flash) * 26f;
                Color sp = new Color(255, 240, 255, 0) * (flash * alpha);
                sb.Draw(px, new Rectangle((int)(c.X + d), (int)c.Y, 2, 2), sp);
                sb.Draw(px, new Rectangle((int)(c.X - d), (int)c.Y, 2, 2), sp);
                sb.Draw(px, new Rectangle((int)c.X, (int)(c.Y - d), 2, 2), sp);
                sb.Draw(px, new Rectangle((int)(c.X + d * 0.7f), (int)(c.Y - d * 0.7f), 2, 2), sp);
                sb.Draw(px, new Rectangle((int)(c.X - d * 0.7f), (int)(c.Y - d * 0.7f), 2, 2), sp);
            }
        }
    }
}

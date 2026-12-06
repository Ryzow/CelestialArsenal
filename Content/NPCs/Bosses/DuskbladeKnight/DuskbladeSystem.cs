using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    // Atmosphere + on-screen title for the Duskblade Knight.
    //  * the sky bleeds into dusk while the boss exists (darker in phase 2, a flash at the phase burst);
    //  * the boss name is shown during the intro.
    // Everything is derived from the boss' ai[] (state / timer / phase), which every client already has.
    public class DuskbladeSystem : ModSystem
    {
        public static float Dim;
        public static float Flash;
        private static float titleAlpha;
        private static float titleScale;

        public override void PostUpdateEverything()
        {
            int type = ModContent.NPCType<DuskbladeKnight>();
            bool active = false;
            float target = 1f;
            float flash = 0f;
            float title = 0f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC n = Main.npc[i];
                if (!n.active || n.type != type)
                    continue;
                active = true;
                int state = (int)n.ai[0];
                int t = (int)n.ai[1];
                if (n.ai[2] >= 1f)
                    target = 1.4f;
                if (state == 5 && t >= 100 && t < 118)        // StTransition, burst
                    flash = 1f - (t - 100) / 18f;
                if (state == 0)                                // StIntro
                {
                    target = Math.Min(target, MathHelper.Clamp(t / 90f, 0f, 1f));
                    title = MathHelper.Clamp((t - 60) / 20f, 0f, 1f) * (1f - MathHelper.Clamp((t - 150) / 20f, 0f, 1f));
                    if (t >= 100 && t < 112)
                        flash = Math.Max(flash, 1f - (t - 100) / 12f);
                }
                break;
            }

            if (!active)
                target = 0f;
            Dim = MathHelper.Lerp(Dim, target, 0.02f);
            if (Dim < 0.005f)
                Dim = 0f;
            Flash = flash;
            titleAlpha = title;
            titleScale = 0.9f + 0.1f * title;
        }

        public override void ModifyLightingBrightness(ref float scale)
        {
            scale *= 1f - 0.3f * Math.Min(Dim, 1.4f);
            scale *= 1f + 0.5f * Flash;
        }

        public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
        {
            if (Dim <= 0f)
                return;
            tileColor = Color.Lerp(tileColor, new Color(70, 50, 110), Math.Min(1f, Dim * 0.75f));
            backgroundColor = Color.Lerp(backgroundColor, new Color(25, 15, 45), Math.Min(1f, Dim * 0.85f));
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            if (titleAlpha <= 0.01f)
                return;
            int index = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
            if (index < 0)
                return;
            layers.Insert(index, new LegacyGameInterfaceLayer("CelestialArsenal: Duskblade Title", delegate
            {
                DrawTitle(Main.spriteBatch);
                return true;
            }, InterfaceScaleType.UI));
        }

        private static void DrawTitle(SpriteBatch sb)
        {
            var font = FontAssets.DeathText.Value;
            string title = Language.GetTextValue("Mods.CelestialArsenal.Common.DuskbladeTitle");
            string sub = Language.GetTextValue("Mods.CelestialArsenal.Common.DuskbladeSubtitle");
            Vector2 size = font.MeasureString(title) * titleScale;
            Vector2 pos = new Vector2(Main.screenWidth / 2f - size.X / 2f, Main.screenHeight * 0.26f);
            ChatManager.DrawColorCodedStringWithShadow(sb, font, title, pos, new Color(215, 150, 255) * titleAlpha, 0f, Vector2.Zero, new Vector2(titleScale));

            var small = FontAssets.MouseText.Value;
            Vector2 subSize = small.MeasureString(sub) * 1.2f;
            Vector2 subPos = new Vector2(Main.screenWidth / 2f - subSize.X / 2f, pos.Y + size.Y + 6f);
            ChatManager.DrawColorCodedStringWithShadow(sb, small, sub, subPos, new Color(190, 160, 230) * (titleAlpha * 0.9f), 0f, Vector2.Zero, new Vector2(1.2f));
        }
    }

    // Boss bar uses the knight's own head icon (Assets/Icons/DuskbladeKnight_Head.png)
    public class DuskbladeBossBar : ModBossBar
    {
        public override Asset<Texture2D> GetIconTexture(ref Rectangle? iconFrame)
        {
            iconFrame = null;
            return ModContent.Request<Texture2D>(DuskbladeKnight.AssetPath + "Icons/DuskbladeKnight_Head");
        }
    }
}

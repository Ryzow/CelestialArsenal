using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    /// <summary>
    /// Client-side presentation for the Ascendant: the big title banner and the arena warning tint
    /// used by "End of Eternity". Purely visual; nothing here affects gameplay or networking.
    /// </summary>
    public class AscendantPresentation : ModSystem
    {
        public const int TitleDuration = 270;

        public static int TitleTimer;
        public static string TitleKey = "";
        public static float WarningIntensity;

        public static void ShowTitle(string localizationKey)
        {
            if (Main.dedServ)
                return;
            TitleKey = localizationKey;
            TitleTimer = TitleDuration;
        }

        /// <summary>Called every tick by the boss while a warning is active. Value is 0..1.</summary>
        public static void SetWarning(float intensity)
        {
            if (Main.dedServ)
                return;
            WarningIntensity = Math.Max(WarningIntensity, MathHelper.Clamp(intensity, 0f, 1f));
        }

        public override void PostUpdateEverything()
        {
            if (TitleTimer > 0)
                TitleTimer--;
            WarningIntensity = Math.Max(0f, WarningIntensity - 0.06f);
        }

        public override void OnWorldUnload()
        {
            TitleTimer = 0;
            WarningIntensity = 0f;
        }

        public override void Unload() => AscendantFx.Unload();

        public override void PostDrawInterface(SpriteBatch spriteBatch)
        {
            if (WarningIntensity > 0.01f)
            {
                // Soft orange-red tint with a gentle pulse. Capped low so the arena stays readable.
                float pulse = 0.75f + 0.25f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 14f);
                float a = WarningIntensity * 0.16f * pulse;
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                    new Color(255, 70, 30) * a);
            }

            if (TitleTimer > 0 && !string.IsNullOrEmpty(TitleKey))
            {
                float age = TitleDuration - TitleTimer;
                float fadeIn = MathHelper.Clamp(age / 24f, 0f, 1f);
                float fadeOut = MathHelper.Clamp(TitleTimer / 60f, 0f, 1f);
                float alpha = Math.Min(fadeIn, fadeOut);
                float scale = 1.05f + 0.1f * (1f - fadeIn);
                string text = Language.GetTextValue(TitleKey);
                Vector2 pos = new Vector2(Main.screenWidth * 0.5f, Main.screenHeight * 0.26f);
                Color color = Color.Lerp(new Color(170, 225, 255), Color.White, 0.5f) * alpha;
                Utils.DrawBorderStringBig(spriteBatch, text, pos, color, scale, 0.5f, 0.5f);
            }
        }
    }
}

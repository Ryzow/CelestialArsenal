using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace CelestialArsenal.Content.UI
{
    public class CelestialBossBarSystem : ModSystem
    {
        public override void Unload()
        {
            CelestialBossBarRenderer.Unload();
        }

        // Fade-out bar setelah boss mati atau menghilang
        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
            if (index < 0)
                return;
            layers.Insert(index, new LegacyGameInterfaceLayer("CelestialArsenal: Boss Bar Fade", delegate
            {
                if (CelestialBossBarRenderer.Enabled)
                    CelestialBossBarRenderer.DrawGhost(Main.spriteBatch);
                return true;
            }, InterfaceScaleType.UI));
        }
    }
}

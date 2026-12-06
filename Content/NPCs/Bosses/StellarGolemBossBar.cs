using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    /// <summary>
    /// Custom Stellar Golem boss bar using the supplied 516x348 Terraria boss-bar atlas.
    /// The standard tModLoader renderer handles the bar fill and text.
    /// </summary>
    public class StellarGolemBossBar : ModBossBar
    {
        public override Asset<Texture2D> GetIconTexture(ref Rectangle? iconFrame)
        {
            iconFrame = null;
            return ModContent.Request<Texture2D>(
                "CelestialArsenal/Content/NPCs/Bosses/StellarGolem_BossHead");
        }
    }
}

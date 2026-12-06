using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    // The two bosses share ALL of their body, animation and AI code through StellarGolemBase
    // (StellarGolem.cs, StellarGolem.Ascendant*.cs). They are separate NPC types, so Boss Checklist, the
    // bestiary, the boss bar, music, drops and the "defeated" flags are completely independent.

    /// <summary>The Colossal Stellar Golem: the original night boss. It only ever uses the Colossal body.</summary>
    [AutoloadBossHead]
    public class StellarGolem : StellarGolemBase
    {
        protected override bool IsAscendantBoss => false;
    }

    /// <summary>
    /// Stellar Golem: Ascendant. A separate boss summoned with the Ascendant Sigil (which needs the Stellar Golem
    /// to have been defeated). It rises from the husk of a Colossal body, then fights as the Humanoid.
    /// It walks, and takes to the air with its crystal wings whenever its target is flying.
    /// </summary>
    [AutoloadBossHead]
    public class StellarGolemAscendant : StellarGolemBase
    {
        protected override bool IsAscendantBoss => true;
    }

    public class AscendantBossBar : ModBossBar
    {
        public override Asset<Texture2D> GetIconTexture(ref Rectangle? iconFrame)
        {
            iconFrame = null;
            return ModContent.Request<Texture2D>(
                "CelestialArsenal/Content/NPCs/Bosses/StellarGolemAscendant_BossHead");
        }
    }
}

using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    /// <summary>True only when the Stellar Golem: Ascendant dies while in its Humanoid form.
    /// A survival withdrawal deactivates the NPC without killing it, so it can never satisfy this.</summary>
    public class AscendantKillCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info) =>
            info.npc != null && info.npc.ModNPC is StellarGolemBase golem && golem.IsHumanoidForm;

        public bool CanShowItemDropInUI() => true;

        public string GetConditionDescription() =>
            Language.GetTextValue("Mods.CelestialArsenal.Conditions.AscendantKill");
    }
}

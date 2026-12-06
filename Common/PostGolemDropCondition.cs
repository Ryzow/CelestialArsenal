using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace CelestialArsenal.Common
{
    // Drop hanya jika Stellar Golem sudah dikalahkan di dunia ini (menjaga progresi item Astralite)
    public class PostGolemDropCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info) => DownedBossSystem.downedStellarGolem;
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => Language.GetTextValue("Mods.CelestialArsenal.Common.PostGolemDrop");
    }
}

using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace CelestialArsenal.Common
{
    // Drop hanya jika Eater of Worlds / Brain of Cthulhu sudah kalah (Celestite baru ada setelah itu).
    public class DownedEvilBossDropCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info) => NPC.downedBoss2;
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => Language.GetTextValue("Mods.CelestialArsenal.Common.DropAfterEvilBoss");
    }

    // Drop bonus selama event Starfall Night berlangsung.
    public class StarfallNightDropCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!StarfallNightSystem.Active || info.IsInSimulation || info.npc == null)
                return false;
            return info.npc.value > 0f && !info.npc.friendly && !info.npc.townNPC;
        }

        public bool CanShowItemDropInUI() => false;
        public string GetConditionDescription() => Language.GetTextValue("Mods.CelestialArsenal.Common.StarfallNightDrop");
    }
}

using System.Collections.Generic;
using Terraria;

namespace CelestialArsenal.Common.Hybrid
{
    // Pengali Celestial Energy per jenis senjata untuk senjata hybrid LAMA (tanpa mengedit file mereka).
    // Senjata baru memakai IHybridWeapon. Senjata berat memberi lebih banyak energi per hit, senjata yang
    // memukul terus-menerus (yoyo, chakram) lebih sedikit, dan alat tambang tidak boleh dipakai untuk farming energi.
    public static class HybridEnergyTable
    {
        private static readonly Dictionary<string, float> multipliers = new Dictionary<string, float>
        {
            { "AethelredGreatblade", 1.5f },   // greatblade berat
            { "AstraliteGreatsword", 1.4f },   // greatsword berat
            { "UmbraliteReaper", 1.2f },
            { "CometSwordPhase2", 1.1f },
            { "AuroraciteSabre", 0.85f },      // saber cepat
            { "StarfallBlade", 0.9f },
            { "CelestiteYoyo", 0.5f },         // yoyo mengenai berulang kali
            { "StellarChakram", 0.6f },        // chakram menembus dan mengenai berulang kali
        };

        public static float Get(Item item)
        {
            if (item == null || item.ModItem == null)
                return 1f;
            if (item.ModItem is IHybridWeapon weapon)
                return weapon.EnergyMultiplier;
            string name = item.ModItem.GetType().Name;
            if (name.EndsWith("Pickaxe") || name.EndsWith("Hamaxe"))
                return 0.4f;
            return multipliers.TryGetValue(name, out float value) ? value : 1f;
        }
    }
}

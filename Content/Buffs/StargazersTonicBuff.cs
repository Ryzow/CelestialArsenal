using Terraria;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;

namespace CelestialArsenal.Content.Buffs
{
    // Texture: StargazersTonicBuff.png (32x32)
    public class StargazersTonicBuff : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            HybridPlayer hp = player.GetModPlayer<HybridPlayer>();
            hp.EnergyGainBonus = System.Math.Max(hp.EnergyGainBonus, 0.3f);
            player.GetCritChance<MeleeMagicDamageClass>() += 3;
        }
    }
}

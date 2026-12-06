using Terraria;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Buffs
{
    // Texture: StarlightElixirBuff.png (32x32)
    public class StarlightElixirBuff : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage<MeleeMagicDamageClass>() += 0.10f;
            player.statDefense += 4;
            player.manaRegenBonus += 25;
        }
    }
}

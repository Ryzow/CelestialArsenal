using Terraria;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Buffs
{
    // Texture: CelestialSurgeBuff.png (32x32). Dipicu saat Celestial Energy penuh.
    public class CelestialSurgeBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage<MeleeMagicDamageClass>() += 0.12f;
            player.GetAttackSpeed<MeleeMagicDamageClass>() += 0.15f;
            player.manaCost -= 0.25f;
        }
    }
}

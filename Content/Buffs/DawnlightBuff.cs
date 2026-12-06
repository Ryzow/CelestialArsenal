using Terraria;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Buffs
{
    // Texture: DawnlightBuff.png (32x32)
    public class DawnlightBuff : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(DamageClass.Generic) += 0.05f;
            player.lifeRegen += 3;
        }
    }
}

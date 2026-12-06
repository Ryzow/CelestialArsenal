using Terraria;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Buffs
{
    // Texture: MoonFlaskBuff.png (32x32)
    public class MoonFlaskBuff : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetCritChance(DamageClass.Generic) += 8;
        }
    }
}

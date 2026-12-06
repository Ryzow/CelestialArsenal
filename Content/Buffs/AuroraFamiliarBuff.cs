using Terraria;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.Buffs
{
    // Texture: AuroraFamiliarBuff.png (32x32)
    public class AuroraFamiliarBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<AuroraFamiliarProjectile>()] > 0)
            {
                player.buffTime[buffIndex] = 18000;
            }
            else
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }
}

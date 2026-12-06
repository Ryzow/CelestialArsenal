using Terraria;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.Buffs
{
    // Texture: MoonsilverWispBuff.png (32x32)
    public class MoonsilverWispBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<MoonsilverWispProjectile>()] > 0)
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

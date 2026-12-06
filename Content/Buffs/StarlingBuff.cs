using Terraria;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Pets;

namespace CelestialArsenal.Content.Buffs
{
    // Texture: StarlingBuff.png (32x32)
    public class StarlingBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.lightPet[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.buffTime[buffIndex] = 18000;

            int type = ModContent.ProjectileType<StarlingProjectile>();
            if (player.whoAmI == Main.myPlayer && player.ownedProjectileCounts[type] <= 0)
            {
                Projectile.NewProjectile(player.GetSource_Buff(buffIndex), player.Center, Microsoft.Xna.Framework.Vector2.Zero,
                    type, 0, 0f, player.whoAmI);
            }
        }
    }
}

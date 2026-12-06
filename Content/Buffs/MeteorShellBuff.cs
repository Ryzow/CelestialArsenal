using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Buffs
{
    // Texture: MeteorShellBuff.png (32x32)
    public class MeteorShellBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.statDefense += 12;

            if (Main.rand.NextBool(6))
            {
                Dust d = Dust.NewDustDirect(player.position, player.width, player.height,
                    DustID.BlueTorch, 0f, 0f, 100, default, 1f);
                d.noGravity = true;
            }
        }
    }
}

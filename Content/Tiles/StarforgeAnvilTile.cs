using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CelestialArsenal.Content.Tiles
{
    // Starforge Anvil, 2x1, juga dihitung sebagai Anvil biasa. Texture: StarforgeAnvilTile.png (34x16)
    public class StarforgeAnvilTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x1);
            TileObjectData.newTile.CoordinateHeights = new[] { 16 };
            TileObjectData.addTile(Type);

            AdjTiles = new int[] { TileID.Anvils };

            AddMapEntry(new Color(120, 150, 220), CreateMapEntryName());

            DustType = DustID.BlueTorch;
            HitSound = SoundID.Tink;
        }

        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }
    }
}

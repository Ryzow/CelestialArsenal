using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CelestialArsenal.Content.Tiles
{
    // Celestite Bar yang bisa diletakkan. Texture: CelestiteBarTile.png (16x16)
    public class CelestiteBarTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileShine[Type] = 1100;
            Main.tileSolid[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileFrameImportant[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(90, 130, 230), CreateMapEntryName());

            DustType = DustID.BlueTorch;
            HitSound = SoundID.Tink;
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CelestialArsenal.Content.Tiles
{
    // Moonsilver Bar yang bisa diletakkan. Texture: MoonsilverBarTile.png (16x16)
    public class MoonsilverBarTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileShine[Type] = 1100;
            Main.tileSolid[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileFrameImportant[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(190, 220, 240), CreateMapEntryName());

            DustType = DustID.WhiteTorch;
            HitSound = SoundID.Tink;
        }
    }
}

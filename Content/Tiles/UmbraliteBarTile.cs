using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CelestialArsenal.Content.Tiles
{
    // Umbralite Bar yang bisa diletakkan. Texture: UmbraliteBarTile.png (16x16)
    public class UmbraliteBarTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileShine[Type] = 1100;
            Main.tileSolid[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileFrameImportant[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(176, 130, 236), CreateMapEntryName());

            DustType = DustID.PurpleTorch;
            HitSound = SoundID.Tink;
        }
    }
}

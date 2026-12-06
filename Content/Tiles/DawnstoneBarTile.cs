using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CelestialArsenal.Content.Tiles
{
    // Dawnstone Bar yang bisa diletakkan. Texture: DawnstoneBarTile.png (16x16)
    public class DawnstoneBarTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileShine[Type] = 1100;
            Main.tileSolid[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileFrameImportant[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(246, 180, 110), CreateMapEntryName());

            DustType = DustID.GoldFlame;
            HitSound = SoundID.Tink;
        }
    }
}

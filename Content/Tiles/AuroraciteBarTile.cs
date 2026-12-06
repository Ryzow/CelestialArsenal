using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CelestialArsenal.Content.Tiles
{
    // Auroracite Bar yang bisa diletakkan. Texture: AuroraciteBarTile.png (16x16)
    public class AuroraciteBarTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileShine[Type] = 1100;
            Main.tileSolid[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileFrameImportant[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(110, 235, 190), CreateMapEntryName());

            DustType = DustID.GreenTorch;
            HitSound = SoundID.Tink;
        }
    }
}

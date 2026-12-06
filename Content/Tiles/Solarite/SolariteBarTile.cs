using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CelestialArsenal.Content.Tiles
{
    // Texture: SolariteBarTile.png (16x16)
    public class SolariteBarTile : ModTile
    {
        public override string Texture => "CelestialArsenal/Content/Tiles/Solarite/SolariteBarTile";

        public override void SetStaticDefaults()
        {
            Main.tileShine[Type] = 1100;
            Main.tileSolid[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileFrameImportant[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(240, 150, 50), CreateMapEntryName());

            DustType = DustID.OrangeTorch;
            HitSound = SoundID.Tink;
        }
    }
}

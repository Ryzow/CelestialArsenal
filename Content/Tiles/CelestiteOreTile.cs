using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Tiles
{
    // Blok ore Celestite. Texture: CelestiteOreTile.png (sheet 288x270, dibuat dari template ExampleOre)
    public class CelestiteOreTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;          // terlihat oleh Spelunker / Metal Detector
            Main.tileOreFinderPriority[Type] = 410;
            Main.tileShine2[Type] = true;             // berkilau seperti ore
            Main.tileShine[Type] = 975;
            Main.tileMergeDirt[Type] = true;          // menyatu dengan tanah
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;            // memancarkan cahaya (lihat ModifyLight)

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(70, 110, 220), name);

            DustType = DustID.BlueTorch;
            HitSound = SoundID.Tink;
            MineResist = 3f;
            MinPick = 55;                              // sama seperti Demonite / Crimtane
        }

        // Cahaya biru kosmik
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.10f;
            g = 0.28f;
            b = 0.55f;
        }
    }
}

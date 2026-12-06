using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Tiles
{
    // Blok ore Umbralite. Texture: UmbraliteOreTile.png (sheet 288x270, template ExampleOre)
    public class UmbraliteOreTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;          // terlihat oleh Spelunker / Metal Detector
            Main.tileOreFinderPriority[Type] = 440;
            Main.tileShine2[Type] = true;             // berkilau seperti ore
            Main.tileShine[Type] = 800;
            Main.tileMergeDirt[Type] = true;          // menyatu dengan tanah
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;            // memancarkan cahaya (lihat ModifyLight)

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(140, 90, 210), name);

            DustType = DustID.PurpleTorch;
            HitSound = SoundID.Tink;
            MineResist = 3.5f;
            MinPick = 150;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.28f;
            g = 0.1f;
            b = 0.42f;
        }
    }
}

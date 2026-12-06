using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Tiles
{
    // Blok ore Moonsilver. Texture: MoonsilverOreTile.png (sheet 288x270, template ExampleOre)
    public class MoonsilverOreTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;          // terlihat oleh Spelunker / Metal Detector
            Main.tileOreFinderPriority[Type] = 390;
            Main.tileShine2[Type] = true;             // berkilau seperti ore
            Main.tileShine[Type] = 900;
            Main.tileMergeDirt[Type] = true;          // menyatu dengan tanah
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;            // memancarkan cahaya (lihat ModifyLight)

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(150, 190, 220), name);

            DustType = DustID.WhiteTorch;
            HitSound = SoundID.Tink;
            MineResist = 2.0f;
            MinPick = 45;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.18f;
            g = 0.28f;
            b = 0.36f;
        }
    }
}

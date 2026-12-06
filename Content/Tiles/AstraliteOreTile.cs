using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Tiles
{
    // Blok ore Astralite. Texture: AstraliteOreTile.png (sheet 288x270, template ExampleOre)
    public class AstraliteOreTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;          // terlihat oleh Spelunker / Metal Detector
            Main.tileOreFinderPriority[Type] = 460;
            Main.tileShine2[Type] = true;             // berkilau seperti ore
            Main.tileShine[Type] = 700;
            Main.tileMergeDirt[Type] = true;          // menyatu dengan tanah
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;            // memancarkan cahaya (lihat ModifyLight)

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(235, 100, 180), name);

            DustType = DustID.PinkFairy;
            HitSound = SoundID.Tink;
            MineResist = 4.5f;
            MinPick = 70;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.42f;
            g = 0.12f;
            b = 0.36f;
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Tiles
{
    // Blok ore Dawnstone. Texture: DawnstoneOreTile.png (sheet 288x270, template ExampleOre)
    public class DawnstoneOreTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;          // terlihat oleh Spelunker / Metal Detector
            Main.tileOreFinderPriority[Type] = 360;
            Main.tileShine2[Type] = true;             // berkilau seperti ore
            Main.tileShine[Type] = 1000;
            Main.tileMergeDirt[Type] = true;          // menyatu dengan tanah
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;            // memancarkan cahaya (lihat ModifyLight)

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(232, 150, 84), name);

            DustType = DustID.GoldFlame;
            HitSound = SoundID.Tink;
            MineResist = 1.2f;
            MinPick = 35;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.32f;
            g = 0.2f;
            b = 0.07f;
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Tiles
{
    // Blok ore Auroracite. Texture: AuroraciteOreTile.png (sheet 288x270, template ExampleOre)
    public class AuroraciteOreTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;          // terlihat oleh Spelunker / Metal Detector
            Main.tileOreFinderPriority[Type] = 405;
            Main.tileShine2[Type] = true;             // berkilau seperti ore
            Main.tileShine[Type] = 850;
            Main.tileMergeDirt[Type] = true;          // menyatu dengan tanah
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;            // memancarkan cahaya (lihat ModifyLight)

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(70, 210, 160), name);

            DustType = DustID.GreenTorch;
            HitSound = SoundID.Tink;
            MineResist = 2.5f;
            MinPick = 110;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.08f;
            g = 0.34f;
            b = 0.26f;
        }
    }
}

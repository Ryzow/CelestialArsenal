using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Tiles
{
    // Texture: SolariteOreTile.png (sheet 288x270)
    public class SolariteOreTile : ModTile
    {
        public override string Texture => "CelestialArsenal/Content/Tiles/Solarite/SolariteOreTile";

        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 400;
            Main.tileShine2[Type] = true;
            Main.tileShine[Type] = 900;
            Main.tileMergeDirt[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;

            AddMapEntry(new Color(235, 130, 30), CreateMapEntryName());

            DustType = DustID.OrangeTorch;
            HitSound = SoundID.Tink;
            MineResist = 2.5f;
            MinPick = 100;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.55f; g = 0.28f; b = 0.06f;
        }
    }
}

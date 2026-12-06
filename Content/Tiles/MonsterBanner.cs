using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using CelestialArsenal.Content.NPCs;

namespace CelestialArsenal.Content.Tiles
{
    // Satu tile untuk semua banner monster. Texture: MonsterBanner.png (4 gaya, tiap gaya 18x52)
    public class MonsterBanner : ModTile
    {
        public enum StyleID
        {
            StarboundSlime,
            MeteoriteCrawler,
            CelestiteWisp,
            CometHusk
        }

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2Top);
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16 };
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.LavaDeath = true;
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.AnchorTop = new AnchorData(AnchorType.Platform, TileObjectData.newTile.Width, 0);
            TileObjectData.addAlternate(0);
            TileObjectData.addTile(Type);

            TileID.Sets.DisableSmartCursor[Type] = true;
            AddMapEntry(new Color(13, 88, 130), Language.GetText("MapObject.Banner"));
        }

        // Banner di dekat player memberi bonus damage terhadap monster yang bersangkutan
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (!closer)
                return;

            int type = (StyleID)(Main.tile[i, j].TileFrameX / 18) switch
            {
                StyleID.StarboundSlime => ModContent.NPCType<StarboundSlime>(),
                StyleID.MeteoriteCrawler => ModContent.NPCType<MeteoriteCrawler>(),
                StyleID.CelestiteWisp => ModContent.NPCType<CelestiteWisp>(),
                StyleID.CometHusk => ModContent.NPCType<CometHusk>(),
                _ => -1
            };

            if (type >= 0)
            {
                Main.SceneMetrics.NPCBannerBuff[type] = true;
                Main.SceneMetrics.hasBanner = true;
            }
        }

        public override void SetSpriteEffects(int i, int j, ref SpriteEffects spriteEffects)
        {
            if (i % 2 == 1)
                spriteEffects = SpriteEffects.FlipHorizontally;
        }
    }
}

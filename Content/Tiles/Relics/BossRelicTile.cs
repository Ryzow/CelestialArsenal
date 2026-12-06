using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CelestialArsenal.Content.Tiles.Relics
{
    // Dasar semua relic boss (Master Mode): pedestal 3x4 + patung emas yang melayang di atasnya.
    // Pedestal: RelicPedestal.png (54x72). Patung: <Nama>RelicFloat.png (50x50), satu per boss.
    public abstract class BossRelicTile : ModTile
    {
        public const int FrameWidth = 18 * 3;
        public const int FrameHeight = 18 * 4;

        private Asset<Texture2D> relicTexture;

        // Path tekstur patung yang melayang
        protected abstract string RelicTexturePath { get; }

        // Semua relic memakai pedestal yang sama
        public override string Texture => "CelestialArsenal/Content/Tiles/Relics/RelicPedestal";

        public override void Load()
        {
            relicTexture = ModContent.Request<Texture2D>(RelicTexturePath);
        }

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x4);
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(233, 207, 94), Language.GetText("MapObject.Relic"));
        }

        public override bool CreateDust(int i, int j, ref int type) => false;

        public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
        {
            tileFrameX %= FrameWidth;
            tileFrameY %= FrameHeight;
        }

        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            // Hanya tile kiri-atas yang menggambar patung
            if (drawData.tileFrameX % FrameWidth == 0 && drawData.tileFrameY % FrameHeight == 0)
                Main.instance.TilesRenderer.AddSpecialLegacyPoint(i, j);
        }

        public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Vector2 offScreen = new Vector2(Main.offScreenRange);
            Point p = new Point(i, j);
            Tile tile = Main.tile[p.X, p.Y];
            if (tile == null || !tile.HasTile)
                return;

            Texture2D texture = relicTexture.Value;
            Rectangle frame = texture.Bounds;
            Vector2 origin = frame.Size() / 2f;
            Vector2 worldPos = p.ToWorldCoordinates(24f, 64f);
            Color color = Lighting.GetColor(p.X, p.Y);

            // Naik-turun perlahan
            const float TwoPi = (float)Math.PI * 2f;
            float offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * TwoPi / 5f);
            Vector2 drawPos = worldPos + offScreen - Main.screenPosition + new Vector2(0f, -40f) + new Vector2(0f, offset * 4f);

            spriteBatch.Draw(texture, drawPos, frame, color, 0f, origin, 1f, SpriteEffects.None, 0f);

            // Cahaya berdenyut di sekeliling patung
            float scale = (float)Math.Sin(Main.GlobalTimeWrappedHourly * TwoPi / 2f) * 0.3f + 0.7f;
            Color effectColor = color;
            effectColor.A = 0;
            effectColor = effectColor * 0.1f * scale;
            for (float a = 0f; a < 1f; a += 355f / (678f * (float)Math.PI))
                spriteBatch.Draw(texture, drawPos + (TwoPi * a).ToRotationVector2() * (6f + offset * 2f), frame, effectColor, 0f, origin, 1f, SpriteEffects.None, 0f);
        }
    }

    public class StellarGolemRelicTile : BossRelicTile
    {
        protected override string RelicTexturePath => "CelestialArsenal/Content/Tiles/Relics/StellarGolemRelicFloat";
    }

    public class AscendantRelicTile : BossRelicTile
    {
        protected override string RelicTexturePath => "CelestialArsenal/Content/Tiles/Relics/AscendantRelicFloat";
    }

    public class DawnstoneGuardianRelicTile : BossRelicTile
    {
        protected override string RelicTexturePath => "CelestialArsenal/Content/Tiles/Relics/DawnstoneGuardianRelicFloat";
    }
}

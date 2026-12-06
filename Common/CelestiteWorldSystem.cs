using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Common
{
    // Memunculkan Celestite di dunia setelah boss jahat pertama dikalahkan
    // (Eater of Worlds atau Brain of Cthulhu, keduanya menyalakan NPC.downedBoss2).
    // Bentuknya: kawah bintang besar di permukaan, vena ore di kedalaman tengah,
    // dan lingkaran ore kecil yang melayang di langit.
    public class CelestiteWorldSystem : ModSystem
    {
        public static bool OreGenerated;

        public override void ClearWorld()
        {
            OreGenerated = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (OreGenerated)
                tag["celestiteGenerated"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            OreGenerated = tag.ContainsKey("celestiteGenerated");
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            if (OreGenerated || !NPC.downedBoss2)
                return;

            OreGenerated = true;
            Generate();
            Announce();
        }

        public static void Announce()
        {
            string key = "Mods.CelestialArsenal.Common.CelestiteMessage";
            Color color = new Color(110, 190, 255);

            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(key), color);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
        }

        // Dipakai juga oleh perintah /celestite untuk menguji
        public static void Generate()
        {
            int oreType = ModContent.TileType<CelestiteOreTile>();

            // Kawah bintang di permukaan: 5 (small) sampai 8 (large)
            int craters = Main.maxTilesX / 1400 + 2;
            for (int i = 0; i < craters; i++)
                TryMakeCrater(oreType);

            // Vena besar di kedalaman tengah: 35 sampai 70
            int veins = Main.maxTilesX / 120;
            int minY = (int)Main.rockLayer + 20;
            int maxY = (int)(Main.rockLayer + (Main.maxTilesY - 200 - Main.rockLayer) * 0.45);
            for (int i = 0; i < veins; i++)
            {
                int x = WorldGen.genRand.Next(100, Main.maxTilesX - 100);
                int y = WorldGen.genRand.Next(minY, Math.Max(minY + 1, maxY));
                WorldGen.TileRunner(x, y, WorldGen.genRand.Next(6, 11), WorldGen.genRand.Next(8, 15), oreType);
            }

            // Lingkaran ore kecil yang melayang di langit: 9 sampai 15
            int rings = Main.maxTilesX / 700 + 3;
            for (int i = 0; i < rings; i++)
                TryMakeSkyRing(oreType);

            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        // ---------------------------------------------------------------- helpers
        private static void SetOre(int x, int y, int oreType)
        {
            if (!WorldGen.InWorld(x, y, 10))
                return;

            Tile tile = Main.tile[x, y];
            tile.HasTile = true;
            tile.TileType = (ushort)oreType;
            tile.IsHalfBlock = false;
            tile.Slope = SlopeType.Solid;
        }

        private static int SurfaceY(int x)
        {
            int y = 60;
            while (y < Main.worldSurface && !(Main.tile[x, y].HasTile && Main.tileSolid[Main.tile[x, y].TileType]))
                y++;
            return y >= Main.worldSurface ? -1 : y;
        }

        private static void FrameArea(int x0, int y0, int x1, int y1)
        {
            for (int x = x0; x <= x1; x++)
                for (int y = y0; y <= y1; y++)
                    if (WorldGen.InWorld(x, y, 5))
                        WorldGen.SquareTileFrame(x, y, true);
        }

        // ---------------------------------------------------------------- kawah bintang
        private static void TryMakeCrater(int oreType)
        {
            for (int attempt = 0; attempt < 400; attempt++)
            {
                int x = WorldGen.genRand.Next(Main.maxTilesX / 10, Main.maxTilesX * 9 / 10);
                if (Math.Abs(x - Main.spawnTileX) < 140 || Math.Abs(x - Main.dungeonX) < 170)
                    continue;

                int y = SurfaceY(x);
                if (y < 0 || y >= Main.worldSurface - 25)
                    continue;

                // Hanya di tanah alami (bukan dungeon, hive, dst)
                ushort t = Main.tile[x, y].TileType;
                if (t != TileID.Dirt && t != TileID.Grass && t != TileID.Stone && t != TileID.Sand
                    && t != TileID.SnowBlock && t != TileID.IceBlock && t != TileID.CorruptGrass
                    && t != TileID.CrimsonGrass && t != TileID.Ebonstone && t != TileID.Crimstone)
                    continue;

                // Permukaan harus cukup rata di sepanjang kawah
                int left = SurfaceY(x - 20);
                int right = SurfaceY(x + 20);
                if (left < 0 || right < 0 || Math.Abs(left - y) > 8 || Math.Abs(right - y) > 8)
                    continue;

                MakeCrater(x, y, oreType);
                return;
            }
        }

        private static void MakeCrater(int cx, int surfaceY, int oreType)
        {
            int radius = WorldGen.genRand.Next(14, 20);
            int depth = WorldGen.genRand.Next(8, 13);

            // Gali mangkuk kawah (termasuk pohon / tumbuhan di atasnya)
            for (int dx = -radius; dx <= radius; dx++)
            {
                double f = Math.Sqrt(1.0 - (double)(dx * dx) / (radius * radius));
                int bottom = surfaceY + (int)(depth * f);
                for (int yy = surfaceY - 14; yy <= bottom; yy++)
                {
                    if (WorldGen.InWorld(cx + dx, yy, 10) && Main.tile[cx + dx, yy].HasTile)
                        WorldGen.KillTile(cx + dx, yy, false, false, true);
                }
            }

            // Lapisan ore tebal (3 sampai 5 blok) di seluruh dasar dan dinding kawah
            for (int dx = -radius - 1; dx <= radius + 1; dx++)
            {
                double ratio = Math.Min(1.0, (double)(dx * dx) / (radius * radius));
                int bottom = surfaceY + (int)(depth * Math.Sqrt(1.0 - ratio));
                int thickness = WorldGen.genRand.Next(3, 6);
                for (int t = 1; t <= thickness; t++)
                    SetOre(cx + dx, bottom + t, oreType);
                // dinding: tambahkan ore ke samping di tepi kawah
                if (Math.Abs(dx) >= radius - 2)
                    for (int s = 0; s < 3; s++)
                        SetOre(cx + dx + Math.Sign(dx) * (s + 1), bottom, oreType);
            }

            // Kantong ore tambahan di bawah dasar kawah
            for (int k = 0; k < 8; k++)
            {
                int px = cx + WorldGen.genRand.Next(-radius + 3, radius - 2);
                double ratio = Math.Min(1.0, (double)((px - cx) * (px - cx)) / (radius * radius));
                int floor = surfaceY + (int)(depth * Math.Sqrt(1.0 - ratio));
                WorldGen.TileRunner(px, floor + 4, WorldGen.genRand.Next(5, 9), WorldGen.genRand.Next(8, 13),
                    oreType, false, 0f, 0f, false, true);
            }

            FrameArea(cx - radius - 6, surfaceY - 16, cx + radius + 6, surfaceY + depth + 14);

            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, cx, surfaceY + depth / 2, radius * 2 + 20);
        }

        // ---------------------------------------------------------------- lingkaran di langit
        private static void TryMakeSkyRing(int oreType)
        {
            for (int attempt = 0; attempt < 250; attempt++)
            {
                int r = WorldGen.genRand.Next(4, 7);
                int x = WorldGen.genRand.Next(Main.maxTilesX / 8, Main.maxTilesX * 7 / 8);
                int minY = 80;
                int maxY = Math.Max(minY + 30, (int)(Main.worldSurface * 0.45));
                int y = WorldGen.genRand.Next(minY, maxY);

                // Area di sekitar lingkaran harus kosong (tidak menabrak pulau langit)
                bool free = true;
                for (int dx = -r - 3; dx <= r + 3 && free; dx++)
                    for (int dy = -r - 3; dy <= r + 3 && free; dy++)
                        if (!WorldGen.InWorld(x + dx, y + dy, 20) || Main.tile[x + dx, y + dy].HasTile)
                            free = false;
                if (!free)
                    continue;

                for (int dx = -r; dx <= r; dx++)
                {
                    for (int dy = -r; dy <= r; dy++)
                    {
                        double dist = Math.Sqrt(dx * dx + dy * dy);
                        if (dist <= r && dist >= r - 1.7)
                            SetOre(x + dx, y + dy, oreType);
                    }
                }
                // inti kecil di tengah
                SetOre(x, y, oreType);
                SetOre(x + 1, y, oreType);
                SetOre(x, y + 1, oreType);
                SetOre(x + 1, y + 1, oreType);

                FrameArea(x - r - 3, y - r - 3, x + r + 3, y + r + 3);
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, x, y, r * 2 + 8);
                return;
            }
        }
    }
}

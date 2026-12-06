using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.WorldBuilding;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Common
{
    // Memunculkan 5 ore baru sesuai progres:
    //   Dawnstone, Moonsilver  -> saat dunia dibuat (dunia lama: otomatis saat pertama dimuat)
    //   Auroracite             -> Hardmode, setelah mech boss pertama dikalahkan
    //   (Celestite             -> setelah Eater of Worlds / Brain of Cthulhu, sistem lama)
    //   Umbralite              -> Hardmode, setelah ketiga mech boss dikalahkan
    //   Astralite              -> setelah Stellar Golem dikalahkan
    public class CelestialOreWorldSystem : ModSystem
    {
        public static bool EarlyOresGenerated;
        public static bool AuroraciteGenerated;
        public static bool UmbraliteGenerated;
        public static bool AstraliteGenerated;

        private static readonly ushort[] HostRock =
        {
            TileID.Dirt, TileID.Stone, TileID.Mud, TileID.ClayBlock, TileID.SnowBlock, TileID.IceBlock, TileID.Slush, TileID.Silt
        };

        private static readonly ushort[] IceRock = { TileID.SnowBlock, TileID.IceBlock, TileID.Slush };

        public override void ClearWorld()
        {
            EarlyOresGenerated = false;
            AuroraciteGenerated = false;
            UmbraliteGenerated = false;
            AstraliteGenerated = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (EarlyOresGenerated) tag["earlyOres"] = true;
            if (AuroraciteGenerated) tag["auroracite"] = true;
            if (UmbraliteGenerated) tag["umbralite"] = true;
            if (AstraliteGenerated) tag["astralite"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            EarlyOresGenerated = tag.ContainsKey("earlyOres");
            AuroraciteGenerated = tag.ContainsKey("auroracite");
            UmbraliteGenerated = tag.ContainsKey("umbralite");
            AstraliteGenerated = tag.ContainsKey("astralite");
        }

        // ---------------------------------------------------------------- dunia baru
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int shinies = tasks.FindIndex(t => t.Name.Equals("Shinies"));
            if (shinies == -1)
                return;

            tasks.Insert(shinies + 1, new PassLegacy("Celestial Early Ores", (progress, config) =>
            {
                progress.Message = Language.GetTextValue("Mods.CelestialArsenal.Common.GenEarlyOres");
                GenerateEarly();
                EarlyOresGenerated = true;
            }));
        }

        // ---------------------------------------------------------------- dunia yang sedang berjalan
        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            bool changed = false;

            if (!EarlyOresGenerated)
            {
                EarlyOresGenerated = true;
                GenerateEarly();
                Announce("EarlyOresMessage", new Color(240, 190, 120));
                changed = true;
            }
            if (!AuroraciteGenerated && HardmodeProgression.Stage2)
            {
                AuroraciteGenerated = true;
                GenerateAuroracite();
                Announce("AuroraciteMessage", new Color(110, 235, 190));
                changed = true;
            }
            if (!UmbraliteGenerated && HardmodeProgression.Stage3)
            {
                UmbraliteGenerated = true;
                GenerateUmbralite();
                Announce("UmbraliteMessage", new Color(170, 120, 240));
                changed = true;
            }
            if (!AstraliteGenerated && DownedBossSystem.downedStellarGolem)
            {
                AstraliteGenerated = true;
                GenerateAstralite();
                Announce("AstraliteMessage", new Color(255, 140, 210));
                changed = true;
            }

            if (changed && Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public static void Announce(string key, Color color)
        {
            string full = "Mods.CelestialArsenal.Common." + key;
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(full), color);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(full), color);
        }

        private static double Scale => Main.maxTilesX * (double)Main.maxTilesY / (4200.0 * 1200.0);

        // ---------------------------------------------------------------- generator
        public static void GenerateEarly()
        {
            GenerateDawnstone();
            GenerateMoonsilver();
        }

        // Lapisan atas: dari permukaan sampai awal kedalaman batu
        public static void GenerateDawnstone()
        {
            Scatter(ModContent.TileType<DawnstoneOreTile>(), (int)(95 * Scale),
                (int)Main.worldSurface - 20, (int)Main.rockLayer + 60, 3, 6, 5, 9, HostRock);
        }

        // Gua dalam
        public static void GenerateMoonsilver()
        {
            Scatter(ModContent.TileType<MoonsilverOreTile>(), (int)(70 * Scale),
                (int)Main.rockLayer, Main.maxTilesY - 300, 4, 7, 5, 9, HostRock);
        }

        // Gua dan biome salju / es
        public static void GenerateAuroracite()
        {
            int type = ModContent.TileType<AuroraciteOreTile>();
            Scatter(type, (int)(45 * Scale), (int)Main.rockLayer - 40, Main.maxTilesY - 260, 4, 8, 6, 10, HostRock);
            Scatter(type, (int)(18 * Scale), (int)Main.worldSurface, (int)Main.rockLayer + 120, 4, 8, 6, 10, IceRock);
        }

        // Dasar gua, tepat di atas Underworld
        public static void GenerateUmbralite()
        {
            int hell = Main.UnderworldLayer;
            Scatter(ModContent.TileType<UmbraliteOreTile>(), (int)(40 * Scale),
                hell - 170, hell - 10, 5, 8, 6, 10, HostRock);
        }

        // Gugusan bintang di langit + vena di kedalaman
        public static void GenerateAstralite()
        {
            int type = ModContent.TileType<AstraliteOreTile>();

            int clusters = Main.maxTilesX / 600 + 4;
            for (int i = 0; i < clusters; i++)
                TryMakeSkyStar(type);

            int rock = (int)Main.rockLayer;
            int minY = rock + (int)((Main.UnderworldLayer - rock) * 0.25);
            Scatter(type, (int)(28 * Scale), minY, Main.UnderworldLayer - 80, 5, 9, 7, 11, HostRock);
        }

        // ---------------------------------------------------------------- helpers
        private static void Scatter(int oreType, int count, int minY, int maxY,
            int strMin, int strMax, int stepMin, int stepMax, ushort[] hosts)
        {
            int placed = 0;
            for (int attempt = 0; attempt < count * 40 && placed < count; attempt++)
            {
                int x = WorldGen.genRand.Next(100, Main.maxTilesX - 100);
                int y = WorldGen.genRand.Next(minY, Math.Max(minY + 1, maxY));
                if (!WorldGen.InWorld(x, y, 100))
                    continue;

                Tile tile = Main.tile[x, y];
                if (!tile.HasTile || Main.wallDungeon[tile.WallType] || Array.IndexOf(hosts, tile.TileType) < 0)
                    continue;

                WorldGen.TileRunner(x, y, WorldGen.genRand.Next(strMin, strMax + 1),
                    WorldGen.genRand.Next(stepMin, stepMax + 1), oreType);
                placed++;
            }
        }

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

        // Bintang 4 sudut (astroid) yang melayang di langit
        private static void TryMakeSkyStar(int oreType)
        {
            for (int attempt = 0; attempt < 250; attempt++)
            {
                int r = WorldGen.genRand.Next(5, 8);
                int x = WorldGen.genRand.Next(Main.maxTilesX / 8, Main.maxTilesX * 7 / 8);
                int minY = 80;
                int maxY = Math.Max(minY + 30, (int)(Main.worldSurface * 0.45));
                int y = WorldGen.genRand.Next(minY, maxY);

                bool free = true;
                for (int dx = -r - 3; dx <= r + 3 && free; dx++)
                    for (int dy = -r - 3; dy <= r + 3 && free; dy++)
                        if (!WorldGen.InWorld(x + dx, y + dy, 20) || Main.tile[x + dx, y + dy].HasTile)
                            free = false;
                if (!free)
                    continue;

                double limit = Math.Pow(r, 2.0 / 3.0);
                for (int dx = -r; dx <= r; dx++)
                {
                    for (int dy = -r; dy <= r; dy++)
                    {
                        double v = Math.Pow(Math.Abs(dx), 2.0 / 3.0) + Math.Pow(Math.Abs(dy), 2.0 / 3.0);
                        if (v <= limit || Math.Sqrt(dx * dx + dy * dy) <= 1.8)
                            SetOre(x + dx, y + dy, oreType);
                    }
                }

                for (int dx = -r - 3; dx <= r + 3; dx++)
                    for (int dy = -r - 3; dy <= r + 3; dy++)
                        if (WorldGen.InWorld(x + dx, y + dy, 5))
                            WorldGen.SquareTileFrame(x + dx, y + dy, true);

                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, x, y, r * 2 + 8);
                return;
            }
        }
    }
}

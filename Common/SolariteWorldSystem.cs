using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.IO;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.WorldBuilding;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Common
{
    // Solarite muncul di lapisan gua saat Hardmode dimulai (Stage1).
    // Dunia lama yang sudah memiliki vena Solarite tidak diubah; vena itu kini butuh pickaxe 100+.
    public class SolariteWorldSystem : ModSystem
    {
        public static bool Generated;

        public override void ClearWorld() => Generated = false;
        public override void SaveWorldData(TagCompound tag) { if (Generated) tag["solariteGenerated"] = true; }
        public override void LoadWorldData(TagCompound tag) => Generated = tag.ContainsKey("solariteGenerated");

        public override void PostUpdateWorld()
        {
            if (Generated || !HardmodeProgression.Stage1 || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            Generated = true;
            Generate();
            CelestialOreWorldSystem.Announce("SolariteMessage", new Color(255, 190, 90));
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public static void Generate()
        {
            int ore = ModContent.TileType<SolariteOreTile>();
            int count = (int)(Main.maxTilesX * Main.maxTilesY * 0.00005);
            int minY = (int)Main.worldSurface + 30;
            int maxY = (int)Main.rockLayer + 150;
            for (int i = 0; i < count; i++)
            {
                int x = WorldGen.genRand.Next(100, Main.maxTilesX - 100);
                int y = WorldGen.genRand.Next(minY, Math.Max(minY + 1, maxY));
                WorldGen.TileRunner(x, y, WorldGen.genRand.Next(4, 8), WorldGen.genRand.Next(5, 10), ore);
            }
        }
    }
}

using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CelestialArsenal.Common
{
    // =====================================================================================
    //  Starfall Night (0.4.0) - event malam khusus fase early pre-Hardmode.
    //  Aktif hanya setelah Eye of Cthulhu dan sebelum Skeletron dikalahkan (dan sebelum Hardmode).
    //  Peluang 1 dari 5 setiap malam. Selama event: hujan bintang jatuh di permukaan, spawn mob
    //  lebih sering, mob awal mod ini lebih sering muncul, dan musuh punya peluang menjatuhkan Fallen Star.
    // =====================================================================================
    public class StarfallNightSystem : ModSystem
    {
        public static bool Active;
        private static bool wasDay = true;

        public static bool CanRun => NPC.downedBoss1 && !NPC.downedBoss3 && !Main.hardMode;

        // Pengali peluang spawn untuk mob awal mod ini
        public static float SpawnBoost => Active ? 2.5f : 1f;

        public override void ClearWorld()
        {
            Active = false;
            wasDay = true;
        }

        public override void OnWorldLoad()
        {
            wasDay = Main.dayTime;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (Active)
                tag["starfallNight"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Active = tag.ContainsKey("starfallNight");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Active);
        }

        public override void NetReceive(BinaryReader reader)
        {
            Active = reader.ReadBoolean();
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            bool day = Main.dayTime;

            // Senja: undi apakah malam ini jadi Starfall Night
            if (wasDay && !day && !Active && CanRun
                && !Main.bloodMoon && !Main.pumpkinMoon && !Main.snowMoon && !Main.eclipse
                && Main.rand.NextBool(5))
            {
                SetActive(true);
            }

            // Fajar, atau fase early sudah lewat: event berakhir
            if (Active && (day || !CanRun))
                SetActive(false);

            wasDay = day;

            // Hujan bintang di sekitar tiap pemain di permukaan
            if (Active && !day && Main.GameUpdateCount % 80 == 0)
            {
                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    Player p = Main.player[i];
                    if (!p.active || p.dead || !p.ZoneOverworldHeight || !Main.rand.NextBool(2))
                        continue;

                    Vector2 pos = new Vector2(p.Center.X + Main.rand.NextFloat(-900f, 900f), p.Center.Y - 800f);
                    Vector2 vel = new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(8f, 12f));
                    Projectile.NewProjectile(new EntitySource_WorldEvent("StarfallNight"), pos, vel,
                        ProjectileID.FallingStar, 1000, 10f, Main.myPlayer);
                }
            }
        }

        private static void SetActive(bool value)
        {
            Active = value;
            string key = value ? "Mods.CelestialArsenal.Common.StarfallNightStart" : "Mods.CelestialArsenal.Common.StarfallNightEnd";
            Color color = value ? new Color(255, 230, 120) : new Color(150, 190, 255);

            if (Main.netMode == NetmodeID.Server)
            {
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
                NetMessage.SendData(MessageID.WorldData);
            }
            else
            {
                Main.NewText(Language.GetTextValue(key), color);
            }
        }
    }

    // Efek event pada spawn musuh dan loot
    public class StarfallNightGlobalNPC : GlobalNPC
    {
        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (StarfallNightSystem.Active && player.ZoneOverworldHeight)
            {
                spawnRate = (int)(spawnRate * 0.6f);
                maxSpawns = (int)(maxSpawns * 1.5f);
            }
        }

        public override void ModifyGlobalLoot(GlobalLoot globalLoot)
        {
            globalLoot.Add(ItemDropRule.ByCondition(new StarfallNightDropCondition(), ItemID.FallenStar, 12));
        }
    }
}

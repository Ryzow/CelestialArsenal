using System;
using System.Collections.Generic;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.Accessories;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.NPCs.Bosses;
using CelestialArsenal.Content.Items.MiniBossDrops;
using CelestialArsenal.Content.Items.Weapons;
using CelestialArsenal.Content.NPCs.MiniBosses;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CelestialArsenal.Common.Systems
{
    /// <summary>
    /// Optional integration. Celestial Arsenal does not depend on Boss Checklist;
    /// the entries are registered only when Boss Checklist 1.6 or newer is installed.
    /// Two entries: the Stellar Golem, and Stellar Golem: Ascendant (a post-Moon Lord boss that
    /// disguises itself as the Golem when daybreak arrives mid-fight).
    /// </summary>
    public class BossChecklistIntegration : ModSystem
    {
        public override void PostSetupContent()
        {
            if (!ModLoader.TryGetMod("BossChecklist", out Mod bossChecklist))
                return;

            if (bossChecklist.Version < new Version(1, 6))
            {
                Mod.Logger.Warn("Boss Checklist is installed, but version 1.6+ is required for LogBoss integration.");
                return;
            }

            try
            {
                // Hardmode mini-bosses (0.4.2). Weights place them between the vanilla Hardmode bosses by when they become available.
                bossChecklist.Call(
                    "LogBoss",
                    Mod,
                    "DawnstoneGuardian",
                    7.3f,
                    (Func<bool>)(() => DownedBossSystem.downedDawnstoneGuardian),
                    ModContent.NPCType<DawnstoneGuardian>(),
                    new Dictionary<string, object>
                    {
                        ["spawnItems"] = ModContent.ItemType<DawnstoneIdol>(),
                        ["spawnInfo"] = Language.GetText("Mods.CelestialArsenal.BossChecklist.DawnstoneGuardianSpawn"),
                        ["collectibles"] = new List<int>
                        {
                            ModContent.ItemType<GuardianSunstone>(),
                            ModContent.ItemType<DawnforgedMaul>(),
                            ModContent.ItemType<SolarAegisRing>(),
                            ModContent.ItemType<GuardianCore>(),
                            ModContent.ItemType<DawnstoneBand>()
                        }
                    }
                );

                bossChecklist.Call(
                    "LogBoss",
                    Mod,
                    "FrostlightSentinel",
                    8.8f,
                    (Func<bool>)(() => DownedBossSystem.downedFrostlightSentinel),
                    ModContent.NPCType<FrostlightSentinel>(),
                    new Dictionary<string, object>
                    {
                                                ["spawnInfo"] = Language.GetText("Mods.CelestialArsenal.BossChecklist.FrostlightSentinelSpawn"),
                        ["collectibles"] = new List<int>
                        {
                            ModContent.ItemType<SentinelPrism>(),
                            ModContent.ItemType<FrostlightGlaive>(),
                            ModContent.ItemType<RimeguardCharm>(),
                            ModContent.ItemType<AuroracitePrism>()
                        }
                    }
                );

                bossChecklist.Call(
                    "LogBoss",
                    Mod,
                    "NovaWraith",
                    9.4f,
                    (Func<bool>)(() => DownedBossSystem.downedNovaWraith),
                    ModContent.NPCType<NovaWraith>(),
                    new Dictionary<string, object>
                    {
                                                ["spawnInfo"] = Language.GetText("Mods.CelestialArsenal.BossChecklist.NovaWraithSpawn"),
                        ["collectibles"] = new List<int>
                        {
                            ModContent.ItemType<WraithStardust>(),
                            ModContent.ItemType<NovaSeekerStaff>(),
                            ModContent.ItemType<NovaHeartCore>()
                        }
                    }
                );

                bossChecklist.Call(
                    "LogBoss",
                    Mod,
                    "StarfallArcher",
                    10.4f,
                    (Func<bool>)(() => DownedBossSystem.downedStarfallArcher),
                    ModContent.NPCType<StarfallArcher>(),
                    new Dictionary<string, object>
                    {
                                                ["spawnInfo"] = Language.GetText("Mods.CelestialArsenal.BossChecklist.StarfallArcherSpawn"),
                        ["collectibles"] = new List<int>
                        {
                            ModContent.ItemType<MeteorSplinter>(),
                            ModContent.ItemType<StarfallLongbow>(),
                            ModContent.ItemType<CelestialQuiver>(),
                            ModContent.ItemType<StarfallBlade>()
                        }
                    }
                );

                bossChecklist.Call(
                    "LogBoss",
                    Mod,
                    "UmbralShade",
                    11.3f,
                    (Func<bool>)(() => DownedBossSystem.downedUmbralShade),
                    ModContent.NPCType<UmbralShade>(),
                    new Dictionary<string, object>
                    {
                                                ["spawnInfo"] = Language.GetText("Mods.CelestialArsenal.BossChecklist.UmbralShadeSpawn"),
                        ["collectibles"] = new List<int>
                        {
                            ModContent.ItemType<ShadeEssence>(),
                            ModContent.ItemType<UmbralFang>(),
                            ModContent.ItemType<ShadeCloak>()
                        }
                    }
                );

                bossChecklist.Call(
                    "LogBoss",
                    Mod,
                    "StellarGolem", // Keep this key stable for cross-mod compatibility.
                    5.5f,            // Late pre-Hardmode progression weight.
                    (Func<bool>)(() => DownedBossSystem.downedStellarGolem),
                    ModContent.NPCType<StellarGolem>(),
                    new Dictionary<string, object>
                    {
                        ["spawnItems"] = ModContent.ItemType<StarforgedBeacon>(),
                        ["spawnInfo"] = Language.GetText("Mods.CelestialArsenal.BossChecklist.StellarGolemSpawn"),
                        ["collectibles"] = new List<int>
                        {
                            ModContent.ItemType<StellarGolemTrophy>(),
                            ModContent.ItemType<AethelredGreatblade>(),
                            ModContent.ItemType<StellarCoreStaff>(),
                            ModContent.ItemType<StellarChakram>(),
                            ModContent.ItemType<HeartOfTheGolem>()
                        }
                    }
                );

                bossChecklist.Call(
                    "LogBoss",
                    Mod,
                    "StellarGolemAscendant",
                    15.5f,   // post-Moon Lord
                    (Func<bool>)(() => DownedBossSystem.downedAscendant),
                    ModContent.NPCType<StellarGolemAscendant>(),
                    new Dictionary<string, object>
                    {
                        ["spawnItems"] = ModContent.ItemType<AscendantSigil>(),
                        ["spawnInfo"] = Language.GetText("Mods.CelestialArsenal.BossChecklist.AscendantSpawn"),
                        // Stays a surprise: hidden until the player has met it at daybreak or beaten Moon Lord.
                        ["availability"] = (Func<bool>)(() => DownedBossSystem.ascendantEncounterResolved || DownedBossSystem.downedAscendant || NPC.downedMoonlord),
                        ["collectibles"] = new List<int>
                        {
                            ModContent.ItemType<AstralVerdict>(),
                            ModContent.ItemType<AscendantMantle>(),
                            ModContent.ItemType<AscendantStarCore>()
                        }
                    }
                );

                // Boss Hardmode: dipanggil dengan Duskblade Sigil di malam hari setelah ketiga mech boss.
                bossChecklist.Call(
                    "LogBoss",
                    Mod,
                    "DuskbladeKnight",
                    9.5f,   // setelah Skeletron Prime, sebelum Plantera
                    (Func<bool>)(() => DownedBossSystem.downedDuskbladeKnight),
                    ModContent.NPCType<Content.NPCs.Bosses.DuskbladeKnight>(),
                    new Dictionary<string, object>
                    {
                        ["spawnItems"] = ModContent.ItemType<DuskSigil>(),
                        ["spawnInfo"] = Language.GetText("Mods.CelestialArsenal.BossChecklist.DuskbladeKnightSpawn"),
                        ["collectibles"] = new List<int>
                        {
                            ModContent.ItemType<DuskbladeCrest>(),
                            ModContent.ItemType<Content.Items.Weapons.UmbraliteReaper>()
                        }
                    }
                );
            }
            catch (Exception exception)
            {
                // A third-party integration must never prevent the main mod from loading.
                Mod.Logger.Warn("Boss Checklist integration failed: " + exception);
            }
        }
    }
}

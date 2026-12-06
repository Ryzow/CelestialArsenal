using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CelestialArsenal.Common
{
    // Menyimpan boss mana yang sudah dikalahkan di dunia ini
    public class DownedBossSystem : ModSystem
    {
        public static bool downedStellarGolem;

        // Duskblade Knight (boss Hardmode setelah ketiga mech boss) dikalahkan di dunia ini.
        public static bool downedDuskbladeKnight;

        // Dawnstone Guardian (mini-boss early pre-Hardmode) dikalahkan di dunia ini.
        public static bool downedDawnstoneGuardian;

        // Humanoid Ascendant defeated at least once in this world.
        public static bool downedAscendant;

        // The "first encounter" survival event of the Ascendant has been resolved in this world:
        // either the boss withdrew through its rift, or somebody defeated it outright.
        // While this is false, the next Ascendant is a survival encounter. Persisted per world.
        public static bool ascendantEncounterResolved;

        // Hardmode mini-bosses defeated at least once in this world (Dawnstone Guardian uses its flag above).
        public static bool downedFrostlightSentinel;
        public static bool downedNovaWraith;
        public static bool downedStarfallArcher;
        public static bool downedUmbralShade;

        public override void ClearWorld()
        {
            downedStellarGolem = false;
            downedDuskbladeKnight = false;
            downedDawnstoneGuardian = false;
            downedAscendant = false;
            ascendantEncounterResolved = false;
            downedFrostlightSentinel = downedNovaWraith = downedStarfallArcher = downedUmbralShade = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (downedStellarGolem)
                tag["downedStellarGolem"] = true;
            if (downedDuskbladeKnight)
                tag["downedDuskbladeKnight"] = true;
            if (downedDawnstoneGuardian)
                tag["downedDawnstoneGuardian"] = true;
            if (downedAscendant)
                tag["downedAscendant"] = true;
            if (ascendantEncounterResolved)
                tag["ascendantEncounterResolved"] = true;
            if (downedFrostlightSentinel) tag["downedFrostlightSentinel"] = true;
            if (downedNovaWraith) tag["downedNovaWraith"] = true;
            if (downedStarfallArcher) tag["downedStarfallArcher"] = true;
            if (downedUmbralShade) tag["downedUmbralShade"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            downedStellarGolem = tag.ContainsKey("downedStellarGolem");
            downedDuskbladeKnight = tag.ContainsKey("downedDuskbladeKnight");
            downedDawnstoneGuardian = tag.ContainsKey("downedDawnstoneGuardian");
            downedAscendant = tag.ContainsKey("downedAscendant");
            ascendantEncounterResolved = tag.ContainsKey("ascendantEncounterResolved");
            downedFrostlightSentinel = tag.ContainsKey("downedFrostlightSentinel");
            downedNovaWraith = tag.ContainsKey("downedNovaWraith");
            downedStarfallArcher = tag.ContainsKey("downedStarfallArcher");
            downedUmbralShade = tag.ContainsKey("downedUmbralShade");
        }

        public override void NetSend(BinaryWriter writer)
        {
            BitsByte flags = new BitsByte();
            flags[0] = downedStellarGolem;
            flags[1] = downedAscendant;
            flags[2] = ascendantEncounterResolved;
            flags[3] = downedDawnstoneGuardian;
            flags[4] = downedDuskbladeKnight;
            writer.Write(flags);
            BitsByte more = new BitsByte();
            more[0] = downedFrostlightSentinel;
            more[1] = downedNovaWraith;
            more[2] = downedStarfallArcher;
            more[3] = downedUmbralShade;
            writer.Write(more);
        }

        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            downedStellarGolem = flags[0];
            downedAscendant = flags[1];
            ascendantEncounterResolved = flags[2];
            downedDawnstoneGuardian = flags[3];
            downedDuskbladeKnight = flags[4];
            BitsByte more = reader.ReadByte();
            downedFrostlightSentinel = more[0];
            downedNovaWraith = more[1];
            downedStarfallArcher = more[2];
            downedUmbralShade = more[3];
        }
    }
}

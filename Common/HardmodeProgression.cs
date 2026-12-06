using Terraria;

namespace CelestialArsenal.Common
{
    // Tahap Hardmode untuk bahan Celestial Arsenal:
    //   Stage1 (Hardmode dimulai)             -> Solarite
    //   Stage2 (setelah mech boss pertama)    -> Auroracite
    //   Stage3 (setelah ketiga mech boss)     -> Umbralite + Duskblade Knight
    public static class HardmodeProgression
    {
        public static bool Stage1 => Main.hardMode;
        public static bool Stage2 => Main.hardMode && NPC.downedMechBossAny;
        public static bool Stage3 => Main.hardMode && NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3;
    }
}

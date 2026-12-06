using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace CelestialArsenal
{
    // Bisa diubah langsung di game: Settings -> Mod Configuration -> Celestial Arsenal
    public class CelestialArsenalConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        // ----- Meteor besar (klik kanan) -----
        [DefaultValue(1.5f)]
        [Range(0.3f, 5f)]
        [Increment(0.1f)]
        public float ChargeTimeSeconds;

        [DefaultValue(4f)]
        [Range(1f, 15f)]
        [Increment(0.5f)]
        public float BigCometDamageMultiplier;

        [DefaultValue(260)]
        [Range(100, 600)]
        [Increment(20)]
        public int ExplosionSize;

        // ----- Mana & cooldown -----
        // Mana per komet (klik kiri). 0 = gratis
        [DefaultValue(12)]
        [Range(0, 50)]
        public int CometManaCost;

        // Mana per bintang Starfall Blade / Starfall Lance. 0 = gratis
        [DefaultValue(5)]
        [Range(0, 20)]
        public int StarManaCost;

        // Mana per tembakan Celestite Scepter (3 pecahan kristal). 0 = gratis
        [DefaultValue(8)]
        [Range(0, 40)]
        public int ScepterManaCost;

        // Mana per tembakan Stellar Core Staff (bola inti). 0 = gratis
        [DefaultValue(14)]
        [Range(0, 60)]
        public int CoreStaffManaCost;

        // Mana untuk satu meteor besar (klik kanan). 0 = gratis
        [DefaultValue(100)]
        [Range(0, 200)]
        public int BigCometManaCost;

        // Cooldown setelah meteor besar keluar. 0 = tanpa cooldown
        [DefaultValue(8f)]
        [Range(0f, 60f)]
        [Increment(1f)]
        public float RightClickCooldownSeconds;

        // ----- Humanoid Ascendant -----
        // HP dasar Humanoid Ascendant (Classic, 1 pemain). Saat bertransformasi, HP penuh diisi ulang ke angka ini.
        // Dikalikan otomatis: Expert x1.15, Master x1.3, dan +40% per pemain tambahan.
        [DefaultValue(320000)]
        [Range(300000, 2000000)]
        [Increment(10000)]
        public int HumanoidLife;

        // Pertemuan pertama Ascendant adalah event bertahan hidup (boss mundur setelah ~105 detik, tidak bisa dibunuh).
        // Matikan agar Ascendant selalu bisa dikalahkan sejak summon pertama.
        [DefaultValue(true)]
        public bool AscendantFirstEncounterSurvival;
    }
}

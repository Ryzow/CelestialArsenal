using Microsoft.Xna.Framework;
using Terraria;

namespace CelestialArsenal.Content.UI
{
    // Warna per boss. Frame, Fill dan Glow memakai tekstur yang sama untuk semua boss;
    // tema hanya mengubah tint (tidak ada layout berbeda per boss).
    public struct CelestialBossBarTheme
    {
        public Color Primary;   // HP penuh
        public Color Bright;    // HP sedang (putih-kebiruan atau sesuai tema)
        public Color Accent;    // warna kristal/permata pada frame (lapisan Glow)
        public Color Title;     // warna nama boss

        public static readonly CelestialBossBarTheme Default = new CelestialBossBarTheme
        {
            Primary = new Color(60, 170, 255),
            Bright = new Color(195, 236, 255),
            Accent = new Color(90, 220, 255),
            Title = new Color(205, 228, 255)
        };

        public static CelestialBossBarTheme For(NPC npc)
        {
            string name = npc.ModNPC?.GetType().Name;
            switch (name)
            {
                case "StellarGolem":          // batu kuno, perak, kristal stellar
                    return Make(70, 150, 255, 185, 215, 255, 110, 170, 255, 195, 212, 240);
                case "StellarGolemAscendant": // putih radian, emas langit, ungu-biru
                    return Make(150, 120, 255, 255, 245, 215, 255, 225, 140, 255, 240, 205);
                case "DawnstoneGuardian":     // emas surya, amber
                    return Make(255, 170, 60, 255, 226, 150, 255, 160, 50, 255, 222, 155);
                case "FrostlightSentinel":    // biru es, perak, cyan pucat
                    return Make(110, 210, 255, 226, 248, 255, 150, 235, 255, 212, 240, 255);
                case "NovaWraith":            // violet kosmik, biru bintang, putih
                    return Make(130, 80, 255, 175, 222, 255, 160, 110, 255, 205, 175, 255);
                case "StarfallArcher":        // navy, perak
                    return Make(60, 110, 220, 200, 215, 240, 190, 210, 255, 192, 207, 240);
                case "UmbralShade":           // violet gelap, kristal ungu
                    return Make(140, 60, 200, 202, 152, 255, 170, 80, 255, 207, 162, 255);
                case "DuskbladeKnight":       // senja violet
                    return Make(150, 80, 210, 232, 172, 255, 200, 100, 255, 217, 152, 255);
            }
            return Default;
        }

        private static CelestialBossBarTheme Make(int pr, int pg, int pb, int br, int bg, int bb, int ar, int ag, int ab, int tr, int tg, int tb)
        {
            return new CelestialBossBarTheme
            {
                Primary = new Color(pr, pg, pb),
                Bright = new Color(br, bg, bb),
                Accent = new Color(ar, ag, ab),
                Title = new Color(tr, tg, tb)
            };
        }

        // Warna fill menurut HP: penuh (tema) -> sedang (terang) -> rendah (violet/merah tua) -> kritis (merah).
        // Empat tahap terakhir sama untuk semua boss agar bahaya selalu terbaca.
        public Color HealthTint(float fraction)
        {
            fraction = MathHelper.Clamp(fraction, 0f, 1f);
            Color violet = new Color(160, 95, 255);
            Color crimson = new Color(225, 55, 95);
            Color red = new Color(255, 40, 45);
            if (fraction >= 0.8f) return Primary;
            if (fraction >= 0.5f) return Color.Lerp(Bright, Primary, (fraction - 0.5f) / 0.3f);
            if (fraction >= 0.3f) return Color.Lerp(violet, Bright, (fraction - 0.3f) / 0.2f);
            if (fraction >= 0.15f) return Color.Lerp(crimson, violet, (fraction - 0.15f) / 0.15f);
            return Color.Lerp(red, crimson, fraction / 0.15f);
        }
    }
}

using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.UI
{
    // Dipanggil untuk SETIAP bar yang digambar lewat sistem boss bar (boss vanilla, boss mod ini, dan mod lain).
    // Mengembalikan false membuat tML melewati gambar bar bawaan; HP/shield/ikon tetap dari logika vanilla.
    public class CelestialGlobalBossBar : GlobalBossBar
    {
        public override bool PreDraw(SpriteBatch spriteBatch, NPC npc, ref BossBarDrawParams drawParams)
        {
            if (!CelestialBossBarRenderer.Enabled)
                return true;
            CelestialBossBarRenderer.DrawTracked(spriteBatch, npc, drawParams);
            return false;
        }
    }
}

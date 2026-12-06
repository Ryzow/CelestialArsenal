using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Texture: CelestiteYoyoProjectile.png (16x16)
    public class CelestiteYoyoProjectile : ModProjectile
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/CelestiteYoyoProjectile";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Projectile.type] = 6f;
            ProjectileID.Sets.YoyosMaximumRange[Projectile.type] = 300f;
            ProjectileID.Sets.YoyosTopSpeed[Projectile.type] = 14f;
        }

        public override void SetDefaults()
        {
            Projectile.extraUpdates = 0;
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.scale = 1f;
            Projectile.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
        }

        public override void PostAI()
        {
            // Jejak cahaya
            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, Vector2.Zero, 100, default, 1f);
                d.noGravity = true;
            }

            // Tiap 75 tick melepas bintang pengejar ke musuh terdekat (butuh mana)
            if (Projectile.owner != Main.myPlayer)
                return;

            Projectile.ai[2]++; // ai[0] dan ai[1] dipakai AI yoyo
            if (Projectile.ai[2] < 75)
                return;

            NPC target = null;
            float best = 450f;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.CanBeChasedBy(Projectile))
                    continue;
                float dist = Vector2.Distance(Projectile.Center, npc.Center);
                if (dist < best)
                {
                    best = dist;
                    target = npc;
                }
            }
            if (target == null)
                return;

            Projectile.ai[2] = 0;
            Player player = Main.player[Projectile.owner];
            if (!CometMana.TryPay(player, ModContent.GetInstance<CelestialArsenalConfig>().StarManaCost))
                return;

            Vector2 vel = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 11f;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel,
                ModContent.ProjectileType<StarfallStarProjectile>(),
                (int)(Projectile.damage * 0.7f), 1f, Projectile.owner);
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs
{
    // Bola energi Celestite Wisp. Tidak punya gambar sendiri (hanya partikel).
    // ai[0], ai[1] = posisi Wisp, ai[2] = 1 jika bola teleport (ungu)
    public class CelestiteBoltProjectile : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.None;

        private bool Teleports => Projectile.ai[2] == 1f;

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
        }

        public override bool PreDraw(ref Color lightColor) => false;

        public override void AI()
        {
            if (Teleports)
                Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.7f);
            else
                Lighting.AddLight(Projectile.Center, 0.1f, 0.5f, 0.7f);

            for (int i = 0; i < 2; i++)
            {
                int dust = Teleports ? (i == 0 ? DustID.PurpleTorch : DustID.PinkTorch)
                                     : (i == 0 ? DustID.BlueTorch : DustID.Frost);
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(4f, 4f),
                    dust, Vector2.Zero, 100, default, 1.3f);
                d.noGravity = true;
            }
        }

        // Bola ungu memindahkan player ke tempat terbuka di sekitar Wisp
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (!Teleports || target.whoAmI != Main.myPlayer)
                return;

            Vector2 origin = new Vector2(Projectile.ai[0], Projectile.ai[1]);
            for (int attempt = 0; attempt < 80; attempt++)
            {
                float radius = Main.rand.NextFloat(110f, 280f);
                Vector2 center = origin + Main.rand.NextFloat(MathHelper.TwoPi).ToRotationVector2() * radius;
                Vector2 pos = center - new Vector2(target.width, target.height) * 0.5f;

                if (!WorldGen.InWorld((int)(pos.X / 16f), (int)(pos.Y / 16f), 25))
                    continue;
                // Harus ruang kosong yang muat untuk player (bukan di dalam tanah atau lava)
                if (Collision.SolidCollision(pos, target.width, target.height) || Collision.LavaCollision(pos, target.width, target.height))
                    continue;
                // Tidak boleh lebih dari 4 blok lebih rendah dari posisi sekarang (tidak dibuang ke bawah tanah)
                if (pos.Y > target.position.Y + 64f)
                    continue;
                // Harus terlihat langsung dari Wisp (tidak menembus dinding)
                if (!Collision.CanHitLine(origin, 1, 1, center, 1, 1))
                    continue;

                for (int i = 0; i < 18; i++)
                {
                    Dust d = Dust.NewDustPerfect(target.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.4f);
                    d.noGravity = true;
                }
                target.Teleport(pos, TeleportationStyleID.RodOfDiscord);
                target.velocity = Vector2.Zero;
                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, target.whoAmI, pos.X, pos.Y,
                        TeleportationStyleID.RodOfDiscord);
                SoundEngine.PlaySound(SoundID.Item8, pos);
                return;
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, Teleports ? DustID.PurpleTorch : DustID.BlueTorch,
                    Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.2f);
                d.noGravity = true;
            }
        }
    }
}

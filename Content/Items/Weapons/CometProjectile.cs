using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Weapons
{
    public class CometProjectile : ModProjectile
    {
        // Texture: CometProjectile.png = strip vertikal 4 frame (48x26 per frame)

        // ai[0]: 0 = komet biasa, 1 = meteor BESAR (klik kanan), 2 = Meteor Burst (Comet Set)
        // ai[1]: 1 = sedang meledak
        private bool Big => Projectile.ai[0] == 1f;
        private bool Burst => Projectile.ai[0] == 2f;
        private bool Exploding => Projectile.ai[1] == 1f;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Projectile.penetrate = -1; // meledak saat kena musuh / tanah, bukan hancur biasa
            Projectile.timeLeft = 180;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.light = 0.8f;

            // Tiap musuh hanya kena sekali per projectile (langsung + ledakan tidak dobel)
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        private void SetSize(int size)
        {
            Vector2 c = Projectile.Center;
            Projectile.width = size;
            Projectile.height = size;
            Projectile.Center = c;
        }

        public override void AI()
        {
            // Inisialisasi sekali di frame pertama
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                if (Big)
                {
                    SetSize(56);
                    Projectile.scale = 2f; // kelipatan bulat agar pixel art tetap tajam
                    Projectile.timeLeft = 240;
                    Projectile.light = 1.5f;
                }
                else if (Burst)
                {
                    // Langsung meledak di sekitar player
                    SetSize(200);
                    Projectile.ai[1] = 1f;
                    Projectile.tileCollide = false;
                    Projectile.timeLeft = 3;
                }
            }

            if (Exploding)
                return;

            // Sprite sudah diputar agar kepala menghadap kanan
            Projectile.rotation = Projectile.velocity.ToRotation();

            // Animasi api: ganti frame tiap 4 tick
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Projectile.type];
            }

            // Ekor api
            int count = Big ? 3 : 1;
            for (int i = 0; i < count; i++)
            {
                if (Main.rand.NextBool(2))
                {
                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                        DustID.Torch, -Projectile.velocity.X * 0.2f, -Projectile.velocity.Y * 0.2f,
                        100, default, Big ? 2.2f : 1.4f);
                    Main.dust[d].noGravity = true;
                }
            }
            if (Main.rand.NextBool(Big ? 2 : 5))
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                    DustID.BlueTorch, 0f, 0f, 100, default, Big ? 1.8f : 1f);
                Main.dust[d].noGravity = true;
            }
        }

        // Semua komet meledak jadi area: kecil untuk komet biasa, besar untuk meteor besar
        private void Detonate()
        {
            if (Exploding)
                return;

            int size = Big ? ModContent.GetInstance<CelestialArsenalConfig>().ExplosionSize : 110;

            Projectile.ai[1] = 1f;
            Projectile.velocity = Vector2.Zero;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 3;
            SetSize(size);
            Projectile.netUpdate = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Detonate();
            return false; // jangan hancur dulu, tunggu ledakan
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, Big ? 360 : 180);
            Detonate();
        }

        // Sembunyikan sprite saat fase ledakan
        public override bool PreDraw(ref Color lightColor) => !Exploding;

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);

            // Screen shake: kuat untuk meteor besar, ringan untuk komet kecil
            CometShake.Punch(Projectile.Center, Big ? 16f : Burst ? 6f : 2.5f, 7f,
                Big ? 35 : Burst ? 20 : 10, 2000f, "CometImpact");

            int fire = Big ? 90 : Burst ? 55 : 30;
            int blue = Big ? 40 : Burst ? 25 : 12;
            float speed = Big ? 14f : Burst ? 10f : 6f;

            for (int i = 0; i < fire; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Torch,
                    Main.rand.NextVector2Circular(speed, speed), 100, default, Big ? 3f : 2f);
                d.noGravity = true;
            }
            for (int i = 0; i < blue; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch,
                    Main.rand.NextVector2Circular(speed * 0.8f, speed * 0.8f), 100, default, Big ? 2.2f : 1.5f);
                d.noGravity = true;
            }

            // Aftershock: meteor besar yang meledak menjatuhkan 6 komet susulan di sekitar kawah
            if (Big && Exploding && Projectile.owner == Main.myPlayer)
            {
                int damage = System.Math.Max(1, Projectile.damage / 4);
                for (int i = 0; i < 6; i++)
                {
                    Vector2 spawn = Projectile.Center + new Vector2(Main.rand.Next(-320, 321), -600f - Main.rand.Next(0, 160));
                    Vector2 aim = Projectile.Center + new Vector2(Main.rand.Next(-180, 181), 0f);
                    Vector2 vel = (aim - spawn).SafeNormalize(Vector2.UnitY) * 14f;
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawn, vel,
                        ModContent.ProjectileType<CometProjectile>(), damage, Projectile.knockBack * 0.5f, Projectile.owner);
                }
            }
        }
    }
}

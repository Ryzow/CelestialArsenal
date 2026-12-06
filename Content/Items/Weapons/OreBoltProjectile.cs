using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Bola cahaya kecil yang dipakai bersama oleh semua senjata ore baru.
    // ai[0] = warna (0 Dawnstone, 1 Moonsilver, 2 Auroracite, 3 Umbralite, 4 Astralite)
    // ai[1] = 1 -> mengejar musuh terdekat dengan lembut
    // Texture: OreBoltProjectile.png (16x16, putih; diwarnai lewat kode)
    public class OreBoltProjectile : ModProjectile
    {
        public static readonly Color[] Colors =
        {
            new Color(255, 190, 100),   // Dawnstone
            new Color(170, 215, 255),   // Moonsilver
            new Color(90, 255, 190),    // Auroracite
            new Color(170, 110, 255),   // Umbralite
            new Color(255, 120, 200),   // Astralite
        };

        public static readonly int[] Dusts =
        {
            DustID.GoldFlame, DustID.WhiteTorch, DustID.GreenTorch, DustID.PurpleTorch, DustID.PinkFairy
        };

        // Membuat bolt dan mengatur penetrasi / damage class dengan rapi
        public static int Spawn(IEntitySource source, Vector2 position, Vector2 velocity, int damage, float knockback,
            int owner, int colorIndex, bool homing, int penetrate = 1, DamageClass damageClass = null)
        {
            int index = Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<OreBoltProjectile>(),
                damage, knockback, owner, colorIndex, homing ? 1f : 0f);
            if (index >= 0 && index < Main.maxProjectiles)
            {
                Projectile p = Main.projectile[index];
                p.penetrate = penetrate;
                if (damageClass != null)
                    p.DamageType = damageClass;
            }
            return index;
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        private int ColorIndex => Math.Clamp((int)Projectile.ai[0], 0, Colors.Length - 1);

        public override void AI()
        {
            Color c = Colors[ColorIndex];
            Lighting.AddLight(Projectile.Center, c.ToVector3() * 0.45f);

            if (Projectile.ai[1] == 1f)
            {
                NPC target = null;
                float best = 380f;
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
                if (target != null)
                {
                    float speed = Math.Max(Projectile.velocity.Length(), 6f);
                    Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * speed;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.09f);
                }
            }

            Projectile.rotation += 0.2f;

            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, Dusts[ColorIndex],
                    -Projectile.velocity * 0.1f, 100, default, 1f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            Vector2 origin = tex.Size() / 2f;
            Color c = Colors[ColorIndex];

            Color outer = c * 0.55f;
            outer.A = 0;
            Color inner = Color.Lerp(c, Color.White, 0.6f) * 0.95f;
            inner.A = 0;

            Main.EntitySpriteDraw(tex, pos, null, outer, Projectile.rotation, origin, 1.7f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(tex, pos, null, inner, Projectile.rotation, origin, 0.85f, SpriteEffects.None, 0);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.Center);
            for (int i = 0; i < 8; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, Dusts[ColorIndex],
                    Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.2f);
                d.noGravity = true;
            }
        }
    }
}

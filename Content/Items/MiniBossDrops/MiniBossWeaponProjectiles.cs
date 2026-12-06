using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.NPCs.MiniBosses;

namespace CelestialArsenal.Content.Items.MiniBossDrops
{
    // Friendly projectiles of the mini-boss weapons. All share WBolt for drawing / dust; each one has its own behaviour.
    public abstract class WBolt : ModProjectile
    {
        protected abstract Color Tint { get; }
        protected virtual DamageClass Class => DamageClass.Melee;
        protected virtual bool Spin => false;
        protected virtual float Size => 1f;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = Class;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 90;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            Projectile.rotation = Spin ? Projectile.rotation + 0.25f : Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, Tint.ToVector3() * 0.6f);
            if (Main.rand.NextBool(3))
                MB.Puff(Projectile.Center, -Projectile.velocity * 0.1f, Tint, 1.1f);
            Behave();
        }

        protected virtual void Behave() { }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
                MB.Puff(Projectile.Center, Main.rand.NextVector2Circular(4f, 4f), Tint, 1.3f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 o = tex.Size() / 2f;
            for (int i = Projectile.oldPos.Length - 1; i >= 1; i--)
            {
                if (Projectile.oldPos[i] == Vector2.Zero) continue;
                float k = 1f - i / (float)Projectile.oldPos.Length;
                Main.EntitySpriteDraw(tex, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, null, new Color(Tint.R, Tint.G, Tint.B, 0) * (0.35f * k), Projectile.rotation, o, Size * (0.6f + 0.4f * k), SpriteEffects.None, 0);
            }
            Vector2 p = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(tex, p, null, new Color(Tint.R, Tint.G, Tint.B, 0) * 0.5f, Projectile.rotation, o, Size * 1.3f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(tex, p, null, Color.White, Projectile.rotation, o, Size, SpriteEffects.None, 0);
            return false;
        }
    }

    // Dawnforged Maul: a burning shockwave that rolls forward and pierces
    public class SolarMaulWaveProjectile : WBolt
    {
        public override string Texture => "CelestialArsenal/Content/Items/MiniBossDrops/Proj/SolarMaulWave";
        protected override Color Tint => new Color(255, 170, 50);
        protected override bool Spin => true;
        protected override float Size => 1.3f;
        public override void SetDefaults() { base.SetDefaults(); Projectile.penetrate = 4; Projectile.timeLeft = 50; Projectile.width = 28; Projectile.height = 28; }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire3, 240);
    }

    // Frostlight Glaive: shards that chill
    public class RimeShardProjectile : WBolt
    {
        public override string Texture => "CelestialArsenal/Content/Items/MiniBossDrops/Proj/RimeShard";
        protected override Color Tint => new Color(120, 205, 255);
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn2, 240);
    }

    // Nova Seeker Staff: homing star
    public class NovaSeekerProjectile : WBolt
    {
        public override string Texture => "CelestialArsenal/Content/Items/MiniBossDrops/Proj/NovaSeeker";
        protected override Color Tint => new Color(170, 120, 255);
        protected override DamageClass Class => DamageClass.Magic;
        protected override bool Spin => true;
        public override void SetDefaults() { base.SetDefaults(); Projectile.timeLeft = 150; Projectile.penetrate = 1; }
        protected override void Behave()
        {
            NPC best = null; float bd = 520f;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC n = Main.npc[i];
                if (!n.CanBeChasedBy(Projectile)) continue;
                float d = Vector2.Distance(n.Center, Projectile.Center);
                if (d < bd) { bd = d; best = n; }
            }
            if (best != null)
            {
                float sp = Math.Max(Projectile.velocity.Length(), 9f);
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (best.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * sp, 0.09f);
            }
        }
    }

    // Starfall Longbow: celestial arrow that calls down a falling star on impact
    public class StarfallArrowProjectile : WBolt
    {
        public override string Texture => "CelestialArsenal/Content/Items/MiniBossDrops/Proj/StarfallArrow";
        protected override Color Tint => new Color(90, 235, 255);
        protected override DamageClass Class => DamageClass.Ranged;
        public override void SetDefaults() { base.SetDefaults(); Projectile.penetrate = 1; Projectile.timeLeft = 200; Projectile.arrow = true; Projectile.width = 14; Projectile.height = 14; }
        protected override void Behave() => Projectile.velocity.Y += 0.03f;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            Vector2 from = target.Center + new Vector2(Main.rand.Next(-160, 160), -620f);
            Projectile.NewProjectile(Projectile.GetSource_OnHit(target), from, (target.Center - from).SafeNormalize(Vector2.UnitY) * 15f,
                ProjectileID.Starfury, (int)(Projectile.damage * 0.6f), 2f, Projectile.owner);
        }
    }

    // Umbral Fang: crescent of shadow
    public class UmbralSlashProjectile : WBolt
    {
        public override string Texture => "CelestialArsenal/Content/Items/MiniBossDrops/Proj/UmbralSlash";
        protected override Color Tint => new Color(160, 100, 240);
        protected override float Size => 1.2f;
        public override void SetDefaults() { base.SetDefaults(); Projectile.penetrate = 3; Projectile.timeLeft = 40; }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.ShadowFlame, 240);
    }
}

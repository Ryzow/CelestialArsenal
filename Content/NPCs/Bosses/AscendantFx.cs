using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    /// <summary>
    /// Small procedural drawing helpers shared by the Ascendant boss and its projectiles.
    /// Everything is drawn from the existing 64x64 radial glow texture and the 1x1 magic pixel,
    /// so no extra textures are required. All colors with alpha 0 render additively.
    /// </summary>
    public static class AscendantFx
    {
        private const string GlowPath = "CelestialArsenal/Content/NPCs/Bosses/StellarCoreGlow";
        private static Asset<Texture2D> glow;

        public static Texture2D GlowTex
        {
            get
            {
                glow ??= ModContent.Request<Texture2D>(GlowPath);
                return glow.Value;
            }
        }

        public static void Unload() => glow = null;

        /// <summary>Soft round glow. scale 1 = 64 px diameter.</summary>
        public static void Glow(Vector2 world, float scale, Color color)
        {
            Texture2D t = GlowTex;
            Main.EntitySpriteDraw(t, world - Main.screenPosition, null, color, 0f, t.Size() * 0.5f, scale, SpriteEffects.None, 0);
        }

        /// <summary>Elongated glow used as a crystal shard / light blade. rot is the long axis.</summary>
        public static void Shard(Vector2 world, float length, float width, float rot, Color color)
        {
            Texture2D t = GlowTex;
            Main.EntitySpriteDraw(t, world - Main.screenPosition, null, color, rot, t.Size() * 0.5f,
                new Vector2(Math.Max(0.01f, length) / 64f, Math.Max(0.01f, width) / 64f), SpriteEffects.None, 0);
        }

        public static void Line(Vector2 a, Vector2 b, float width, Color color)
        {
            Vector2 d = b - a;
            float len = d.Length();
            if (len < 0.5f)
                return;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, a - Main.screenPosition, new Rectangle(0, 0, 1, 1), color,
                d.ToRotation(), new Vector2(0f, 0.5f), new Vector2(len, width), SpriteEffects.None, 0);
        }

        /// <summary>Axis-aligned filled rectangle in world space.</summary>
        public static void Rect(Rectangle world, Color color)
        {
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, new Vector2(world.X, world.Y) - Main.screenPosition,
                new Rectangle(0, 0, 1, 1), color, 0f, Vector2.Zero, new Vector2(world.Width, world.Height), SpriteEffects.None, 0);
        }

        public static void Ring(Vector2 center, float radius, float thickness, Color color, int segments = 44)
        {
            if (radius < 1f)
                return;
            Vector2 prev = center + new Vector2(radius, 0f);
            for (int i = 1; i <= segments; i++)
            {
                float a = MathHelper.TwoPi * i / segments;
                Vector2 next = center + new Vector2((float)Math.Cos(a), (float)Math.Sin(a)) * radius;
                Line(prev, next, thickness, color);
                prev = next;
            }
        }
    }
}

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    // MODULAR SPRITE RIG
    // Every body part is its own PNG in Assets/ (Cape, LegL, LegR, Body, Sword, ShoulderL, ArmL, ArmR, ShoulderR, Horns, Head),
    // cut from the 68x117 front view of the reference art. Parts are positioned and rotated around joint pivots
    // (image coordinates of the reference), so each one can be animated independently.
    // The reference holds the sword on the image-left side; the whole rig is mirrored so that side always faces the target.
    //
    // Layer order (back to front): halo, cape, legs, body, sword, left pauldron, arms, right pauldron, horns, head.
    public partial class DuskbladeKnight
    {
        private enum Part { Cape, LegL, LegR, Body, Sword, ShoulderL, ArmL, ArmR, ShoulderR, Horns, Head }

        private static readonly string[] PartFiles = { "Cape", "LegL", "LegR", "Body", "Sword", "ShoulderL", "ArmL", "ArmR", "ShoulderR", "Horns", "Head" };

        // top-left of every part inside the reference image
        private static readonly Vector2[] Rest =
        {
            new Vector2(6, 73),  // Cape
            new Vector2(16, 70), // LegL
            new Vector2(34, 70), // LegR
            new Vector2(23, 27), // Body
            new Vector2(11, 69), // Sword
            new Vector2(11, 18), // ShoulderL
            new Vector2(1, 46),  // ArmL
            new Vector2(44, 46), // ArmR
            new Vector2(43, 18), // ShoulderR
            new Vector2(20, 1),  // Horns
            new Vector2(20, 12), // Head
        };

        // joint pivot of every part inside the reference image
        private static readonly Vector2[] PivotImg =
        {
            new Vector2(36, 74), // Cape: top centre
            new Vector2(27, 72), // LegL: hip
            new Vector2(41, 72), // LegR: hip
            new Vector2(35, 70), // Body: waist
            new Vector2(14, 72), // Sword: hilt
            new Vector2(23, 36), // ShoulderL
            new Vector2(19, 48), // ArmL: shoulder joint
            new Vector2(49, 48), // ArmR: shoulder joint
            new Vector2(46, 36), // ShoulderR
            new Vector2(36, 28), // Horns: neck
            new Vector2(36, 28), // Head: neck
        };

        private static readonly Vector2 Hip = new Vector2(35f, 70f);
        private static readonly Vector2 HandOffset = new Vector2(-5f, 24f);   // hand relative to the left shoulder joint

        private static Asset<Texture2D>[] partTex;
        private static Asset<Texture2D> texDashTrail, texDashLine, texAura, texCharge, texPhaseRing, texImpact;

        private static void LoadRigAssets()
        {
            if (Main.dedServ)
                return;
            partTex = new Asset<Texture2D>[PartFiles.Length];
            for (int i = 0; i < PartFiles.Length; i++)
                partTex[i] = ModContent.Request<Texture2D>(AssetPath + PartFiles[i], AssetRequestMode.AsyncLoad);
            texDashLine = ModContent.Request<Texture2D>(AssetPath + "Attacks/DuskbladeDash", AssetRequestMode.AsyncLoad);
            texDashTrail = ModContent.Request<Texture2D>(AssetPath + "Effects/DashTrail", AssetRequestMode.AsyncLoad);
            texAura = ModContent.Request<Texture2D>(AssetPath + "Effects/EclipseAura", AssetRequestMode.AsyncLoad);
            texCharge = ModContent.Request<Texture2D>(AssetPath + "Effects/ChargingEffect", AssetRequestMode.AsyncLoad);
            texPhaseRing = ModContent.Request<Texture2D>(AssetPath + "Effects/PhaseTransition", AssetRequestMode.AsyncLoad);
            texImpact = ModContent.Request<Texture2D>(AssetPath + "Effects/ImpactEffect", AssetRequestMode.AsyncLoad);
        }

        private static void UnloadRigAssets()
        {
            partTex = null;
            texDashTrail = texDashLine = texAura = texCharge = texPhaseRing = texImpact = null;
        }

        // ---------------------------------------------------------------- pose
        // All angles are in IMAGE space (the un-mirrored reference). Positive = clockwise.
        // ArmL is the sword arm: +angle raises it outwards (in front of the knight). ArmR raises with a negative angle.
        // Lean is "forward positive" and is converted when drawn.
        private struct Pose
        {
            public float Bob, Lean, Head, ShL, ShR, ArmL, ArmR, Sword, LegL, LegR;
            public float LiftL, LiftR, StepL, StepR, Cape, Glow;
        }

        private static float C01(float x) => MathHelper.Clamp(x, 0f, 1f);
        private static float Sm(float x) { x = C01(x); return x * x * (3f - 2f * x); }
        private static float L(float a, float b, float t) => MathHelper.Lerp(a, b, t);

        private Pose ComputePose()
        {
            Pose p = new Pose();
            float time = (float)Main.GameUpdateCount;
            float breathe = (float)Math.Sin(time * 0.06f);
            int a = Timer;

            // ---- idle / walk
            p.Bob = breathe * 0.8f;
            p.ArmL = 0.1f + breathe * 0.02f;
            p.ArmR = -0.1f - breathe * 0.02f;
            p.Sword = 0.12f;
            float forwardSpeed = NPC.velocity.X * Dir;
            float spd = Math.Abs(NPC.velocity.X);
            float gait = C01(spd / 3.5f);
            float s = (float)Math.Sin(walkPhase) * gait;
            float cs = (float)Math.Cos(walkPhase) * gait;
            bool air = NPC.velocity.Y != 0f;

            if (!air)
            {
                p.LegL = s * 0.40f;
                p.LegR = -s * 0.40f;
                p.StepL = s * 3f;
                p.StepR = -s * 3f;
                p.LiftL = Math.Max(0f, cs) * 4f;
                p.LiftR = Math.Max(0f, -cs) * 4f;
                p.Bob -= Math.Abs(cs) * 2.2f;
                p.ArmL += -s * 0.18f;
                p.ArmR += s * 0.18f;
            }
            else
            {
                p.LegL = 0.5f;
                p.LegR = -0.3f;
                p.LiftL = p.LiftR = 3f;
            }
            p.Lean = MathHelper.Clamp(forwardSpeed * 0.03f, -0.1f, 0.3f);
            p.Cape = -forwardSpeed * 0.015f + (float)Math.Sin(time * 0.05f) * 0.05f;
            p.Glow = Phase2 ? 0.35f : 0.1f;

            // ---- state specific
            switch (State)
            {
                case StWindup:
                    {
                        float e = Sm(a / (float)WindupLen(Attack));
                        p.Glow += 0.5f * e;
                        switch (Attack)
                        {
                            case AtkSlash:
                                p.ArmL = L(p.ArmL, 2.6f, e);
                                p.ArmR = L(p.ArmR, -0.5f, e);
                                p.Lean = L(p.Lean, -0.12f, e);
                                p.Sword = L(p.Sword, 0.5f, e);
                                p.Bob += 2f * e;
                                break;
                            case AtkDash:
                            case AtkRend:
                                p.Bob += 7f * e;                    // crouch
                                p.Lean = L(p.Lean, -0.3f, e);       // lean back
                                p.ArmL = L(p.ArmL, 1.2f, e);
                                p.ArmR = L(p.ArmR, -0.9f, e);
                                p.LegL = 0.3f * e;
                                p.LegR = -0.3f * e;
                                break;
                            case AtkBarrage:
                                p.ArmL = L(p.ArmL, 2.3f, e);
                                p.ArmR = L(p.ArmR, -2.3f, e);
                                p.Bob -= 5f * e;
                                p.Head = -0.12f * e;
                                break;
                            case AtkVoidfall:
                                p.ArmL = L(p.ArmL, 3.0f, e);
                                p.ArmR = L(p.ArmR, -1.6f, e);
                                p.Lean = L(p.Lean, -0.1f, e);
                                p.Bob += 3f * e;
                                break;
                            default:
                                p.Bob += 9f * e;
                                p.ArmL = L(p.ArmL, 0.6f, e);
                                p.ArmR = L(p.ArmR, -0.6f, e);
                                p.LegL = 0.3f * e;
                                p.LegR = -0.3f * e;
                                break;
                        }
                        break;
                    }
                case StAttack:
                    {
                        p.Glow += 0.4f;
                        switch (Attack)
                        {
                            case AtkSlash:
                                {
                                    int ph = a % 32;
                                    int swing = a / 32;
                                    float q = Sm((ph - 2) / 12f);
                                    float from = swing % 2 == 0 ? 2.6f : -0.5f;
                                    float to = swing % 2 == 0 ? -0.5f : 2.6f;
                                    p.ArmL = L(from, to, q);
                                    p.ArmR = -0.5f + q * 0.3f;
                                    p.Lean = 0.28f * (float)Math.Sin(q * Math.PI);
                                    p.Sword = L(0.5f, -0.2f, q);
                                    p.Bob += 2f * (float)Math.Sin(q * Math.PI);
                                    break;
                                }
                            case AtkDash:
                            case AtkRend:
                                if (DashActive())
                                {
                                    p.Lean = 0.55f;
                                    p.ArmL = -0.6f;
                                    p.ArmR = -1.2f;
                                    p.LegL = 0.7f;
                                    p.LegR = -0.7f;
                                    p.LiftL = p.LiftR = 2f;
                                    p.Sword = -0.3f;
                                    p.Cape = -0.5f;
                                }
                                else
                                {
                                    float q = Sm((a % 30) / 10f);
                                    p.ArmL = L(2.0f, 0.3f, q);
                                    p.Lean = 0.15f;
                                }
                                break;
                            case AtkBarrage:
                                p.ArmL = 2.3f + (float)Math.Sin(a * 0.3f) * 0.15f;
                                p.ArmR = -2.3f - (float)Math.Sin(a * 0.3f) * 0.15f;
                                p.Bob -= 4f;
                                p.Head = -0.1f;
                                p.Glow += 0.3f;
                                break;
                            case AtkVoidfall:
                                {
                                    float q = Sm(a / 12f);
                                    p.ArmL = L(3.0f, 0.2f, q);
                                    p.ArmR = L(-1.6f, -0.4f, q);
                                    p.Bob += 5f * q;
                                    p.Lean = 0.2f * q;
                                    break;
                                }
                            default: // collapse
                                if (a < 44)
                                {
                                    p.ArmL = 2.8f;
                                    p.ArmR = -2.8f;
                                    p.LegL = 0.5f;
                                    p.LegR = -0.4f;
                                    p.LiftL = p.LiftR = 4f;
                                    p.Glow += 0.3f;
                                }
                                else
                                {
                                    p.Lean = 0.4f;
                                    p.ArmL = -0.2f;
                                    p.ArmR = 0.2f;
                                    p.LegL = 0.15f;
                                    p.LegR = -0.15f;
                                }
                                break;
                        }
                        break;
                    }
                case StRecover:
                    p.Lean = 0.15f;
                    p.Bob += 3f;
                    p.ArmL = 0.5f;
                    p.ArmR = -0.3f;
                    p.Head = 0.1f;
                    break;
                case StTransition:
                    {
                        float kneel = Sm(a / 20f) * (1f - Sm((a - 120f) / 20f));
                        p.Bob += 12f * kneel;
                        p.ArmL = L(p.ArmL, 2.4f, kneel);
                        p.ArmR = L(p.ArmR, -2.4f, kneel);
                        p.Head = -0.15f * kneel;
                        p.Lean = 0f;
                        p.Glow = 0.5f + Sm(a / (float)TransitionBurst) * 1.2f;
                        p.Cape = (float)Math.Sin(time * 0.4f) * 0.12f;
                        break;
                    }
                case StDeath:
                    {
                        float e = Sm(a / 100f);
                        p.Bob += 22f * e;
                        p.Lean = 0.3f * e;
                        p.ArmL = L(p.ArmL, 0.2f, e);
                        p.ArmR = L(p.ArmR, -0.2f, e);
                        p.Head = 0.2f * e;
                        p.Glow = 0.4f + (float)Math.Sin(time * 0.6f) * 0.3f;
                        break;
                    }
            }
            return p;
        }

        private float DrawAlpha()
        {
            if (State == StIntro)
                return Sm((Timer - (IntroArrival - 8)) / 24f);
            if (State == StDeath)
                return 1f - Sm((Timer - 100f) / 40f);
            if (NPC.localAI[2] > 0f)
                return 1f - C01(NPC.localAI[2] / 90f);
            return 1f;
        }

        // ---------------------------------------------------------------- rig
        private Vector2 RigWorld(Vector2 bottom, float fx, Vector2 img) => bottom + new Vector2((img.X - 35f) * fx, img.Y - 117f + 2f);

        private static Vector2 BodyT(Vector2 img, Pose p)
        {
            Vector2 d = (img - Hip).RotatedBy(-p.Lean);
            return Hip + d + new Vector2(0f, p.Bob);
        }

        private void DrawPart(SpriteBatch sb, Part part, Vector2 pivotImg, float rotImg, Vector2 bottom, float fx, Vector2 screen, Color color)
        {
            Asset<Texture2D> asset = partTex?[(int)part];
            if (asset == null || !asset.IsLoaded)
                return;
            Texture2D tex = asset.Value;
            Vector2 origin = PivotImg[(int)part] - Rest[(int)part];
            SpriteEffects fl = SpriteEffects.None;
            if (fx < 0f)
            {
                origin.X = tex.Width - origin.X;
                fl = SpriteEffects.FlipHorizontally;
            }
            sb.Draw(tex, RigWorld(bottom, fx, pivotImg) - screen, null, color, rotImg * fx, origin, 1f, fl, 0f);
        }

        private void DrawRig(SpriteBatch sb, Vector2 bottom, Pose p, float fx, Vector2 screen, Color color, bool glowPass)
        {
            float lean = -p.Lean;     // forward lean = counter-clockwise in image space

            Vector2 armLPos = BodyT(PivotImg[(int)Part.ArmL], p);
            Vector2 armRPos = BodyT(PivotImg[(int)Part.ArmR], p);
            Vector2 handPos = BodyT(PivotImg[(int)Part.ArmL] + HandOffset.RotatedBy(p.ArmL), p);
            Vector2 legLPos = new Vector2(PivotImg[(int)Part.LegL].X + p.StepL, PivotImg[(int)Part.LegL].Y + p.Bob * 0.55f - p.LiftL);
            Vector2 legRPos = new Vector2(PivotImg[(int)Part.LegR].X + p.StepR, PivotImg[(int)Part.LegR].Y + p.Bob * 0.55f - p.LiftR);

            if (!glowPass)
                DrawPart(sb, Part.Cape, BodyT(PivotImg[(int)Part.Cape], p), p.Cape + lean * 0.5f, bottom, fx, screen, color);
            DrawPart(sb, Part.LegL, legLPos, p.LegL, bottom, fx, screen, color);
            DrawPart(sb, Part.LegR, legRPos, p.LegR, bottom, fx, screen, color);
            DrawPart(sb, Part.Body, BodyT(PivotImg[(int)Part.Body], p), lean, bottom, fx, screen, color);
            DrawPart(sb, Part.Sword, handPos, lean + p.ArmL + p.Sword, bottom, fx, screen, color);
            DrawPart(sb, Part.ShoulderL, BodyT(PivotImg[(int)Part.ShoulderL], p), lean + p.ShL, bottom, fx, screen, color);
            DrawPart(sb, Part.ArmL, armLPos, lean + p.ArmL, bottom, fx, screen, color);
            DrawPart(sb, Part.ArmR, armRPos, lean + p.ArmR, bottom, fx, screen, color);
            DrawPart(sb, Part.ShoulderR, BodyT(PivotImg[(int)Part.ShoulderR], p), lean + p.ShR, bottom, fx, screen, color);
            DrawPart(sb, Part.Horns, BodyT(PivotImg[(int)Part.Horns], p), lean + p.Head, bottom, fx, screen, color);
            DrawPart(sb, Part.Head, BodyT(PivotImg[(int)Part.Head], p), lean + p.Head, bottom, fx, screen, color);
        }

        private static void DrawFx(SpriteBatch sb, Asset<Texture2D> asset, Vector2 pos, Color color, float rot, float scale)
        {
            if (asset == null || !asset.IsLoaded)
                return;
            Texture2D tex = asset.Value;
            sb.Draw(tex, pos, null, color, rot, tex.Size() / 2f, scale, SpriteEffects.None, 0f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (partTex == null)
                return false;

            Pose p = ComputePose();
            float alpha = DrawAlpha();
            if (alpha <= 0.01f)
                return false;

            float fx = Dir > 0 ? -1f : 1f;
            Vector2 bottom = NPC.Bottom;
            if (State == StTransition)
                bottom += new Vector2((float)Math.Sin(Main.GameUpdateCount * 0.9f) * 1.2f, 0f);

            Color light = Lighting.GetColor((int)(NPC.Center.X / 16f), (int)(NPC.Center.Y / 16f));
            Color col = Color.Lerp(light, Color.White, 0.5f) * alpha;
            float pulse = 0.75f + 0.25f * (float)Math.Sin(Main.GameUpdateCount * 0.1f);
            float time = (float)Main.GameUpdateCount;

            // ---- Eclipse Aura: the broken halo behind the helmet (stronger and larger in phase 2)
            Vector2 haloPos = RigWorld(bottom, fx, BodyT(new Vector2(36f, 16f), p)) - screenPos;
            float haloScale = Phase2 ? 1.35f : 1f;
            DrawFx(spriteBatch, texAura, haloPos, new Color(200, 110, 255, 0) * ((Phase2 ? 0.8f : 0.5f) * alpha * pulse), time * 0.012f, haloScale);
            DrawFx(spriteBatch, texAura, haloPos, new Color(120, 60, 200, 0) * (0.35f * alpha), -time * 0.008f, haloScale * 1.15f);

            // ---- dash afterimages
            if (DashActive())
            {
                for (int i = 1; i < NPC.oldPos.Length; i += 2)
                {
                    if (NPC.oldPos[i] == Vector2.Zero)
                        continue;
                    Vector2 ob = NPC.oldPos[i] + new Vector2(NPC.width / 2f, NPC.height);
                    float k = 1f - i / (float)NPC.oldPos.Length;
                    DrawRig(spriteBatch, ob, p, fx, screenPos, new Color(150, 80, 230, 0) * (0.35f * k * alpha), true);
                }
                Vector2 trailPos = RigWorld(bottom, fx, new Vector2(35f, 70f)) - screenPos - new Vector2(dashDir * 60f, 0f);
                DrawFx(spriteBatch, texDashTrail, trailPos, new Color(190, 110, 255, 0) * (0.5f * alpha), dashDir > 0 ? 0f : MathHelper.Pi, 2.2f);
            }

            // ---- body
            DrawRig(spriteBatch, bottom, p, fx, screenPos, col, false);

            // ---- glowing cracks (phase 2, attacks, transition)
            if (p.Glow > 0.02f)
                DrawRig(spriteBatch, bottom, p, fx, screenPos, new Color(190, 70, 255, 0) * (C01(p.Glow) * 0.4f * pulse * alpha), true);

            DrawTelegraphs(spriteBatch, screenPos, p, bottom, fx, alpha);
            return false;
        }

        // Charging orbs, the dash line and the phase ring: all additive, all cheap.
        private void DrawTelegraphs(SpriteBatch sb, Vector2 screen, Pose p, Vector2 bottom, float fx, float alpha)
        {
            float time = (float)Main.GameUpdateCount;

            if (State == StWindup)
            {
                float w = WindupLen(Attack);
                float e = Sm(Timer / w);
                Vector2 head = RigWorld(bottom, fx, BodyT(new Vector2(36f, 0f), p)) - screen;
                Vector2 hand = RigWorld(bottom, fx, BodyT(PivotImg[(int)Part.ArmL] + HandOffset.RotatedBy(p.ArmL), p)) - screen;

                if (Attack == AtkBarrage || Attack == AtkVoidfall || Attack == AtkCollapse)
                    DrawFx(sb, texCharge, head + new Vector2(0f, -18f), new Color(255, 255, 255, 0) * (0.9f * e * alpha), time * 0.15f, 0.4f + 1.1f * e);
                if (Attack == AtkSlash)
                    DrawFx(sb, texCharge, hand + new Vector2(0f, -26f), new Color(255, 255, 255, 0) * (0.9f * e * alpha), time * 0.2f, 0.3f + 0.7f * e);

                if ((Attack == AtkDash || Attack == AtkRend) && texDashLine != null && texDashLine.IsLoaded)
                {
                    // telegraph line along the ground in the (locked) dash direction
                    int dir = aim.X > NPC.Center.X ? 1 : -1;
                    float len = MathHelper.Clamp(Math.Abs(aim.X - NPC.Center.X) + 160f, 320f, 760f);
                    Texture2D tex = texDashLine.Value;
                    Vector2 start = NPC.Bottom + new Vector2(0f, -40f) - screen;
                    float blink = (Timer > w - 10) ? 1f : 0.5f + 0.4f * (float)Math.Sin(time * 0.5f);
                    sb.Draw(tex, start, null, new Color(255, 170, 255, 0) * (0.6f * e * blink * alpha), dir > 0 ? 0f : MathHelper.Pi,
                        new Vector2(0f, tex.Height / 2f), new Vector2(len / tex.Width, 1.6f), SpriteEffects.None, 0f);
                }
            }

            // Phase ring: expands from the knight at the moment of the burst
            if (State == StTransition && Timer >= TransitionBurst)
            {
                float k = (Timer - TransitionBurst) / (float)(TransitionLength - TransitionBurst);
                Vector2 c = NPC.Center - screen;
                DrawFx(sb, texPhaseRing, c, new Color(220, 140, 255, 0) * ((1f - k) * 0.95f), k * 1.5f, 0.3f + k * 5f);
                DrawFx(sb, texImpact, c, new Color(255, 255, 255, 0) * ((1f - k) * (1f - k)), 0f, 1f + k * 4f);
            }
            // Eclipse flash on intro arrival
            if (State == StIntro && Timer >= IntroArrival && Timer < IntroArrival + 30)
            {
                float k = (Timer - IntroArrival) / 30f;
                DrawFx(sb, texImpact, NPC.Center - screen, new Color(255, 200, 255, 0) * (1f - k), 0f, 1.5f + k * 4f);
            }
        }

        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Lighting.AddLight(NPC.Center, 0.45f, 0.18f, 0.6f);
        }
    }
}

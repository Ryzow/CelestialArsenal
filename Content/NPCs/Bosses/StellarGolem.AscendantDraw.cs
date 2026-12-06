using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    // =====================================================================================
    //  Humanoid Ascendant - rendering.
    //
    //  The humanoid has its OWN modular rig; the Colossal 8-part rig is never reused for it.
    //  Every part has an explicit frame size + pivot (HSize / HPivot below). If a texture named
    //  Content/NPCs/Bosses/Ascendant/AscendantPart_<Name>.png exists it is drawn (scaled to the
    //  explicit frame size, so a slightly different canvas will not break the layout);
    //  if it does not exist the part is drawn procedurally. None of these textures is a spritesheet.
    // =====================================================================================
    public abstract partial class StellarGolemBase
    {
        private const string HTexPath = "CelestialArsenal/Content/NPCs/Bosses/Ascendant/AscendantPart_";

        private const int HpHead = 0, HpTorso = 1, HpArmL = 2, HpArmR = 3, HpShL = 4, HpShR = 5,
                          HpLegL = 6, HpLegR = 7, HpCrown = 8, HpFrag = 9, HpSword = 10, HpWaist = 11, HpCore = 12;

        private static readonly string[] HNames =
        {
            "Head", "Torso", "ArmL", "ArmR", "ShoulderL", "ShoulderR", "LegL", "LegR", "Crown", "Fragment", "Sword", "Waist", "Core"
        };

        // Explicit single-image frame sizes (pixels).
        private static readonly Vector2[] HSize =
        {
            new Vector2(34, 30), new Vector2(30, 34), new Vector2(21, 45), new Vector2(20, 45),
            new Vector2(22, 21), new Vector2(24, 20), new Vector2(16, 43), new Vector2(16, 44),
            new Vector2(60, 34), new Vector2(11, 20), new Vector2(28, 94), new Vector2(17, 11), new Vector2(30, 30)
        };

        // Pivot (joint) inside each frame. Head: neck. Torso: hip. Arms: shoulder. Legs: hip. Crown: base. Sword: hilt.
        private static readonly Vector2[] HPivot =
        {
            new Vector2(17, 27), new Vector2(15, 32), new Vector2(11, 5), new Vector2(10, 5),
            new Vector2(11, 10), new Vector2(12, 10), new Vector2(8, 3), new Vector2(8, 3),
            new Vector2(30, 32), new Vector2(5, 10), new Vector2(14, 90), new Vector2(8, 5), new Vector2(15, 15)
        };

        // Three optional variants per part: base (blue-white), _P2 (violet, Phase 2), _Rage (orange-red, Daybreak enrage).
        private static Asset<Texture2D>[] hTex;
        private static Asset<Texture2D>[] hTexP2;
        private static Asset<Texture2D>[] hTexRage;

        private static void LoadHumanoidTextures()
        {
            if (hTex != null)
                return;
            hTex = new Asset<Texture2D>[HNames.Length];
            hTexP2 = new Asset<Texture2D>[HNames.Length];
            hTexRage = new Asset<Texture2D>[HNames.Length];
            for (int i = 0; i < HNames.Length; i++)
            {
                if (ModContent.RequestIfExists<Texture2D>(HTexPath + HNames[i], out Asset<Texture2D> a, AssetRequestMode.ImmediateLoad))
                    hTex[i] = a;
                if (ModContent.RequestIfExists<Texture2D>(HTexPath + HNames[i] + "_P2", out Asset<Texture2D> b, AssetRequestMode.ImmediateLoad))
                    hTexP2[i] = b;
                if (ModContent.RequestIfExists<Texture2D>(HTexPath + HNames[i] + "_Rage", out Asset<Texture2D> c, AssetRequestMode.ImmediateLoad))
                    hTexRage[i] = c;
            }

            // Crystal wings (right wing; the left one is mirrored): base, _P2 and _Rage variants.
            hWing = new Asset<Texture2D>[3];
            string[] suffix = { "", "_P2", "_Rage" };
            for (int i = 0; i < 3; i++)
            {
                if (ModContent.RequestIfExists<Texture2D>(HTexPath + "Wing" + suffix[i], out Asset<Texture2D> w, AssetRequestMode.ImmediateLoad))
                    hWing[i] = w;
            }
        }

        private static Asset<Texture2D>[] hWing;
        private float hFly;                      // smoothed 0..1 flight blend (wings unfold / fold)
        // Root of the wing inside AscendantPart_Wing.png (the point that sits on the shoulder blade).
        private static readonly Vector2 WingPivot = new Vector2(6f, 60f);

        private void DrawWingTex(Asset<Texture2D> asset, Vector2 root, float rot, Color col, Vector2 scale, bool mirror)
        {
            if (asset == null)
                return;
            Texture2D tex = asset.Value;
            Vector2 pivot = WingPivot;
            SpriteEffects fl = SpriteEffects.None;
            if (mirror)
            {
                fl = SpriteEffects.FlipHorizontally;
                pivot.X = tex.Width - pivot.X;
            }
            Main.EntitySpriteDraw(tex, root - Main.screenPosition, null, col, rot, pivot, scale, fl, 0);
        }

        private void DrawWings(Vector2 rootL, Vector2 rootR, float lean, float alpha, HPal pal, Color light)
        {
            if (hFly < 0.02f || hWing == null || hWing[0] == null)
                return;

            float t = visualTime;
            float speed = NPC.velocity.Length();
            float rate = 0.24f + Math.Min(speed / 14f, 1f) * 0.12f;
            float flap = (float)Math.Sin(t * rate);            // -1 down-stroke .. 1 up-stroke
            float up = flap * 0.5f + 0.5f;                     //  0 .. 1
            float open = EaseOut(C01(hFly));

            // Folded (rotated down and in) -> open; then the flapping range: +0.35 (down) .. -0.6 (up).
            float rot = MathHelper.Lerp(1.1f, 0.35f - 0.95f * up, open);
            Vector2 scale = new Vector2(hW * (0.35f + 0.65f * open), (0.8f + 0.2f * open) * (1f - 0.1f * Math.Abs(flap)));
            float a = alpha * C01(hFly * 1.6f);

            Asset<Texture2D> baseTex = hWing[hP2 ? 1 : 0] ?? hWing[0];
            Color col = light * a;
            Color glowCol = new Color(pal.Glow.R, pal.Glow.G, pal.Glow.B, 0) * (0.28f * a);

            for (int side = 0; side < 2; side++)
            {
                bool left = side == 0;
                Vector2 root = left ? rootL : rootR;
                float r = (left ? -rot : rot) + lean;
                DrawWingTex(baseTex, root, r, col, scale, left);
                if (hRage > 0.02f)
                    DrawWingTex(hWing[2], root, r, col * (C01(hRage * 1.5f) * 0.9f), scale, left);
                DrawWingTex(baseTex, root, r, glowCol, scale * 1.04f, left);   // additive halo
            }
        }

        private bool hP2;
        private float hRage;

        private static bool HasHTex(int part) => hTex != null && hTex[part] != null;

        private static Asset<Texture2D> GetHTex(int part, int variant)
        {
            if (variant == 1)
                return hTexP2[part] ?? hTex[part];
            if (variant == 2)
                return hTexRage[part];
            return hTex[part];
        }

        private void DrawOneHTex(Asset<Texture2D> asset, int part, Vector2 pos, float rot, Color col, float sx, float sy, bool mirror)
        {
            if (asset == null)
                return;
            Texture2D tex = asset.Value;
            Vector2 expected = HSize[part];
            Vector2 scale = new Vector2(expected.X / tex.Width * sx, expected.Y / tex.Height * sy);
            Vector2 pivot = new Vector2(HPivot[part].X / expected.X * tex.Width, HPivot[part].Y / expected.Y * tex.Height);
            SpriteEffects fl = SpriteEffects.None;
            if (mirror)
            {
                fl = SpriteEffects.FlipHorizontally;
                pivot.X = tex.Width - pivot.X;
            }
            Main.EntitySpriteDraw(tex, pos - Main.screenPosition, null, col, rot, pivot, scale, fl, 0);
        }

        // Base art (blue-white, or violet in Phase 2) with the orange-red enrage art cross-faded on top.
        private void DrawHTexLayers(int part, Vector2 pos, float rot, Color col, float sx, float sy, bool mirror)
        {
            DrawOneHTex(GetHTex(part, hP2 ? 1 : 0), part, pos, rot, col, sx, sy, mirror);
            if (hRage > 0.02f)
                DrawOneHTex(GetHTex(part, 2), part, pos, rot, col * (C01(hRage * 1.5f) * 0.9f), sx, sy, mirror);
        }

        // ---- rig geometry (local space: x lateral, y up is negative, origin = feet center) ----
        private const float HipY = -44f;
        private const float NeckY = -78f;
        private const float ShoulderY = -70f;
        private const float ShoulderX = 14f;
        private const float ArmLen = 44f;

        // ---- per-draw state ----
        private float hFx = 1f;      // smoothed facing in [-1, 1]; the body squashes through 0 when turning
        private int hSdir = 1;
        private float hW = 1f;
        private float fragAngle;

        private struct HPose
        {
            public float Lean, Bob, HeadRot, AF, AB, LegF, LegB;
            public float StepF, StepB, LiftF, LiftB;   // foot slide / lift in pixels (walk cycle)
            public float Fly;                          // 1 while airborne: wings out
            public float SwordLen, Glow, CrownBreak, FragSpeed, FragRadius, FragAlpha, Converge, Alpha;
            public Vector2 Shake;
        }

        private struct HPal
        {
            public Color Armor, Dark, Edge, Glow, Core, Crystal, Accent;
        }

        private struct PartFx
        {
            public Vector2 Offset;
            public float Rot, Alpha, Scale;
        }

        private static float C01(float x) => MathHelper.Clamp(x, 0f, 1f);

        // ================================================================ palette
        private static HPal GetPal(bool p2, float enrage)
        {
            HPal pal;
            if (p2)
            {
                pal.Armor = new Color(78, 62, 132);
                pal.Dark = new Color(44, 34, 86);
                pal.Edge = new Color(178, 150, 240);
                pal.Glow = new Color(150, 115, 255);
                pal.Core = new Color(240, 232, 255);
                pal.Crystal = new Color(180, 155, 255);
            }
            else
            {
                pal.Armor = new Color(126, 158, 208);
                pal.Dark = new Color(66, 86, 130);
                pal.Edge = new Color(214, 238, 255);
                pal.Glow = new Color(70, 200, 255);
                pal.Core = new Color(236, 252, 255);
                pal.Crystal = new Color(150, 218, 255);
            }
            pal.Accent = new Color(255, 112, 58);

            // Daybreak enrage: blue-white stays (and gets brighter in the core), orange-red accents creep in.
            float e = C01(enrage * 1.1f);
            pal.Glow = Color.Lerp(pal.Glow, new Color(255, 150, 90), e * 0.55f);
            pal.Crystal = Color.Lerp(pal.Crystal, pal.Accent, e * 0.5f);
            pal.Edge = Color.Lerp(pal.Edge, new Color(255, 210, 175), e * 0.35f);
            pal.Armor = Color.Lerp(pal.Armor, new Color(150, 96, 90), e * 0.18f);
            return pal;
        }

        // ================================================================ pose / animation
        private HPose ComputeHPose()
        {
            HPose p = default;
            float t = visualTime;
            float breathe = (float)Math.Sin(t * 0.07f);
            float enr = DaybreakLevel;
            int F = NPC.direction >= 0 ? 1 : -1;

            p.Bob = -4f + breathe * 2f;
            p.AF = 0.16f + breathe * 0.03f;
            p.AB = 0.16f - breathe * 0.03f;
            p.Glow = 0.8f + 0.12f * breathe;
            p.Alpha = 1f;
            p.FragSpeed = 1f;
            p.FragRadius = 1f;
            p.FragAlpha = 1f;
            p.CrownBreak = Phase2 ? 0.5f : 0f;

            if (Form == FormTransforming)
            {
                int tt = formTimer;
                float settle = C01((tt - XAssemble) / 60f);
                p.Glow = 1.6f + 2f * C01((tt - XAssemble) / 90f);
                p.FragAlpha = C01((tt - XBreak) / 20f);
                p.FragRadius = MathHelper.Lerp(2.3f, 1f, EaseOut(settle));
                p.FragSpeed = 3.2f - 2.2f * settle;
                p.AF = p.AB = 0.4f + 0.6f * settle;
                p.CrownBreak = 0f;
                return p;
            }

            if (State == StateTransition)
            {
                // Phase 2 ignition ("Ascendant Overdrive")
                float e = EaseOut(C01(Timer / 30f));
                p.AF = p.AB = 1.3f * e;
                p.HeadRot = -0.25f * e;
                p.Glow = 1.5f + 1.2f * (float)Math.Sin(Timer * 0.45f);
                p.Shake = new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1f, 1f)) * 2.2f;
                p.FragSpeed = 3f;
                p.CrownBreak = C01(Timer / 110f) * 0.5f;
            }
            else if (State == StateWalk)
            {
                int c = hTimer;
                switch (hState)
                {
                    case HumanoidState.Stalk:
                        {
                            float speed = Math.Abs(NPC.velocity.X);
                            if (flyMode)
                            {
                                // ---- FLIGHT CYCLE ----
                                // Hovering bob, body tilted into the motion, legs hanging loose and drifting with each wing beat,
                                // arms slightly open for balance. The wings themselves are drawn in DrawWings.
                                float beat = (float)Math.Sin(t * 0.3f);
                                p.Bob = -13f + (float)Math.Sin(t * 0.11f) * 3f + beat * 1.2f;
                                p.Lean = MathHelper.Clamp(NPC.velocity.X * 0.04f, -0.45f, 0.45f);
                                p.HeadRot = MathHelper.Clamp(NPC.velocity.X * 0.012f, -0.2f, 0.2f) - 0.04f;
                                p.LegF = 0.14f + 0.08f * beat;
                                p.LegB = -0.14f - 0.08f * beat;
                                p.LiftF = 2f + 1.5f * beat;
                                p.LiftB = 2f - 1.5f * beat;
                                p.AF = 0.55f + 0.14f * beat;
                                p.AB = 0.55f - 0.14f * beat;
                                p.FragSpeed = 1.5f;
                                p.Glow += 0.2f;
                                break;
                            }

                            // ---- WALK CYCLE ----
                            // Legs swing and lift in turn, the body bobs twice per cycle and leans into the run,
                            // arms swing against the legs.
                            bool air = !Grounded && Math.Abs(NPC.velocity.Y) > 0.8f;
                            float gait = C01(speed / 5f);
                            if (speed > 0.15f)
                                walkPhase += speed * 0.075f;
                            float s = (float)Math.Sin(walkPhase) * gait;
                            float cs = (float)Math.Cos(walkPhase) * gait;
                            p.LegF = s * 0.42f;
                            p.LegB = -s * 0.42f;
                            p.StepF = s * 3f;
                            p.StepB = -s * 3f;
                            p.LiftF = Math.Max(0f, cs) * 4f;
                            p.LiftB = Math.Max(0f, -cs) * 4f;
                            p.Bob -= Math.Abs(cs) * 2.4f;
                            p.AF = 0.22f + s * 0.32f;
                            p.AB = 0.22f - s * 0.32f;
                            p.Lean = MathHelper.Clamp(NPC.velocity.X * 0.028f, -0.3f, 0.3f);
                            p.HeadRot = NPC.velocity.X * 0.008f + s * 0.02f;
                            if (air)
                            {
                                p.LegF = 0.6f;
                                p.LegB = -0.35f;
                                p.StepF = p.StepB = 0f;
                                p.LiftF = p.LiftB = 0f;
                                p.AF = p.AB = 1.15f;
                                p.Bob -= 3f;
                            }
                            break;
                        }
                    case HumanoidState.Blink:
                        p.Alpha = c < 8 ? 1f - c / 8f : C01((c - 8) / 8f);
                        p.Glow = 2.2f;
                        p.AF = p.AB = 0.8f;
                        break;

                    case HumanoidState.Judgment:
                        {
                            int windup = JudgmentWindup();
                            if (c <= windup)
                            {
                                float e = EaseOut(C01(c / (float)windup));
                                p.AF = MathHelper.Lerp(0.3f, 2.85f, e);       // sword arm raised overhead
                                p.AB = 0.9f * e;
                                p.SwordLen = 84f * e;
                                p.Lean = -F * 0.16f * e;
                                p.Glow = 1f + 1.3f * e;
                                p.LegF = 0.25f * e;
                                p.LegB = -0.25f * e;
                            }
                            else if (c <= windup + JudgmentDashTicks)
                            {
                                float e = (c - windup) / (float)JudgmentDashTicks;
                                p.AF = MathHelper.Lerp(2.85f, 0.45f, EaseOut(e)); // cut down through the target
                                p.AB = -0.3f;
                                p.SwordLen = 92f;
                                p.Lean = F * 0.35f;
                                p.Glow = 2.1f;
                                p.LegF = 0.7f;
                                p.LegB = -0.7f;
                            }
                            else
                            {
                                float e = C01((c - windup - JudgmentDashTicks) / (float)JudgmentRecover);
                                p.AF = MathHelper.Lerp(0.45f, 0.2f, e);
                                p.SwordLen = 92f * (1f - e);
                                p.Lean = F * 0.2f * (1f - e);
                                p.Glow = 1.6f * (1f - e) + 0.8f;
                            }
                            break;
                        }
                    case HumanoidState.Starfall:
                        switch (hSub)
                        {
                            case 0:
                                p.Alpha = 1f - C01(c / 14f);
                                p.Glow = 2.4f;
                                p.AF = p.AB = 1f;
                                break;
                            case 1:
                                p.Alpha = C01(c / 8f);
                                p.AF = 2.9f;
                                p.AB = 2.4f;
                                p.SwordLen = 84f;
                                p.Glow = 1.7f;
                                p.LegF = 0.3f;
                                p.LegB = -0.3f;
                                break;
                            case 2:
                                p.AF = 0.05f;      // sword points straight down
                                p.AB = 2.7f;
                                p.SwordLen = 98f;
                                p.LegF = 0.5f;
                                p.LegB = -0.5f;
                                p.Glow = 2.3f;
                                break;
                            default:
                                {
                                    float e = C01(c / 18f);
                                    p.Bob += 5f * (1f - e);
                                    p.AF = 0.5f;
                                    p.SwordLen = 80f * (1f - e);
                                    p.Glow = 1.2f;
                                    break;
                                }
                        }
                        break;

                    case HumanoidState.Dominion:
                        p.AF = p.AB = 1.45f + 0.1f * (float)Math.Sin(t * 0.12f);
                        p.Glow = 1.4f;
                        p.FragSpeed = 2.4f;
                        p.HeadRot = -0.1f;
                        p.Bob -= 6f;
                        p.LegF = 0.12f;
                        p.LegB = -0.12f;
                        break;

                    case HumanoidState.Supernova:
                        {
                            int charge = SupernovaCharge();
                            int boom = SupernovaRise + charge;
                            float ch = C01((c - SupernovaRise) / (float)charge);
                            p.AF = p.AB = MathHelper.Lerp(0.6f, 1.75f, ch);
                            p.Bob -= 8f;
                            if (c < boom)
                            {
                                p.Glow = 1.2f + 3.2f * ch;
                                p.Shake = new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1f, 1f)) * ch * 2.4f;
                                p.Converge = ch;
                            }
                            else
                            {
                                p.Glow = 3.4f * (1f - C01((c - boom) / 30f)) + 1f;
                                p.FragRadius = 1.8f;
                            }
                            p.FragSpeed = 2f + ch * 2f;
                            break;
                        }
                    case HumanoidState.Eternity:
                        {
                            int tele = EternityTelegraph();
                            int fireTick = EternitySpawnTick + tele;
                            float e = C01((c - EternitySpawnTick) / 30f);
                            p.AF = MathHelper.Lerp(0.2f, 3.05f, EaseOut(e));
                            p.AB = 1.2f * e;
                            p.SwordLen = 150f * e;
                            p.Lean = -F * 0.18f * e;
                            p.Bob -= 8f * e;
                            p.Glow = 1.4f + 1.8f * e;
                            p.FragSpeed = 2f + 2f * e;
                            if (c >= fireTick)
                            {
                                float k = C01((c - fireTick) / 8f);
                                p.AF = MathHelper.Lerp(3.05f, 0.4f, k);
                                p.Lean = F * 0.25f * k;
                                p.SwordLen = 150f * (1f - C01((c - fireTick) / 24f));
                            }
                            break;
                        }
                    case HumanoidState.Backstep:
                        p.AF = 1.2f;
                        p.AB = 0.7f;
                        p.LegF = 0.6f;
                        p.LegB = -0.5f;
                        p.Lean = NPC.velocity.X * 0.03f;
                        p.Glow = 1.5f;
                        break;

                    case HumanoidState.Eruption:
                        if (c < EruptWind)
                        {
                            float e = EaseOut(C01(c / (float)EruptWind));
                            p.AF = MathHelper.Lerp(0.3f, 3.0f, e);
                            p.AB = 1.1f * e;
                            p.SwordLen = 88f * e;
                            p.Lean = -F * 0.14f * e;
                            p.Glow = 1f + 1.4f * e;
                        }
                        else
                        {
                            float e = C01((c - EruptWind) / 28f);
                            p.AF = MathHelper.Lerp(0.05f, 0.4f, e);   // blade driven into the ground
                            p.AB = 1.4f * (1f - e);
                            p.SwordLen = 98f * (1f - e * 0.7f);
                            p.Lean = F * 0.3f * (1f - e);
                            p.Bob += 4f * (1f - e);
                            p.Glow = 2.2f * (1f - e) + 1f;
                        }
                        break;

                    case HumanoidState.Barrage:
                        p.AF = p.AB = 2.3f + 0.12f * (float)Math.Sin(t * 0.2f);
                        p.Glow = 1.9f;
                        p.FragSpeed = 2.8f;
                        p.HeadRot = -0.12f;
                        p.Bob -= 6f;
                        p.LegF = 0.15f;
                        p.LegB = -0.15f;
                        break;

                    case HumanoidState.Whirlwind:
                        {
                            float spin = (float)Math.Sin(t * 0.5f);
                            p.AF = 1.7f + spin * 1.2f;
                            p.AB = 1.7f - spin * 1.2f;
                            p.SwordLen = 82f;
                            p.Lean = spin * 0.22f;
                            p.Glow = 1.9f;
                            p.FragSpeed = 3.4f;
                            p.LegF = spin * 0.5f;
                            p.LegB = -spin * 0.5f;
                            break;
                        }

                    case HumanoidState.RiftDash:
                        switch (hSub)
                        {
                            case 0:
                                p.Alpha = 1f - C01(c / 12f);
                                p.Glow = 2.4f;
                                p.AF = p.AB = 1f;
                                break;
                            case 1:
                                p.Alpha = C01(c / 6f);
                                p.AF = 2.9f;
                                p.AB = 1.4f;
                                p.SwordLen = 84f;
                                p.Lean = -F * 0.2f;
                                p.Glow = 1.8f;
                                p.LegF = 0.4f;
                                p.LegB = -0.4f;
                                break;
                            case 2:
                                p.AF = 0.45f;
                                p.AB = -0.4f;
                                p.SwordLen = 94f;
                                p.Lean = F * 0.42f;
                                p.LegF = 0.8f;
                                p.LegB = -0.8f;
                                p.Glow = 2.3f;
                                break;
                            default:
                                {
                                    float e = C01(c / 18f);
                                    p.AF = 0.4f;
                                    p.SwordLen = 80f * (1f - e);
                                    p.Lean = F * 0.2f * (1f - e);
                                    p.Glow = 1.2f;
                                    break;
                                }
                        }
                        break;

                    case HumanoidState.Withdraw:
                        p.AF = p.AB = 0.8f;
                        p.Glow = 1.6f + 0.5f * (float)Math.Sin(t * 0.3f);
                        p.FragSpeed = 2.2f;
                        break;
                }
            }

            if (State == StateDying)
                p.Glow = 1f + 2.5f * C01(Timer / 150f);

            p.Fly = flyMode && State != StateDying && State != StateDespawn && Form == FormHumanoid ? 1f : 0f;

            if (hurtTimer > 0)
                p.Lean -= F * 0.06f * hurtTimer / 8f;

            // Phase 2 and Daybreak enrage escalate the same rig instead of using a different one.
            p.Glow += (Phase2 ? 0.5f + 0.2f * (float)Math.Sin(t * 0.37f) : 0f) + enr * 1.2f;
            p.FragSpeed *= (Phase2 ? 1.45f : 1f) * (1f + enr * 1.3f);
            p.FragRadius *= Phase2 ? 1.12f : 1f;
            p.CrownBreak = Math.Min(1.2f, Math.Max(p.CrownBreak, (Phase2 ? 0.5f : 0f)) + enr * 0.7f);
            return p;
        }

        // ================================================================ part effects (assembly / death / despawn / withdraw)
        private static readonly int[] AssembleStart = { 304, 250, 270, 266, 278, 282, 256, 260, 296, 0, 0, 252, 300 };

        private static readonly Vector2[] HShatterVel =
        {
            new Vector2(0.1f, -3.4f), new Vector2(0f, -2.0f), new Vector2(-2.4f, -1.8f), new Vector2(2.5f, -1.9f),
            new Vector2(-1.8f, -2.8f), new Vector2(1.9f, -2.9f), new Vector2(-0.7f, -1.0f), new Vector2(0.8f, -1.1f),
            new Vector2(0f, -4f), new Vector2(0f, 0f), new Vector2(1.2f, -2.2f), new Vector2(0f, -1.2f), new Vector2(0f, 0f)
        };

        private static readonly float[] HShatterSpin =
        {
            0.05f, 0.01f, -0.06f, 0.06f, -0.04f, 0.04f, -0.03f, 0.03f, 0.07f, 0f, 0.05f, 0.02f, 0f
        };

        private PartFx GetPartFx(int part, Vector2 anchor)
        {
            PartFx fx = new PartFx { Alpha = 1f, Scale = 1f };

            if (Form == FormTransforming)
            {
                int s = AssembleStart[part];
                int dur = part == HpHead ? 34 : 38;
                float e = C01((formTimer - s) / (float)dur);
                if (e <= 0f)
                {
                    fx.Alpha = 0f;
                    return fx;
                }
                float k = EaseOut(e);
                float a = formTimer * 0.14f + part * 0.9f;
                float rad = MathHelper.Lerp(110f, 60f, C01((formTimer - XOrbit) / 80f));
                Vector2 orbit = HumanoidCore(NPC) + new Vector2((float)Math.Cos(a) * rad, (float)Math.Sin(a) * rad * 0.8f);
                fx.Offset = (orbit - anchor) * (1f - k);
                fx.Rot = (1f - k) * (part % 2 == 0 ? 1f : -1f) * 2.6f;
                fx.Alpha = k;
                fx.Scale = MathHelper.Lerp(0.5f, 1f, k);
                return fx;
            }

            if (State == StateDying)
            {
                float t = Timer;
                fx.Offset = HShatterVel[part] * t * 0.55f + new Vector2(0f, 0.012f * t * t);
                fx.Rot = HShatterSpin[part] * t;
                fx.Alpha = C01(1f - (t - 100f) / 50f);
                return fx;
            }

            if (State == StateDespawn)
            {
                float t = C01(Timer / 60f);
                fx.Offset = (HumanoidCore(NPC) - anchor) * EaseOut(t) + new Vector2((float)Math.Sin(Timer * 0.22f + part) * (1f - t) * 4f, 0f);
                fx.Alpha = 1f - t;
                fx.Scale = MathHelper.Lerp(1f, 0.15f, t);
                fx.Rot = (part % 2 == 0 ? 1f : -1f) * t * 1.8f;
                return fx;
            }

            if (State == StateWalk && hState == HumanoidState.Withdraw)
            {
                float e = EaseOut(C01((hTimer - 70) / 80f));
                Vector2 rift = NPC.Center + new Vector2(NPC.direction * 34f, -4f);
                fx.Offset = (rift - anchor) * e * 0.92f;
                fx.Alpha = 1f - e;
                fx.Scale = MathHelper.Lerp(1f, 0.3f, e);
            }
            return fx;
        }

        // ================================================================ draw entry points
        private void DrawHumanoid(Vector2 screenPos, Color drawColor)
        {
            LoadTextures();
            LoadHumanoidTextures();

            HPose p = ComputeHPose();
            bool p2 = Phase2 || (State == StateTransition && Timer > 55f);
            float enr = DaybreakLevel;
            HPal pal = GetPal(p2, enr);
            hP2 = p2;
            hRage = enr;

            hFx = drawFacing == 0f ? (NPC.direction == 0 ? 1f : NPC.direction) : drawFacing;
            hSdir = hFx >= 0f ? 1 : -1;
            hW = Math.Max(0.18f, Math.Abs(hFx));
            int F = hSdir;

            Color light = Color.Lerp(drawColor, Color.White, 0.65f);
            if (hurtTimer > 0)
                light = Color.Lerp(light, new Color(255, 120, 120), 0.45f * hurtTimer / 8f);
            float alpha = p.Alpha;

            Vector2 origin = NPC.Bottom + p.Shake;
            Vector2 hipW = origin + new Vector2(0f, HipY + p.Bob);
            // Point on the (leaning) torso, given local coordinates relative to the feet.
            Vector2 TW(float lx, float ly) => hipW + new Vector2(lx * hFx, ly - HipY).RotatedBy(p.Lean);

            Vector2 coreW = TW(0f, -61f);
            Vector2 bodyW = TW(0f, -58f);
            float t = visualTime;

            // ---- aura + ambient glow behind the body ----
            Texture2D glow = glowTex.Value;
            float g = Math.Max(0f, p.Glow);
            float pulse = 1f + 0.08f * (float)Math.Sin(t * 0.2f);
            float flicker = Phase2 ? 1f + 0.25f * (float)Math.Sin(t * 0.9f) * (float)Math.Sin(t * 0.37f) : 1f;
            Main.EntitySpriteDraw(glow, bodyW - screenPos, null, new Color(pal.Glow.R, pal.Glow.G, pal.Glow.B, 0) * (0.22f * alpha * (0.6f + 0.2f * g)),
                0f, glow.Size() * 0.5f, 3.4f + g * 0.4f, SpriteEffects.None, 0);

            // ---- withdrawal rift ----
            if (State == StateWalk && hState == HumanoidState.Withdraw)
                DrawRift(pal);

            // ---- floating fragments (behind everything) ----
            fragAngle += 0.028f * p.FragSpeed;
            DrawFragments(p, bodyW, pal, alpha, light);

            // ---- crown ----
            Vector2 headAnchor = TW(0f, NeckY) + new Vector2(0f, (float)Math.Sin(t * 0.09f) * 1.5f);
            float headRot = p.Lean + p.HeadRot;
            DrawCrown(p, headAnchor, headRot, pal, alpha, light);

            // ---- limbs and body ----
            float armRotF = -F * p.AF + p.Lean;
            float armRotB = F * p.AB + p.Lean;
            Vector2 shF = TW(ShoulderX, ShoulderY);
            Vector2 shB = TW(-ShoulderX, ShoulderY);
            Vector2 hipF = hipW + new Vector2((6f + p.StepF) * hFx, -p.LiftF);
            Vector2 hipB = hipW + new Vector2((-6f + p.StepB) * hFx, -p.LiftB);

            // The "right" sprite parts sit on the facing side. Back side first so the front reads clearly.
            int armBack = HpArmL, armFront = HpArmR, legBack = HpLegL, legFront = HpLegR, shBack = HpShL, shFront = HpShR;

            // Wings sit behind the whole body; they fold away when the boss lands.
            hFly = MathHelper.Lerp(hFly, p.Fly, 0.12f);
            DrawWings(TW(-7f, ShoulderY + 9f), TW(7f, ShoulderY + 9f), p.Lean, alpha, pal, light);

            DrawHumanoidPart(armBack, shB, armRotB, alpha, pal, light);
            DrawHumanoidPart(legBack, hipB, p.LegB, alpha, pal, light);
            DrawHumanoidPart(HpWaist, hipW + new Vector2(0f, -3f), p.Lean * 0.5f, alpha, pal, light);
            DrawHumanoidPart(HpTorso, hipW, p.Lean, alpha, pal, light);
            DrawHumanoidPart(HpHead, headAnchor, headRot, alpha, pal, light);
            DrawHumanoidPart(legFront, hipF, p.LegF, alpha, pal, light);
            DrawHumanoidPart(armFront, shF, armRotF, alpha, pal, light);

            // ---- floating shoulder armor ----
            float float1 = (float)Math.Sin(t * 0.08f) * 2.5f;
            float float2 = (float)Math.Sin(t * 0.08f + 1.7f) * 2.5f;
            float spread = (Phase2 ? 4f : 0f) + enr * 3f;
            DrawHumanoidPart(shBack, TW(-(ShoulderX + 11f + spread), ShoulderY - 4f) + new Vector2(0f, float2), p.Lean * 0.6f + 0.1f * F, alpha, pal, light);
            DrawHumanoidPart(shFront, TW(ShoulderX + 11f + spread, ShoulderY - 4f) + new Vector2(0f, float1), p.Lean * 0.6f - 0.1f * F, alpha, pal, light);

            // ---- energy sword in the front hand ----
            if (p.SwordLen > 2f)
            {
                Vector2 hand = shF + new Vector2(0f, ArmLen).RotatedBy(armRotF);
                float swordAngle = armRotF + MathHelper.PiOver2;   // along the arm
                DrawSword(hand, swordAngle, p.SwordLen, pal, alpha);
            }

            // ---- chest core glow (additive) ----
            Color coreGlow = new Color(pal.Glow.R, pal.Glow.G, pal.Glow.B, 0);
            Main.EntitySpriteDraw(glow, coreW - screenPos, null, coreGlow * (MathHelper.Clamp(g * flicker, 0f, 1.8f) * alpha), 0f,
                glow.Size() * 0.5f, (0.7f + g * 0.55f) * pulse, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(glow, coreW - screenPos, null, new Color(pal.Core.R, pal.Core.G, pal.Core.B, 0) * (MathHelper.Clamp(g * 0.8f, 0f, 1.1f) * alpha), 0f,
                glow.Size() * 0.5f, (0.3f + g * 0.22f) * pulse, SpriteEffects.None, 0);
            if (HasHTex(HpCore))
            {
                // Pulsing core sprite on top of the torso plate (additive).
                float cs = (0.75f + 0.25f * pulse) * (1f + 0.12f * Math.Min(g, 3f));
                DrawHTexLayers(HpCore, coreW, 0f, new Color(255, 255, 255, 0) * (MathHelper.Clamp(0.35f + g * 0.3f, 0f, 1f) * alpha), cs, cs, false);
            }
            if (enr > 0.02f)
            {
                // Orange-red accent halo grows with enrage.
                Main.EntitySpriteDraw(glow, coreW - screenPos, null, new Color(pal.Accent.R, pal.Accent.G, pal.Accent.B, 0) * (0.35f * C01(enr * 1.3f) * alpha), 0f,
                    glow.Size() * 0.5f, 1.2f + enr * 1.2f, SpriteEffects.None, 0);
            }

            DrawHumanoidTelegraphs(pal);
        }

        private void DrawSword(Vector2 hand, float angle, float len, HPal pal, float alpha)
        {
            Vector2 dir = angle.ToRotationVector2();
            Vector2 mid = hand + dir * (len * 0.5f);
            Vector2 tip = hand + dir * len;
            Color edge = new Color(pal.Glow.R, pal.Glow.G, pal.Glow.B, 0);

            if (HasHTex(HpSword))
            {
                // Texture blade points up (-Y); rotate so that "up" follows the sword direction.
                float lenScale = len / HSize[HpSword].Y;
                DrawHTexLayers(HpSword, hand, angle + MathHelper.PiOver2, Color.White * alpha,
                    MathHelper.Clamp(lenScale, 0.7f, 1.6f), lenScale, false);
                AscendantFx.Shard(mid, len * 1.1f, 16f, angle, edge * (0.35f * alpha));
            }
            else
            {
                AscendantFx.Shard(mid, len * 1.15f, 22f, angle, edge * (0.5f * alpha));
                AscendantFx.Shard(mid, len, 8f, angle, new Color(pal.Core.R, pal.Core.G, pal.Core.B, 0) * alpha);
                AscendantFx.Line(hand, tip, 3f, new Color(255, 255, 255, 0) * alpha);
                AscendantFx.Line(hand - dir.RotatedBy(MathHelper.PiOver2) * 9f, hand + dir.RotatedBy(MathHelper.PiOver2) * 9f, 3f, edge * alpha); // guard
            }
            AscendantFx.Glow(tip, 0.55f, edge * (0.8f * alpha));
        }

        private void DrawFragments(HPose p, Vector2 center, HPal pal, float alpha, Color light)
        {
            int n = (Phase2 || Form == FormTransforming) ? 12 : 8;
            float fa = alpha * p.FragAlpha;
            if (fa <= 0.01f)
                return;

            for (int i = 0; i < n; i++)
            {
                float a = fragAngle + i * MathHelper.TwoPi / n;
                float rad = (52f + 16f * (float)Math.Sin(i * 1.7f)) * p.FragRadius * (1f - 0.82f * p.Converge);
                if (Phase2)
                    rad += (float)Math.Sin(visualTime * 0.11f + i * 2.1f) * 5f; // more aggressive, less stable orbits
                Vector2 pos = center + new Vector2((float)Math.Cos(a) * rad * hW, (float)Math.Sin(a) * rad * 0.78f);
                float rot = a + MathHelper.PiOver2;
                float len = 16f + (i % 3) * 4f;

                if (HasHTex(HpFrag))
                {
                    float fs = len / 20f;
                    DrawHTexLayers(HpFrag, pos, rot, light * fa, fs, fs, false);
                    AscendantFx.Glow(pos, 0.35f * fs, new Color(pal.Crystal.R, pal.Crystal.G, pal.Crystal.B, 0) * (0.35f * fa));
                }
                else
                {
                    Color c = new Color(pal.Crystal.R, pal.Crystal.G, pal.Crystal.B, 0);
                    AscendantFx.Shard(pos, len + 6f, 9f, rot - MathHelper.PiOver2, c * (0.55f * fa));
                    AscendantFx.Shard(pos, len, 3.2f, rot - MathHelper.PiOver2, new Color(240, 250, 255, 0) * (0.9f * fa));
                }
            }
        }

        private void DrawCrown(HPose p, Vector2 headAnchor, float headRot, HPal pal, float alpha, Color light)
        {
            PartFx fx = GetPartFx(HpCrown, headAnchor);
            float a = alpha * fx.Alpha;
            if (a <= 0.01f)
                return;

            bool hasTex = hTex != null && hTex[HpCrown] != null;
            float brk = p.CrownBreak;

            if (hasTex)
            {
                Texture2D tex = hTex[HpCrown].Value;
                Vector2 sc = new Vector2(HSize[HpCrown].X / tex.Width * hW, HSize[HpCrown].Y / tex.Height) * fx.Scale;
                Vector2 pivot = new Vector2(HPivot[HpCrown].X / HSize[HpCrown].X * tex.Width, HPivot[HpCrown].Y / HSize[HpCrown].Y * tex.Height);
                SpriteEffects fl = SpriteEffects.None;
                if (hSdir < 0)
                {
                    fl = SpriteEffects.FlipHorizontally;
                    pivot.X = tex.Width - pivot.X;
                }
                Main.EntitySpriteDraw(tex, headAnchor + fx.Offset - Main.screenPosition, null, light * (a * (1f - 0.4f * C01(brk))),
                    headRot + fx.Rot, pivot, sc, fl, 0);
            }

            const int n = 7;
            for (int i = 0; i < n; i++)
            {
                if (hasTex && (i % 2 == 0 || brk < 0.05f))
                    continue; // with a texture only detached shards are drawn on top of it

                float k = i - 3f;
                float ang = -MathHelper.PiOver2 + k * 0.34f;
                float baseR = 30f + (i % 2) * 5f;
                Vector2 dirv = ang.ToRotationVector2();
                float frac = ((i * 37) % 10) / 10f;
                float detach = brk * (8f + 14f * frac);
                // Unstable crown: pieces jitter harder with Phase 2 and with enrage.
                Vector2 jitter = new Vector2((float)Math.Sin(visualTime * 0.9f + i * 3.1f), (float)Math.Cos(visualTime * 0.8f + i * 2.3f)) * (brk * 1.5f + DaybreakLevel * 2.5f);
                Vector2 local = new Vector2(dirv.X * baseR * hFx, dirv.Y * baseR - 6f).RotatedBy(headRot);
                Vector2 pos = headAnchor + fx.Offset + local + new Vector2(dirv.X * hFx, dirv.Y) * detach + jitter;
                float len = 20f - Math.Abs(k) * 2.4f;
                float rot = (float)Math.Atan2(dirv.Y, dirv.X * hFx) + headRot;
                float pa = a * (brk > 0.9f && i % 3 == 0 ? 0.55f : 1f);
                if (!hasTex && HasHTex(HpFrag))
                {
                    // No crown texture: build the crown from the same crystal art as the floating fragments.
                    float cs2 = (len + 6f) / 20f;
                    DrawHTexLayers(HpFrag, pos, rot + MathHelper.PiOver2, light * pa, cs2, cs2, false);
                    continue;
                }
                Color c = new Color(pal.Crystal.R, pal.Crystal.G, pal.Crystal.B, 0);
                if (DaybreakLevel > 0.15f && i % 2 == 1)
                    c = Color.Lerp(c, new Color(pal.Accent.R, pal.Accent.G, pal.Accent.B, 0), C01(DaybreakLevel * 1.4f));

                AscendantFx.Shard(pos, len + 8f, 9f, rot, c * (0.55f * pa));
                AscendantFx.Shard(pos, len, 3.2f, rot, new Color(240, 250, 255, 0) * (0.9f * pa));
            }
        }

        private void DrawRift(HPal pal)
        {
            Vector2 rift = NPC.Center + new Vector2(NPC.direction * 34f, -4f);
            float open = EaseOut(C01(hTimer / 50f)) * (1f - C01((hTimer - 125) / 25f));
            if (open <= 0.01f)
                return;
            float flick = 0.85f + 0.15f * (float)Math.Sin(visualTime * 0.7f);
            AscendantFx.Glow(rift, 3.2f * open, new Color(120, 70, 255, 0) * (0.35f * open));
            AscendantFx.Shard(rift, 190f * open, 34f * open, MathHelper.PiOver2, new Color(150, 100, 255, 0) * (0.7f * flick));
            AscendantFx.Shard(rift, 170f * open, 10f * open, MathHelper.PiOver2, new Color(240, 230, 255, 0) * flick);
            AscendantFx.Shard(rift, 90f * open, 70f * open, 0f, new Color(110, 70, 230, 0) * (0.25f * flick));
        }

        // ================================================================ telegraphs drawn by the boss itself
        private void DrawHumanoidTelegraphs(HPal pal)
        {
            if (Form != FormHumanoid || State != StateWalk)
                return;

            float pulse = 0.7f + 0.3f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 18f);

            if (hState == HumanoidState.Judgment)
            {
                int windup = JudgmentWindup();
                if (hTimer > windup)
                    return;
                bool locked = hTimer >= windup - 8;
                Vector2 dirv;
                if (locked)
                {
                    dirv = hAim.ToRotationVector2();
                }
                else
                {
                    int ti = NPC.target;
                    Vector2 d = (ti >= 0 && ti < Main.maxPlayers) ? Main.player[ti].Center - NPC.Center : new Vector2(NPC.direction, 0f);
                    dirv = d.SafeNormalize(new Vector2(NPC.direction, 0f));
                }
                Color c = locked ? new Color(255, 110, 70, 0) : new Color(pal.Glow.R, pal.Glow.G, pal.Glow.B, 0);
                float w = locked ? 5f : 2f;
                AscendantFx.Line(NPC.Center, NPC.Center + dirv * 440f, w, c * (locked ? 0.8f * pulse : 0.3f));
                if (locked)
                    AscendantFx.Glow(NPC.Center + dirv * 160f, 1.2f, new Color(255, 120, 80, 0) * 0.25f);
            }
            else if (hState == HumanoidState.Starfall && hSub == 1 && hTimer >= 6)
            {
                // Vertical drop line + ground ring marking exactly where the strike (and blast) will land.
                Vector2 mark = hDest + new Vector2(0f, -4f);
                AscendantFx.Line(new Vector2(mark.X, mark.Y - 760f), mark, 3f, new Color(255, 130, 90, 0) * (0.55f * pulse));
                AscendantFx.Ring(mark, 210f, 2.5f, new Color(255, 150, 100, 0) * (0.5f * pulse));
                AscendantFx.Glow(mark, 1.6f, new Color(255, 130, 90, 0) * 0.3f);
            }
            else if (hState == HumanoidState.RiftDash && hSub == 1)
            {
                bool lockedAim = hTimer >= RiftLockTick();
                Vector2 dirv = hAim.ToRotationVector2();
                if (!lockedAim)
                {
                    int ti = NPC.target;
                    if (ti >= 0 && ti < Main.maxPlayers)
                        dirv = (Main.player[ti].Center - NPC.Center).SafeNormalize(dirv);
                }
                float lw = lockedAim ? 5f : 2f;
                AscendantFx.Line(NPC.Center, NPC.Center + dirv * 1250f, lw, new Color(255, 110, 70, 0) * (lockedAim ? 0.8f * pulse : 0.3f));
                if (lockedAim)
                    AscendantFx.Glow(NPC.Center + dirv * 260f, 1.2f, new Color(255, 120, 80, 0) * 0.25f);
            }
            else if (hState == HumanoidState.Eruption && hTimer >= EruptWind - 14 && hTimer < EruptWind)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector2 from = new Vector2(hDest.X + side * 380f, hDest.Y - 6f);
                    AscendantFx.Line(from, new Vector2(hDest.X, hDest.Y - 6f), 3f, new Color(255, 130, 90, 0) * (0.5f * pulse));
                }
                AscendantFx.Ring(hDest + new Vector2(0f, -4f), 120f, 2.5f, new Color(255, 150, 100, 0) * (0.5f * pulse));
            }
        }

        // ================================================================ part drawing (texture or procedural)
        private void DrawHumanoidPart(int part, Vector2 anchor, float rot, float baseAlpha, HPal pal, Color light)
        {
            PartFx fx = GetPartFx(part, anchor);
            float a = baseAlpha * fx.Alpha;
            if (a <= 0.01f)
                return;

            Vector2 pos = anchor + fx.Offset;
            float r = rot + fx.Rot;

            if (HasHTex(part))
            {
                DrawHTexLayers(part, pos, r, light * a, hW * fx.Scale, fx.Scale, hSdir < 0);
                return;
            }

            DrawProcPart(part, pos, r, fx.Scale, a, pal, light);
        }

        // Filled bar with a light outline. (lx, ly) = top-center in part-local pixels.
        private void PBar(Vector2 anchor, float rot, float lx, float ly, float w, float h, Color fill, Color edge, float sc, float a, Color light)
        {
            Vector2 off = new Vector2(lx * hFx, ly).RotatedBy(rot) * sc;
            Texture2D px = TextureAssets.MagicPixel.Value;
            Vector2 origin = new Vector2(0.5f, 0f);
            // outline
            Main.EntitySpriteDraw(px, anchor + off + new Vector2(0f, -1f).RotatedBy(rot) * sc - Main.screenPosition, new Rectangle(0, 0, 1, 1),
                Color.Lerp(edge, light, 0.2f) * a, rot, origin, new Vector2((w + 2f) * hW, h + 2f) * sc, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(px, anchor + off - Main.screenPosition, new Rectangle(0, 0, 1, 1),
                Color.Lerp(fill, light, 0.18f) * a, rot, origin, new Vector2(w * hW, h) * sc, SpriteEffects.None, 0);
        }

        // Light-crystal streak: additive, long axis at local angle (0 = along +x, pi/2 = down).
        private void PShard(Vector2 anchor, float rot, float lx, float ly, float len, float wid, float angLocal, Color color, float sc, float a)
        {
            Vector2 off = new Vector2(lx * hFx, ly).RotatedBy(rot) * sc;
            float ang = rot + (hSdir > 0 ? angLocal : MathHelper.Pi - angLocal);
            AscendantFx.Shard(anchor + off, len * sc, wid * sc, ang, new Color(color.R, color.G, color.B, 0) * a);
        }

        private void DrawProcPart(int part, Vector2 pos, float r, float sc, float a, HPal pal, Color light)
        {
            switch (part)
            {
                case HpTorso:
                    PBar(pos, r, 0f, -32f, 26f, 16f, pal.Armor, pal.Edge, sc, a, light);   // chest
                    PBar(pos, r, 0f, -30f, 3f, 14f, pal.Edge, pal.Edge, sc, a * 0.8f, light); // sternum line
                    PShard(pos, r, 0f, -33f, 30f, 6f, 0f, pal.Crystal, sc, 0.45f * a);      // gorget shine
                    break;

                case HpWaist:
                    PBar(pos, r, 0f, -2f, 14f, 12f, pal.Dark, pal.Edge, sc, a, light);
                    break;

                case HpHead:
                    PBar(pos, r, 0f, -20f, 12f, 14f, pal.Dark, pal.Edge, sc, a, light);     // helm block
                    // four-point crystal star
                    PShard(pos, r, 0f, -14f, 40f, 9f, 0f, pal.Glow, sc, 0.5f * a);
                    PShard(pos, r, 0f, -14f, 40f, 9f, MathHelper.PiOver2, pal.Glow, sc, 0.5f * a);
                    PShard(pos, r, 0f, -14f, 38f, 4.5f, 0f, pal.Core, sc, a);
                    PShard(pos, r, 0f, -14f, 38f, 4.5f, MathHelper.PiOver2, pal.Core, sc, a);
                    PShard(pos, r, 0f, -14f, 24f, 3.5f, MathHelper.PiOver4, pal.Crystal, sc, 0.8f * a);
                    PShard(pos, r, 0f, -14f, 24f, 3.5f, -MathHelper.PiOver4, pal.Crystal, sc, 0.8f * a);
                    PShard(pos, r, 0f, -14f, 14f, 14f, 0f, pal.Core, sc, a);
                    break;

                case HpArmL:
                case HpArmR:
                    PBar(pos, r, 0f, 0f, 7f, 18f, pal.Armor, pal.Edge, sc, a, light);
                    PBar(pos, r, 0f, 17f, 8f, 14f, pal.Dark, pal.Edge, sc, a, light);
                    PShard(pos, r, 0f, 33f, 14f, 9f, MathHelper.PiOver2, pal.Glow, sc, 0.7f * a);   // glowing hand
                    break;

                case HpShL:
                case HpShR:
                    {
                        // Floating diamond pauldron with a crystal spike below it.
                        Vector2 off = Vector2.Zero;
                        Texture2D px = TextureAssets.MagicPixel.Value;
                        Main.EntitySpriteDraw(px, pos + off - Main.screenPosition, new Rectangle(0, 0, 1, 1), Color.Lerp(pal.Edge, light, 0.2f) * a,
                            r + MathHelper.PiOver4, new Vector2(0.5f, 0.5f), new Vector2(15f * hW, 15f) * sc, SpriteEffects.None, 0);
                        Main.EntitySpriteDraw(px, pos + off - Main.screenPosition, new Rectangle(0, 0, 1, 1), Color.Lerp(pal.Armor, light, 0.18f) * a,
                            r + MathHelper.PiOver4, new Vector2(0.5f, 0.5f), new Vector2(11f * hW, 11f) * sc, SpriteEffects.None, 0);
                        PShard(pos, r, 0f, 13f, 24f, 7f, MathHelper.PiOver2, pal.Crystal, sc, 0.7f * a);
                        PShard(pos, r, 0f, 13f, 20f, 2.8f, MathHelper.PiOver2, pal.Core, sc, a);
                        break;
                    }

                case HpLegL:
                case HpLegR:
                    PBar(pos, r, 0f, 0f, 10f, 21f, pal.Armor, pal.Edge, sc, a, light);
                    PBar(pos, r, 0f, 20f, 8f, 20f, pal.Dark, pal.Edge, sc, a, light);
                    PBar(pos, r, 1f, 38f, 12f, 4f, pal.Edge, pal.Edge, sc, a, light);       // foot
                    break;
            }
        }

        // ================================================================ transformation visuals
        private static readonly float[] CrackAng = { 0.2f, 0.75f, 1.3f, 1.9f, 2.45f, 3.0f, 3.6f, 4.15f, 4.7f, 5.25f, 5.8f, 6.1f };
        private static readonly float[] CrackJit = { 0.25f, -0.35f, 0.3f, -0.2f, 0.4f, -0.3f, 0.15f, -0.4f, 0.35f, -0.25f, 0.3f, -0.35f, 0.2f, -0.3f, 0.4f, -0.2f };

        private Vector2 WorldToFrame(Vector2 world) => FeetAnchor + (world - NPC.Bottom) / BodyScale;

        // Colossal body pose while it charges up (before it breaks apart).
        private Pose TransformPose()
        {
            Pose p = default;
            float t = formTimer;
            float e = EaseOut(C01(t / 50f));
            float prog = C01(t / XBreak);
            p.Bob = (float)Math.Sin(visualTime * 0.05f) * 1.2f;
            p.ShL = 0.9f * e;
            p.ShR = -0.9f * e;
            p.ForeL = 0.4f * e;
            p.ForeR = -0.4f * e;
            p.Head = -0.25f * e;
            p.Glow = 0.6f + 2.6f * prog + 0.3f * (float)Math.Sin(t * 0.5f);
            p.Shake = new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1f, 1f)) * (0.6f + 4.2f * prog);
            return p;
        }

        private void DrawCracks()
        {
            float prog = C01((formTimer - XGlowEnd) / (float)(XBreak - XGlowEnd));
            if (prog <= 0f)
                return;
            float flick = 0.75f + 0.25f * (float)Math.Sin(visualTime * 0.8f);
            for (int i = 0; i < CrackAng.Length; i++)
            {
                Vector2 p0 = CoreFrame;
                float ang = CrackAng[i];
                float remaining = prog * 4f;
                for (int s = 0; s < 4 && remaining > 0f; s++)
                {
                    float segLen = 15f * Math.Min(1f, remaining);
                    remaining -= 1f;
                    ang += CrackJit[(i * 4 + s) % CrackJit.Length];
                    Vector2 p1 = p0 + ang.ToRotationVector2() * segLen;
                    Vector2 w0 = FrameToWorld(p0);
                    Vector2 w1 = FrameToWorld(p1);
                    AscendantFx.Line(w0, w1, 5f, new Color(60, 170, 255, 0) * (0.35f * flick));
                    AscendantFx.Line(w0, w1, 2.2f - s * 0.3f, new Color(220, 250, 255, 0) * flick);
                    p0 = p1;
                }
            }
        }

        // From the moment the body bursts apart until the humanoid is complete.
        private void DrawTransformStage(Vector2 screenPos, Color drawColor)
        {
            LoadTextures();
            int t = formTimer;
            Vector2 coreW = HumanoidCore(NPC);
            Color color = Color.Lerp(drawColor, Color.White, 0.6f);
            Asset<Texture2D>[] set = Phase2 ? phase2Tex : normalTex;

            // 1. The old colossal parts float outward, then orbit the core, then dissolve as the humanoid forms.
            float fade = 1f - C01((t - XAssemble) / 60f);
            if (fade > 0.01f)
            {
                float burstE = EaseOut(C01((t - XBreak) / 40f));
                float orbE = C01((t - XOrbit) / 30f);
                float orbT = C01((t - XOrbit) / (float)(XAssemble - XOrbit));
                for (int i = 0; i < Defs.Length; i++)
                {
                    Vector2 burstPos = Defs[i].Pivot + ShatterVel[i] * burstE * 22f + new Vector2(0f, -burstE * 28f);
                    float a = t * 0.12f * (1f + C01((t - XOrbit) / 80f)) + i * MathHelper.TwoPi / Defs.Length;
                    float rad = MathHelper.Lerp(110f, 55f, orbT);
                    Vector2 orbitFrame = WorldToFrame(coreW + new Vector2((float)Math.Cos(a) * rad, (float)Math.Sin(a) * rad * 0.8f));
                    Vector2 pos = Vector2.Lerp(burstPos, orbitFrame, orbE);
                    float scale = MathHelper.Lerp(BodyScale, BodyScale * 0.55f, orbE);
                    DrawPart(set, i, pos, ShatterSpin[i] * (t - XBreak) * 1.4f + a * orbE, color * fade, screenPos, scale);
                }
            }

            // 2. Humanoid parts assembling, orbiting fragments and the core.
            DrawHumanoid(screenPos, drawColor);

            // 3. Growing core and the final flash.
            float build = C01(t / (float)XBlast);
            AscendantFx.Glow(coreW, 1.2f + 3.2f * build * build, new Color(90, 200, 255, 0) * (0.35f + 0.4f * build));
            if (t >= XBlast)
            {
                float f = 1f - C01((t - XBlast) / 30f);
                AscendantFx.Glow(coreW, 2f + 9f * f, new Color(220, 245, 255, 0) * f);
                AscendantFx.Ring(coreW, (t - XBlast) * 14f + 10f, 7f * f + 1f, new Color(200, 240, 255, 0) * f);
            }
        }
    }
}

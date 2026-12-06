using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.NPCs.Mobs;

namespace CelestialArsenal.Content.NPCs.MiniBosses
{
    // =====================================================================================================
    // BASE OF THE FIVE HARDMODE MINI-BOSSES (0.4.2 overhaul)
    //
    // Built on MiniBossMob (state machine: move -> windup (telegraph) -> perform, all decisions server-side,
    // ai[0] state, ai[1] timer, ai[2] attack id, ai[3] previous attack) and adds what the overhaul needs:
    //   * MODULAR SPRITE RIG: every boss is built from separate part PNGs (Folder/Parts), animated around joint pivots;
    //     Animate() poses the parts from the current state / attack, so the sprite always matches the action.
    //   * FOUR COMBAT STAGES by health: 100-70 / 70-40 / 40-20 / 20-0 %. Entering a stage plays a short roar
    //     (stagger, flash, dust ring) and each boss unlocks harder attacks and shorter downtimes.
    //   * DEATH SEQUENCE: at 0 HP the boss stays alive for ~2 s (collapse animation + effects) and then dies.
    //   * hurt flash, dash afterimages, telegraph drawing hooks, defeat announcement and "downed" flag.
    // =====================================================================================================
    public abstract class HardmodeMiniBoss : MiniBossMob
    {
        protected abstract string Folder { get; }
        public override string Texture => MB.Dir + Folder + "/" + Folder;

        // ---- modular sprite rig -------------------------------------------------------------------------
        // Every body part is its own PNG in <Folder>/Parts/. Coordinates are in the assembled figure's pixels
        // (the NPC texture <Folder>.png shows the assembled figure). Parts are listed back to front.
        // The art faces RIGHT; the rig is mirrored when the boss faces left.
        // Pose angles (radians, image space): ArmF/ArmB raise the front/back arm OUTWARDS when positive,
        // Lean is forward-positive, Weapon is an extra rotation of the held weapon.
        protected enum Slot { Back, LegL, LegR, Body, Weapon, ArmL, ArmR, Head }
        protected struct PartDef
        {
            public string File;
            public Vector2 Rest, Pivot;
            public Slot Slot;
            public PartDef(string file, float rx, float ry, float px, float py, Slot slot)
            {
                File = file; Rest = new Vector2(rx, ry); Pivot = new Vector2(px, py); Slot = slot;
            }
        }
        protected struct Pose
        {
            public float Bob, Lean, Head, ArmF, ArmB, Weapon, LegF, LegB, LiftF, LiftB, StepF, StepB, Back;
        }

        protected abstract PartDef[] Parts { get; }
        protected abstract Vector2 Anchor { get; }          // figure point that sits on NPC.Bottom (ground) or NPC.Center (flyers)
        protected abstract Vector2 Hip { get; }             // pivot of the body lean
        protected virtual Vector2 ShoulderF => Vector2.Zero; // pivot of the front arm (weapon bearer)
        protected virtual Vector2 HandF => Vector2.Zero;     // hand position relative to ShoulderF
        protected abstract bool FeetAnchor { get; }
        protected abstract void Animate(ref Pose p);
        protected virtual bool Dashing => false;
        protected virtual float BodyAlpha => 1f;
        protected abstract void MarkDowned();

        private const int DeathLen = 110;
        private float walkPhase;
        private int lastStage;
        private int stagger;
        private int hurt;
        protected int deathTimer;

        // 0: 100-70%   1: 70-40%   2: 40-20%   3: 20-0%
        protected int Stage
        {
            get
            {
                float f = NPC.life / (float)NPC.lifeMax;
                return f > 0.7f ? 0 : f > 0.4f ? 1 : f > 0.2f ? 2 : 3;
            }
        }
        protected bool Dying => NPC.life <= 1;
        protected float StageSpeed => 1f + 0.1f * Stage;

        protected static float C01(float x) => MathHelper.Clamp(x, 0f, 1f);
        protected static float Sm(float x) { x = C01(x); return x * x * (3f - 2f * x); }
        protected static float L(float a, float b, float t) => MathHelper.Lerp(a, b, t);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.TrailCacheLength[Type] = 8;
        }

        // ---------------------------------------------------------------- AI wrapper: stages + death
        public override void AI()
        {
            if (Dying)
            {
                DyingAI();
                return;
            }

            walkPhase += Math.Abs(NPC.velocity.X) * 0.085f;   // walk-cycle phase (visual only)
            int st = Stage;
            if (st > lastStage)
            {
                lastStage = st;
                stagger = 42;
                SoundEngine.PlaySound(SoundID.Roar with { Volume = 0.6f, Pitch = 0.2f + 0.1f * st }, NPC.Center);
                MB.Shake(NPC.Center, 6f, 20);
                for (int i = 0; i < 36; i++)
                    ColorDust(NPC.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * 40f, Main.rand.NextVector2CircularEdge(1f, 1f) * 7f, 1.6f);
                if (Server)
                    NPC.netUpdate = true;
            }
            if (stagger > 0)
            {
                stagger--;
                NPC.velocity *= 0.85f;
                NPC.dontTakeDamage = true;      // short roar: neither side can punish it
                NPC.damage = 0;
                return;
            }
            NPC.dontTakeDamage = false;
            base.AI();
            if (hurt > 0)
                hurt--;
        }

        private void DyingAI()
        {
            NPC.dontTakeDamage = true;
            NPC.damage = 0;
            NPC.noGravity = false;
            NPC.velocity.X *= 0.9f;
            deathTimer++;
            if (deathTimer == 1)
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.4f }, NPC.Center);
            if (deathTimer % 3 == 0)
                ColorDust(NPC.Center + Main.rand.NextVector2Circular(NPC.width / 2f, NPC.height / 2f), new Vector2(Main.rand.NextFloat(-2f, 2f), -Main.rand.NextFloat(1f, 4f)), 1.6f);
            if (deathTimer % 22 == 0)
                MB.Shake(NPC.Center, 3f, 10);
            if (deathTimer == DeathLen - 10)
            {
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
                for (int i = 0; i < 50; i++)
                    ColorDust(NPC.Center, Main.rand.NextVector2Circular(11f, 11f), 2f);
            }
            if (deathTimer >= DeathLen && Server)
            {
                NPC.life = 0;
                NPC.checkDead();
            }
        }

        public override bool CheckDead()
        {
            if (NPC.life <= 0 && deathTimer >= DeathLen)
                return true;
            NPC.life = 1;
            NPC.dontTakeDamage = true;
            NPC.damage = 0;
            NPC.netUpdate = true;
            return false;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            base.HitEffect(hit);
            hurt = 8;
        }

        public override void OnKill()
        {
            MarkDowned();
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue("Mods.CelestialArsenal.Common.MiniBossDefeated", NPC.TypeName), Pal);
            else if (Main.netMode == NetmodeID.Server)
            {
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.CelestialArsenal.Common.MiniBossDefeated", NPC.GetTypeNetName()), Pal);
                NetMessage.SendData(MessageID.WorldData);
            }
        }

        // ---------------------------------------------------------------- drawing (modular rig)
        public override void FindFrame(int frameHeight) { }

        private Asset<Texture2D>[] partTex;

        private Pose BasePose()
        {
            Pose p = new Pose();
            float time = Main.GameUpdateCount;
            float forward = NPC.velocity.X * Dir;
            if (FeetAnchor)
            {
                float spd = Math.Abs(NPC.velocity.X);
                float gait = C01(spd / 3.2f);
                float walk = walkPhase;
                float s = (float)Math.Sin(walk) * gait, cs = (float)Math.Cos(walk) * gait;
                p.Bob = (float)Math.Sin(time * 0.05f + NPC.whoAmI) * 0.8f;
                if (NPC.velocity.Y == 0f)
                {
                    p.LegF = s * 0.38f; p.LegB = -s * 0.38f;
                    p.StepF = s * 3f; p.StepB = -s * 3f;
                    p.LiftF = Math.Max(0f, cs) * 4f; p.LiftB = Math.Max(0f, -cs) * 4f;
                    p.Bob -= Math.Abs(cs) * 2.2f;
                    p.ArmF = 0.03f + s * 0.14f; p.ArmB = 0.03f - s * 0.14f;
                }
                else
                {
                    p.LegF = 0.5f; p.LegB = -0.3f; p.LiftF = p.LiftB = 3f; p.ArmF = p.ArmB = 0.9f;
                }
                p.Lean = MathHelper.Clamp(forward * 0.03f, -0.1f, 0.3f);
            }
            else
            {
                // hovering: bob, tilt into the motion, arms and trailing parts drift
                p.Bob = (float)Math.Sin(time * 0.08f + NPC.whoAmI) * 2.5f;
                p.Lean = MathHelper.Clamp(forward * 0.035f, -0.3f, 0.45f);
                p.ArmF = 0.2f + (float)Math.Sin(time * 0.07f + 1f) * 0.08f;
                p.ArmB = 0.2f + (float)Math.Sin(time * 0.07f) * 0.08f;
                p.Back = -forward * 0.02f + (float)Math.Sin(time * 0.06f) * 0.07f;
            }
            return p;
        }

        private Vector2 BodyT(Vector2 img, Pose p)
        {
            Vector2 d = (img - Hip).RotatedBy(p.Lean);
            return Hip + d + new Vector2(0f, p.Bob);
        }

        private void DrawPartAt(SpriteBatch sb, int i, PartDef d, Vector2 pivotImg, float rotImg, Vector2 reference, float fx, Vector2 screen, Color color)
        {
            if (partTex == null || partTex[i] == null || !partTex[i].IsLoaded)
                return;
            Texture2D tex = partTex[i].Value;
            Vector2 origin = d.Pivot - d.Rest;
            SpriteEffects fl = SpriteEffects.None;
            if (fx < 0f)
            {
                origin.X = tex.Width - origin.X;
                fl = SpriteEffects.FlipHorizontally;
            }
            Vector2 world = reference + new Vector2((pivotImg.X - Anchor.X) * fx, pivotImg.Y - Anchor.Y);
            sb.Draw(tex, world - screen, null, color, rotImg * fx, origin, 1f, fl, 0f);
        }

        private void DrawRig(SpriteBatch sb, Vector2 reference, Pose p, float fx, Vector2 screen, Color color)
        {
            PartDef[] parts = Parts;
            Vector2 hand = BodyT(ShoulderF + HandF.RotatedBy(-p.ArmF), p);
            for (int i = 0; i < parts.Length; i++)
            {
                PartDef d = parts[i];
                Vector2 pivot = BodyT(d.Pivot, p);
                float rot = p.Lean;
                switch (d.Slot)
                {
                    case Slot.Back: rot = p.Lean * 0.5f + p.Back; break;
                    case Slot.LegL: pivot = d.Pivot + new Vector2(p.StepB, p.Bob * 0.55f - p.LiftB); rot = p.LegB; break;
                    case Slot.LegR: pivot = d.Pivot + new Vector2(p.StepF, p.Bob * 0.55f - p.LiftF); rot = p.LegF; break;
                    case Slot.ArmL: rot = p.Lean + p.ArmB; break;
                    case Slot.ArmR: rot = p.Lean - p.ArmF; break;
                    case Slot.Weapon: pivot = hand; rot = p.Lean - p.ArmF + p.Weapon; break;
                    case Slot.Head: rot = p.Lean + p.Head; break;
                }
                DrawPartAt(sb, i, d, pivot, rot, reference, fx, screen, color);
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            PartDef[] parts = Parts;
            if (partTex == null)
            {
                partTex = new Asset<Texture2D>[parts.Length];
                for (int i = 0; i < parts.Length; i++)
                    partTex[i] = ModContent.Request<Texture2D>(MB.Dir + Folder + "/Parts/" + parts[i].File, AssetRequestMode.AsyncLoad);
            }

            Pose p = BasePose();
            Animate(ref p);
            if (Dying)
            {
                float e = Sm(deathTimer / 90f);
                p.Bob += 20f * e; p.Lean += 0.3f * e; p.ArmF -= 0.4f * e; p.ArmB -= 0.4f * e; p.Head += 0.2f * e;
            }

            float fx = Dir > 0 ? 1f : -1f;
            float alpha = (Dying ? 1f - C01((deathTimer - 62f) / 48f) : 1f) * BodyAlpha;
            Color c = Color.Lerp(drawColor, Color.White, 0.35f);
            if (hurt > 0)
                c = Color.Lerp(c, new Color(255, 80, 80), hurt / 8f * 0.7f);
            if (stagger > 0)
                c = Color.Lerp(c, Color.White, 0.4f + 0.3f * (float)Math.Sin(Main.GameUpdateCount * 0.7f));
            c *= alpha;

            Vector2 reference = (FeetAnchor ? NPC.Bottom : NPC.Center) + new Vector2(0f, NPC.gfxOffY);

            if (Dashing)
            {
                for (int i = 1; i < NPC.oldPos.Length; i += 2)
                {
                    if (NPC.oldPos[i] == Vector2.Zero)
                        continue;
                    Vector2 o = NPC.oldPos[i] + (FeetAnchor ? new Vector2(NPC.width / 2f, NPC.height) : NPC.Size / 2f);
                    float k = 1f - i / (float)NPC.oldPos.Length;
                    DrawRig(spriteBatch, o, p, fx, screenPos, new Color(Pal.R, Pal.G, Pal.B, 0) * (0.4f * k * alpha));
                }
            }

            DrawRig(spriteBatch, reference, p, fx, screenPos, c);
            if (Stage >= 2 || stagger > 0)
            {
                float pulse = 0.55f + 0.45f * (float)Math.Sin(Main.GameUpdateCount * 0.12f);
                DrawRig(spriteBatch, reference, p, fx, screenPos, new Color(Pal.R, Pal.G, Pal.B, 0) * ((Stage >= 3 ? 0.4f : 0.22f) * pulse * alpha));
            }

            DrawTelegraph(spriteBatch, screenPos);
            return false;
        }

        // Called every frame; draw lines / marks here while the boss winds up an attack.
        protected virtual void DrawTelegraph(SpriteBatch sb, Vector2 screenPos) { }

        // Windup progress 0..1 (only meaningful in the windup state)
        protected float WindProgress => State == StWindup ? C01(NPC.ai[1] / Math.Max(1f, Windup((int)NPC.ai[2]))) : 0f;
        protected int AttackId => (int)NPC.ai[2];

        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Lighting.AddLight(NPC.Center, Pal.ToVector3() * (0.5f + 0.15f * Stage));
        }

        // ---------------------------------------------------------------- helpers shared by the bosses
        protected int Spawn<T>(Vector2 pos, Vector2 vel, float dmgMult, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f) where T : ModProjectile
        {
            if (!Server)
                return -1;
            return Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, vel, ModContent.ProjectileType<T>(), ProjDamage(dmgMult), 0.5f, Main.myPlayer, ai0, ai1, ai2);
        }

        protected void FanOf<T>(Vector2 dir, int count, float spread, float speed, float mult, float mode = 0f) where T : ModProjectile
        {
            for (int i = 0; i < count; i++)
                Spawn<T>(NPC.Center + dir * 20f, dir.RotatedBy((i - (count - 1) * 0.5f) * spread) * speed, mult, mode);
            SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.6f }, NPC.Center);
        }

        protected void RingOf<T>(Vector2 pos, int count, float speed, float mult, float mode = 0f, float rot = 0f) where T : ModProjectile
        {
            for (int i = 0; i < count; i++)
                Spawn<T>(pos, (MathHelper.TwoPi * i / count + rot).ToRotationVector2() * speed, mult, mode);
            SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.5f }, NPC.Center);
        }

        // Ground point below x, scanning down from startY (used for marks that must sit on the floor)
        protected static Vector2 Ground(float x, float startY)
        {
            int tx = (int)(x / 16f), ty = (int)(startY / 16f);
            for (int dy = -8; dy < 70; dy++)
            {
                int yy = ty + dy;
                if (!WorldGen.InWorld(tx, yy, 10))
                    break;
                Tile t = Framing.GetTileSafely(tx, yy);
                if (t.HasTile && Main.tileSolid[t.TileType] && !t.IsActuated)
                    return new Vector2(x, yy * 16f);
            }
            return new Vector2(x, startY + 40f);
        }

        // Moves along a straight dash: used by the dash attacks (ground bosses run, flyers fly)
        protected void DashTo(Vector2 dir, float speed)
        {
            if (Move == Locomotion.Flyer)
                NPC.velocity = dir * speed;
            else
                NPC.velocity.X = Math.Sign(dir.X == 0f ? Dir : dir.X) * speed;
            NPC.direction = NPC.spriteDirection = dir.X >= 0f ? 1 : -1;
        }
    }
}

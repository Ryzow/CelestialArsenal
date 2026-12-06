using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    // =====================================================================================
    //  Humanoid Ascendant - logic, state machine and attacks.
    //
    //  State architecture (all of it independent from NPC.ai[2], which stays Phase 2 only):
    //    Form          (Colossal / Transforming / Humanoid)    -> which body and which AI is active
    //    NPC.ai[0]     (existing State)                        -> shared states: Walk(1) = "active",
    //                                                             Transition(5) = Phase 2 ignition,
    //                                                             Dying(7), Despawn(11). Colossal keeps all its attacks.
    //    hState        (HumanoidState)                         -> Humanoid attack / movement state
    //    hTimer/hSub/hAux                                      -> per-state counters
    //  Daybreak enrage (DaybreakEnraged / DaybreakTicks) is untouched and works in every form.
    // =====================================================================================
    public abstract partial class StellarGolemBase
    {
        // ---------------------------------------------------------------- form
        private const int FormColossal = 0;
        private const int FormTransforming = 1;
        private const int FormHumanoid = 2;

        // Transformation timeline (ticks). Total: 370 ticks = about 6.2 seconds.
        private const int XGlowEnd = 60;      // core glows, body shakes
        private const int XBreak = 130;       // cracks done -> body bursts into fragments
        private const int XOrbit = 170;       // fragments settle into orbit around the core
        private const int XAssemble = 250;    // humanoid parts start flying into place
        private const int XBlastWarn = 240;   // telegraph circle of the final explosion appears
        private const int XBlast = 340;       // radial explosion
        private const int XEnd = 370;         // humanoid AI starts

        // Humanoid hitbox: slender knight. Feet stay on the same ground line as the Colossal body.
        public const int HumanoidWidth = 34;
        public const int HumanoidHeight = 90;

        // First-encounter survival event: withdrawal after about 105 seconds of humanoid combat.
        private const int SurvivalWithdrawTicks = 6300;

        private int Form;
        private int appliedForm;
        private int formTimer;
        private int savedLife;

        private enum HumanoidState : byte
        {
            Stalk = 0,
            Blink = 1,
            Judgment = 2,   // A - Astral Judgment
            Starfall = 3,   // B - Starfall Pursuit
            Dominion = 4,   // C - Astral Dominion
            Supernova = 5,  // D - Absolute Supernova
            Eternity = 6,   // E - End of Eternity (enrage exclusive)
            Withdraw = 7,   // first-encounter survival withdrawal
            Eruption = 8,   // F - Crystal Eruption (ground pincer)
            Barrage = 9,    // G - Meteor Barrage (aerial rain)
            Whirlwind = 10, // H - Cyclone Cleave (spinning chase)
            Backstep = 11,  // movement: evasive back-hop with a shard fan
            RiftDash = 12   // I - Rift Dash (teleport + horizontal charge + mines)
        }

        private HumanoidState hState;
        private HumanoidState prevHState;
        private int hTimer;
        private int hSub;
        private int hAux;
        private int hLast = -1;
        private Vector2 hDest;          // blink destination / locked strike point
        private float hAim;             // locked dash direction (radians)
        private bool survivalEvent;

        // Flight: the Ascendant takes to the air whenever its target is flying (wings, rocket boots, flying mount).
        // flyMode is decided by the server and synchronised; the rest are server-only counters.
        private bool flyMode;
        private int flyCharge;
        private int flyHold;
        private bool finalStageAnnounced;
        private int humanoidTicks;

        // Server-only helpers (never read by clients)
        private int eternityCooldown;
        private bool lastWasBlink;

        // Local-only helpers
        private bool riseStarted;   // server only: the Ascendant has begun rising from its husk
        private bool projectilesClearedForDeath;
        private float drawFacing;

        public bool IsHumanoidForm => Form == FormHumanoid;
        public bool IsColossalForm => Form == FormColossal;
        public bool DominionActive => Form == FormHumanoid && State == StateWalk && hState == HumanoidState.Dominion;
        public bool EternityActive => Form == FormHumanoid && State == StateWalk && hState == HumanoidState.Eternity;

        public static Vector2 HumanoidCore(NPC npc) => npc.Bottom + new Vector2(0f, -61f);

        public static bool TryGetBoss(int index, out StellarGolemBase golem, out NPC boss)
        {
            golem = null;
            boss = null;
            if (index < 0 || index >= Main.maxNPCs)
                return false;
            boss = Main.npc[index];
            if (!boss.active || boss.ModNPC is not StellarGolemBase g)
                return false;
            golem = g;
            return true;
        }

        private bool Grounded => NPC.collideY && NPC.velocity.Y >= 0f;

        // Extra multipliers that only apply to the Humanoid body (Colossal numbers are untouched).
        private float FormDamageMult => Form == FormHumanoid
            ? 1.7f * (Phase2 ? 1.25f : 1f) * (Desperate ? 1.35f : 1f) * (survivalEvent ? 1.1f : 1f)
            : 1f;

        // Below 25% HP the Humanoid enters a desperate third stage: faster, shorter recovery, denser patterns.
        // Below 25% HP movement speed doubles relative to the Phase 2 stats (200%).
        private const float DesperateSpeedMult = 2f;

        private bool Desperate => Form == FormHumanoid && NPC.life < NPC.lifeMax * 0.25f;

        private float HumanoidSpeed => EnrageSpeedMultiplier * (Form == FormHumanoid && survivalEvent ? 1.1f : 1f) * (Desperate ? DesperateSpeedMult : 1f);

        /// <summary>End-game HP pool of the Humanoid body (config baseline, scaled by difficulty and player count).</summary>
        private static int HumanoidMaxLife()
        {
            float hp = Math.Max(300000, ModContent.GetInstance<CelestialArsenalConfig>().HumanoidLife);
            if (Main.masterMode)
                hp *= 1.3f;
            else if (Main.expertMode)
                hp *= 1.15f;
            int players = 0;
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                if (Main.player[i].active && !Main.player[i].dead)
                    players++;
            }
            hp *= 1f + 0.4f * Math.Max(0, players - 1);
            return (int)Math.Min(hp, int.MaxValue / 2f);
        }

        private int ContactDamage(float factor) =>
            (int)(NPC.defDamage * FormDamageMult * EnrageDamageMultiplier * factor);

        // ---------------------------------------------------------------- networking
        private void WriteAscendantState(BinaryWriter writer)
        {
            writer.Write((byte)Form);
            writer.Write((short)formTimer);
            writer.Write((byte)hState);
            writer.Write((short)hTimer);
            writer.Write((byte)hSub);
            writer.Write((byte)hAux);
            writer.Write((sbyte)hLast);
            writer.Write(survivalEvent);
            writer.Write(humanoidTicks);
            writer.Write(hDest.X);
            writer.Write(hDest.Y);
            writer.Write(hAim);
            writer.Write(flyMode);
        }

        private void ReadAscendantState(BinaryReader reader)
        {
            Form = reader.ReadByte();
            formTimer = reader.ReadInt16();
            hState = (HumanoidState)reader.ReadByte();
            hTimer = reader.ReadInt16();
            hSub = reader.ReadByte();
            hAux = reader.ReadByte();
            hLast = reader.ReadSByte();
            survivalEvent = reader.ReadBoolean();
            humanoidTicks = reader.ReadInt32();
            hDest = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            hAim = reader.ReadSingle();
            flyMode = reader.ReadBoolean();
        }

        // ---------------------------------------------------------------- shared helpers
        private static void Announce(string key, Color color)
        {
            if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
            else if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(key), color);
        }

        private static readonly Color AnnounceColor = new Color(150, 220, 255);

        private void FaceTarget(Player player)
        {
            float dx = player.Center.X - NPC.Center.X;
            if (Math.Abs(dx) > 12f)
                NPC.direction = NPC.spriteDirection = dx > 0f ? 1 : -1;
        }

        /// <summary>Kills every hostile projectile that belongs to this boss. Runs on every machine
        /// at the same state change, so no stale projectiles survive a transformation, withdrawal or death.</summary>
        private static void ClearBossProjectiles()
        {
            int[] types =
            {
                ModContent.ProjectileType<StellarBeamProjectile>(),
                ModContent.ProjectileType<StellarOrbProjectile>(),
                ModContent.ProjectileType<StellarShardProjectile>(),
                ModContent.ProjectileType<StellarShockwaveProjectile>(),
                ModContent.ProjectileType<StellarCrystalSpikeProjectile>(),
                ModContent.ProjectileType<AscendantSlashProjectile>(),
                ModContent.ProjectileType<AscendantBladeProjectile>(),
                ModContent.ProjectileType<AscendantBlastProjectile>(),
                ModContent.ProjectileType<AscendantEternityProjectile>()
            };
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (!p.active || !p.hostile)
                    continue;
                for (int k = 0; k < types.Length; k++)
                {
                    if (p.type == types[k])
                    {
                        p.Kill();
                        break;
                    }
                }
            }
        }

        // Applies the hitbox of the current form on every machine (clients never receive width/height).
        private void SyncFormState()
        {
            if (appliedForm == Form)
                return;

            appliedForm = Form;
            if (Form == FormTransforming)
            {
                ClearBossProjectiles();
            }
            else if (Form == FormHumanoid)
            {
                Vector2 bottom = NPC.Bottom;
                NPC.width = HumanoidWidth;
                NPC.height = HumanoidHeight;
                NPC.Bottom = bottom;
                if (NPC.direction == 0)
                    NPC.direction = 1;
                NPC.noGravity = false;
            }
        }

        // ---------------------------------------------------------------- transformation
        private bool CanBeginTransformation()
        {
            return State == StateWalk || State == StateSlam || State == StateBeam || State == StateOrbs ||
                   State == StateBasicAttack || State == StateMeteorRain || State == StateNova ||
                   State == StateSpikeWave || State == StateShardSpiral || State == StateStarfallCurtain ||
                   State == StateOrbCage || State == StateTripleRush;
        }

        private void BeginTransformation()
        {
            Form = FormTransforming;
            formTimer = 0;
            if (IsAscendantBoss)
            {
                // The Ascendant is its own boss: its end-game health pool exists from the very first tick.
                NPC.lifeMax = HumanoidMaxLife();
                NPC.life = NPC.lifeMax;
            }
            savedLife = NPC.life;
            State = StateWalk;
            Timer = 0f;
            NPC.localAI[0] = 0f;
            NPC.dontTakeDamage = true;
            NPC.velocity.X = 0f;
            NPC.netUpdate = true;
            if (!IsAscendantBoss)
                Announce("Mods.CelestialArsenal.Messages.NightEnded", AnnounceColor);
            else if (NPC.ai[3] != 1f)   // a handed-over Ascendant continues the Golem's scene without a new message
                Announce("Mods.CelestialArsenal.Messages.AscendantRises", AnnounceColor);
        }

        private void TransformAI(bool server)
        {
            // The boss is untouchable and harmless while it rebuilds itself. HP is never modified here.
            NPC.dontTakeDamage = true;
            NPC.damage = 0;
            NPC.velocity.X *= 0.8f;
            formTimer++;
            int t = formTimer;

            // The Colossal Golem never becomes the Ascendant itself: when its body bursts it is replaced by one.
            if (!IsAscendantBoss && t >= XBreak)
            {
                if (server)
                    HandOffToAscendant();
                formTimer = XBreak;
                return;
            }

            Vector2 core = HumanoidCore(NPC);
            Lighting.AddLight(core, 0.4f + 0.8f * Math.Min(1f, t / 150f), 0.8f + 0.2f * Math.Min(1f, t / 150f), 1.2f);

            if (t == 1)
            {
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                CometShake.Punch(NPC.Center, 4f, 5f, 40, 2200f, "AscendantRise");
            }

            if (t < XBreak)
            {
                float p = t / (float)XBreak;
                if (t % 3 == 0)
                {
                    // Energy drawn inward into the glowing core.
                    for (int i = 0; i < 2 + (int)(p * 4f); i++)
                    {
                        Vector2 pos = CorePosition(NPC) + Main.rand.NextVector2CircularEdge(70f + 30f * p, 85f + 30f * p);
                        Dust d = Dust.NewDustPerfect(pos, DustID.BlueTorch, (CorePosition(NPC) - pos) * 0.07f, 90, default, 1.3f);
                        d.noGravity = true;
                    }
                }
                if (t == 70 || t == 95 || t == 118)
                {
                    SoundEngine.PlaySound(SoundID.Item62, NPC.Center);   // cracking
                    for (int i = 0; i < 14; i++)
                    {
                        Dust d = Dust.NewDustPerfect(CorePosition(NPC) + Main.rand.NextVector2Circular(46f, 60f),
                            DustID.BlueCrystalShard, Main.rand.NextVector2Circular(4f, 4f), 80, default, 1.4f);
                        d.noGravity = true;
                    }
                }
            }
            else if (t == XBreak)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                CometShake.Punch(NPC.Center, 6f, 6f, 30, 2200f, "AscendantBreak");
                if (server)
                    Announce("Mods.CelestialArsenal.Messages.StarsUnbound", AnnounceColor);
                for (int i = 0; i < 60; i++)
                {
                    Dust d = Dust.NewDustPerfect(CorePosition(NPC) + Main.rand.NextVector2Circular(30f, 40f),
                        i % 2 == 0 ? DustID.BlueCrystalShard : DustID.YellowStarDust, Main.rand.NextVector2Circular(9f, 9f), 80, default, 1.7f);
                    d.noGravity = true;
                }
            }
            else if (t < XAssemble)
            {
                if (t % 4 == 0)
                {
                    float a = t * 0.14f;
                    Dust d = Dust.NewDustPerfect(core + a.ToRotationVector2() * 90f, DustID.BlueTorch,
                        (a + MathHelper.PiOver2).ToRotationVector2() * 3f, 90, default, 1.2f);
                    d.noGravity = true;
                }
            }
            else if (t < XBlast)
            {
                if (t == XAssemble)
                    SoundEngine.PlaySound(SoundID.Item29, NPC.Center);
                if (t % 3 == 0)
                {
                    Vector2 pos = core + Main.rand.NextVector2CircularEdge(110f, 110f);
                    Dust d = Dust.NewDustPerfect(pos, DustID.YellowStarDust, (core - pos) * 0.1f, 90, default, 1.3f);
                    d.noGravity = true;
                }
            }

            // The final explosion is telegraphed by a visible circle for the last 100 ticks.
            if (t == XBlastWarn && server)
            {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), core, Vector2.Zero,
                    ModContent.ProjectileType<AscendantBlastProjectile>(), GetProjectileDamage(54f), 0f, Main.myPlayer,
                    300f, XBlast - XBlastWarn, 2f);
            }

            if (t == XBlast)
            {
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                CometShake.Punch(NPC.Center, 7f, 6f, 36, 2400f, "AscendantBlastShake");
                AscendantPresentation.ShowTitle("Mods.CelestialArsenal.Messages.AscendantTitle");
                if (server)
                {
                    Announce("Mods.CelestialArsenal.Messages.AscendantTitle", new Color(200, 235, 255));
                    int orb = ModContent.ProjectileType<StellarOrbProjectile>();
                    int damage = GetProjectileDamage(30f);
                    for (int i = 0; i < 18; i++)
                    {
                        Vector2 v = (MathHelper.TwoPi * i / 18f).ToRotationVector2() * 5.5f;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), core, v, orb, damage, 1f, Main.myPlayer);
                    }
                }
                for (int i = 0; i < 70; i++)
                {
                    float a = MathHelper.TwoPi * i / 70f;
                    Dust d = Dust.NewDustPerfect(core, i % 3 == 0 ? DustID.YellowStarDust : DustID.BlueCrystalShard,
                        a.ToRotationVector2() * Main.rand.NextFloat(5f, 14f), 80, default, 1.8f);
                    d.noGravity = true;
                }
            }

            if (formTimer > XEnd)
                formTimer = XEnd; // clients wait here for the server's state change

            if (t >= XEnd && server)
            {
                Form = FormHumanoid;
                hState = HumanoidState.Stalk;
                prevHState = HumanoidState.Stalk;
                hTimer = 0;
                hSub = 0;
                hAux = 0;
                hLast = -1;
                humanoidTicks = 0;
                finalStageAnnounced = false;
                eternityCooldown = 600;
                lastWasBlink = false;
                survivalEvent = !DownedBossSystem.ascendantEncounterResolved &&
                                ModContent.GetInstance<CelestialArsenalConfig>().AscendantFirstEncounterSurvival;
                NPC.dontTakeDamage = false;
                NPC.velocity = Vector2.Zero;
                // The Humanoid is a brand-new, end-game health pool: full HP, and its own Phase 2 at 50%.
                NPC.lifeMax = HumanoidMaxLife();
                NPC.life = NPC.lifeMax;
                if (!survivalEvent)
                    NPC.ai[2] = 0f; // first-time survival event keeps the Colossal's phase so the fight stays readable
                NPC.netUpdate = true;
            }
        }

        // Spawns the Ascendant exactly where the Golem stands and removes the Golem without a kill:
        // no loot, no "defeated" flag. The Ascendant's health bar replaces the Golem's.
        private void HandOffToAscendant()
        {
            int type = ModContent.NPCType<StellarGolemAscendant>();
            if (!NPC.AnyNPCs(type))
            {
                int n = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Bottom.Y, type, 0, 0f, 0f, 0f, 1f, NPC.target);
                if (n >= 0 && n < Main.maxNPCs)
                {
                    Main.npc[n].direction = NPC.direction;
                    Main.npc[n].spriteDirection = NPC.spriteDirection;
                    Main.npc[n].netUpdate = true;
                }
            }
            NPC.active = false;
            NPC.netUpdate = true;
        }

        // ---------------------------------------------------------------- humanoid main AI
        private void HumanoidAI(Player player, bool server)
        {
            humanoidTicks++;
            hTimer++;
            NPC.dontTakeDamage = false;
            if (server)
                UpdateFlightMode(player);
            NPC.noGravity = flyMode;   // each state below may still override this for its own movement
            if (server && eternityCooldown > 0)
                eternityCooldown--;

            float spd = HumanoidSpeed;
            NPC.damage = ContactDamage(0.8f);

            if (server && Desperate && !finalStageAnnounced && hState != HumanoidState.Withdraw)
            {
                finalStageAnnounced = true;
                Announce("Mods.CelestialArsenal.Messages.AscendantFinalStage", new Color(255, 150, 120));
            }

            if (server && humanoidTicks == 120)
                Announce("Mods.CelestialArsenal.Messages.NeverMeantToWitness", AnnounceColor);

            if (prevHState != hState)
            {
                prevHState = hState;
                if (hState == HumanoidState.Withdraw)
                    ClearBossProjectiles();
            }

            // First-encounter survival event: once the time is up, leave between attacks (or after a grace period).
            if (server && survivalEvent && hState != HumanoidState.Withdraw && humanoidTicks >= SurvivalWithdrawTicks &&
                (hState == HumanoidState.Stalk || humanoidTicks >= SurvivalWithdrawTicks + 420))
            {
                BeginWithdraw();
            }

            switch (hState)
            {
                case HumanoidState.Stalk: StalkAI(player, server, spd); break;
                case HumanoidState.Blink: BlinkAI(server); break;
                case HumanoidState.Judgment: JudgmentAI(player, server, spd); break;
                case HumanoidState.Starfall: StarfallAI(player, server, spd); break;
                case HumanoidState.Dominion: DominionAI(player, server, spd); break;
                case HumanoidState.Supernova: SupernovaAI(player, server); break;
                case HumanoidState.Eternity: EternityAI(player, server); break;
                case HumanoidState.Withdraw: WithdrawAI(server); break;
                case HumanoidState.Eruption: EruptionAI(player, server, spd); break;
                case HumanoidState.Barrage: BarrageAI(player, server); break;
                case HumanoidState.Whirlwind: WhirlwindAI(player, server, spd); break;
                case HumanoidState.Backstep: BackstepAI(player, server, spd); break;
                case HumanoidState.RiftDash: RiftDashAI(player, server, spd); break;
            }

            // Core light and a little ambient crystal dust.
            Vector2 core = HumanoidCore(NPC);
            float glow = 0.7f + DaybreakLevel * 0.6f + (Phase2 ? 0.3f : 0f);
            Lighting.AddLight(core, 0.3f * glow, 0.8f * glow, 1.1f * glow);
            if (Main.rand.NextBool(Phase2 ? 5 : 9))
            {
                Dust d = Dust.NewDustPerfect(core + Main.rand.NextVector2Circular(34f, 48f),
                    DaybreakLevel > 0.4f && Main.rand.NextBool(3) ? DustID.Torch : DustID.BlueCrystalShard,
                    new Vector2(0f, -0.5f), 100, default, 1f);
                d.noGravity = true;
            }
        }

        private void EndHumanoidAttack()
        {
            hState = HumanoidState.Stalk;
            hTimer = 0;
            hSub = 0;
            hAux = 0;
            NPC.netUpdate = true;
        }

        private void StartHumanoidAttack()
        {
            HumanoidState next;
            if (DaybreakEnraged && eternityCooldown <= 0 && hLast != (int)HumanoidState.Eternity)
            {
                next = HumanoidState.Eternity;
                eternityCooldown = 1500 - (int)(DaybreakLevel * 600f);
            }
            else
            {
                // Crystal Eruption (sword in the ground) and Rift Dash (ground relocation) are skipped while the boss is airborne.
                HumanoidState[] pool = flyMode
                    ? new[]
                    {
                        HumanoidState.Judgment, HumanoidState.Starfall, HumanoidState.Dominion, HumanoidState.Supernova,
                        HumanoidState.Barrage, HumanoidState.Whirlwind
                    }
                    : new[]
                    {
                        HumanoidState.Judgment, HumanoidState.Starfall, HumanoidState.Dominion, HumanoidState.Supernova,
                        HumanoidState.Eruption, HumanoidState.Barrage, HumanoidState.Whirlwind, HumanoidState.RiftDash
                    };
                do
                {
                    next = pool[Main.rand.Next(pool.Length)];
                } while ((int)next == hLast);
            }

            hLast = (int)next;
            hState = next;
            hTimer = 0;
            hSub = 0;
            hAux = 0;
            NPC.netUpdate = true;
        }

        // ---------------------------------------------------------------- flight
        private static bool PlayerGrounded(Player p)
        {
            if (p.velocity.Y == 0f)
                return true;
            return Collision.SolidCollision(new Vector2(p.position.X, p.position.Y + p.height), p.width, 2);
        }

        /// <summary>Server only. Switches flyMode on while the target flies and off shortly after it lands.</summary>
        private void UpdateFlightMode(Player player)
        {
            bool grounded = PlayerGrounded(player);
            bool mountFly = player.mount.Active && player.mount.CanFly();
            bool gear = player.wingsLogic > 0 || player.rocketBoots > 0;

            if (!grounded && (mountFly || (gear && player.controlJump)))
                flyCharge = Math.Min(flyCharge + 1, 120);
            else if (grounded)
                flyCharge = 0;
            else
                flyCharge = Math.Max(0, flyCharge - 2);

            // A plain jump with wings equipped must not count: the target has to keep flying for a moment.
            if (flyCharge >= (mountFly ? 6 : 22))
                flyHold = 50;
            else if (flyHold > 0)
                flyHold--;

            bool want = flyHold > 0;
            if (want != flyMode)
            {
                flyMode = want;
                NPC.netUpdate = true;
                if (want)
                    SoundEngine.PlaySound(SoundID.Item29, NPC.Center);
            }
        }

        // Hover pursuit used instead of walking while flyMode is on.
        private void FlyStalkAI(Player player, bool server, float spd)
        {
            NPC.noGravity = true;
            FaceTarget(player);

            float side = NPC.Center.X < player.Center.X ? -1f : 1f;
            Vector2 anchor = player.Center + new Vector2(side * 190f, -70f);
            Vector2 want = (anchor - NPC.Center) * 0.07f;
            float max = Math.Min((Phase2 ? 10.5f : 9f) * spd, 24f);
            if (want.Length() > max)
                want = want.SafeNormalize(Vector2.Zero) * max;
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, 0.12f);

            // Crystal dust shed by the wings.
            if (Main.rand.NextBool(3))
            {
                Vector2 wing = NPC.Center + new Vector2(Main.rand.NextBool() ? -26f : 26f, -48f);
                Dust d = Dust.NewDustPerfect(wing + Main.rand.NextVector2Circular(10f, 14f), DustID.BlueCrystalShard,
                    new Vector2(0f, 0.6f), 90, default, 1.1f);
                d.noGravity = true;
            }

            if (!server)
                return;

            float dist = Vector2.Distance(player.Center, NPC.Center);
            if (hTimer >= 20 && dist > 900f)
            {
                BeginBlink(player);
                return;
            }

            int ready = Math.Max(8, (Phase2 ? 20 : 32) - (int)(DaybreakLevel * 14f) - (survivalEvent ? 6 : 0) - (Desperate ? 6 : 0));
            if (hTimer >= ready)
            {
                lastWasBlink = false;
                StartHumanoidAttack();
            }
        }

        // ---------------------------------------------------------------- movement: stalk + blink
        private void StalkAI(Player player, bool server, float spd)
        {
            float dx = player.Center.X - NPC.Center.X;
            float dy = player.Center.Y - NPC.Center.Y;
            FaceTarget(player);
            float dir = Math.Sign(dx);
            float max = (Phase2 ? 8.6f : 7.4f) * spd;
            bool grounded = Grounded;

            if (flyMode)
            {
                FlyStalkAI(player, server, spd);
                return;
            }

            if (Math.Abs(dx) > 90f)
                NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X + dir * (grounded ? 0.55f : 0.3f) * Math.Min(spd, 2.1f), -max, max);
            else
                NPC.velocity.X *= 0.8f;

            // Hop over walls, climb after targets standing higher, cross wide gaps.
            if (grounded && (NPC.collideX || dy < -110f || (Math.Abs(dx) > 340f && hTimer > 24)))
            {
                NPC.velocity.Y = -(Phase2 ? 12.5f : 11.5f);
                NPC.velocity.X = MathHelper.Clamp(dx / 20f, -10f * Math.Min(spd, 2f), 10f * Math.Min(spd, 2f));
                NPC.netUpdate = true;
            }

            if (!server)
                return;

            float dist = Vector2.Distance(player.Center, NPC.Center);
            if (hTimer >= 20 && (dist > 640f || (dy < -280f && grounded)))
            {
                BeginBlink(player);
                return;
            }

            int ready = Math.Max(8, (Phase2 ? 20 : 32) - (int)(DaybreakLevel * 14f) - (survivalEvent ? 6 : 0) - (Desperate ? 6 : 0));
            if (hTimer >= ready && (grounded || hTimer >= 70))
            {
                if (!lastWasBlink && grounded && dist < 150f && Main.rand.NextBool(3))
                {
                    // Too close: hop away and punish with a shard fan instead of trading blows.
                    lastWasBlink = true;
                    hState = HumanoidState.Backstep;
                    hTimer = 0;
                    NPC.netUpdate = true;
                }
                else if (!lastWasBlink && Main.rand.NextBool(4))
                {
                    lastWasBlink = true;
                    BeginBlink(player);
                }
                else
                {
                    lastWasBlink = false;
                    StartHumanoidAttack();
                }
            }
        }

        private void BeginBlink(Player player)
        {
            hDest = FindBlinkBottom(player);
            hState = HumanoidState.Blink;
            hTimer = 0;
            NPC.netUpdate = true;
        }

        private static Vector2 FindBlinkBottom(Player player)
        {
            int w = HumanoidWidth;
            int h = HumanoidHeight;
            for (int attempt = 0; attempt < 18; attempt++)
            {
                float side = Main.rand.NextBool() ? 1f : -1f;
                float x = player.Center.X + side * Main.rand.NextFloat(180f, 320f);
                float groundY = FindGroundSurface(x, player.Center.Y - 160f);
                if (groundY - player.Bottom.Y > 220f)
                    continue; // would land in a deep pit
                Vector2 bottom = new Vector2(x, groundY - 1f);
                Vector2 topLeft = bottom - new Vector2(w * 0.5f, h);
                if (!Collision.SolidCollision(topLeft, w, h))
                    return bottom;
            }
            return new Vector2(player.Center.X, player.Center.Y - 100f + h * 0.5f);
        }

        private void BlinkAI(bool server)
        {
            NPC.damage = 0;
            NPC.velocity.X *= 0.5f;

            if (hTimer == 1)
            {
                SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                CrystalBurst(NPC.Center, 18, 5f);
            }
            if (hTimer == 8)
            {
                NPC.Bottom = hDest;
                NPC.velocity = Vector2.Zero;
                SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                CrystalBurst(NPC.Center, 18, 5f);
                if (server)
                    NPC.netUpdate = true;
            }
            if (hTimer >= 16 && server)
            {
                hState = HumanoidState.Stalk;
                hTimer = 26; // attack soon after reappearing
                NPC.netUpdate = true;
            }
        }

        private void CrystalBurst(Vector2 pos, int count, float speed)
        {
            for (int i = 0; i < count; i++)
            {
                Dust d = Dust.NewDustPerfect(pos + Main.rand.NextVector2Circular(14f, 30f),
                    i % 3 == 0 ? DustID.YellowStarDust : DustID.BlueCrystalShard,
                    Main.rand.NextVector2Circular(speed, speed), 80, default, 1.4f);
                d.noGravity = true;
            }
        }

        // ---------------------------------------------------------------- A: Astral Judgment
        // Public so the renderer can show the same telegraph timings.
        private int JudgmentSlashes() => Desperate ? 6 : (Phase2 ? 4 : 3);

        private int JudgmentWindup()
        {
            int windup = Math.Max(8, 22 - (int)(DaybreakLevel * 9f) - (Phase2 ? 2 : 0) - (Desperate ? 5 : 0));
            if (hSub == 0)
                windup += 12;                     // the first telegraph is the longest
            if (hSub >= JudgmentSlashes() - 1)
                windup += 8;                      // the finishing slash charges longer
            return windup;
        }

        private const int JudgmentDashTicks = 14;
        private const int JudgmentRecover = 10;

        private void JudgmentAI(Player player, bool server, float spd)
        {
            int slashes = JudgmentSlashes();
            int windup = JudgmentWindup();
            bool lastSlash = hSub >= slashes - 1;
            int c = hTimer;
            NPC.damage = 0; // contact damage is enabled only inside the dash window

            if (c <= windup)
            {
                if (c < windup - 8)
                {
                    FaceTarget(player);
                    NPC.velocity.X *= 0.82f;
                }
                else
                {
                    NPC.velocity.X *= 0.6f;
                }
                if (flyMode)
                    NPC.velocity.Y *= 0.8f;

                if (c == windup - 8 && server)
                {
                    // Aim is locked here: the player gets the last ~8 ticks of a fixed telegraph line.
                    Vector2 d = player.Center + player.velocity * 6f - NPC.Center;
                    if (d.LengthSquared() < 1f)
                        d = new Vector2(NPC.direction, 0f);
                    hAim = d.ToRotation();
                    NPC.netUpdate = true;
                }
                if (c == 2)
                    SoundEngine.PlaySound(SoundID.Item29, NPC.Center);
                if (c % 3 == 0)
                {
                    Dust d = Dust.NewDustPerfect(NPC.Center + new Vector2(NPC.direction * 18f, -30f) + Main.rand.NextVector2Circular(14f, 24f),
                        DustID.BlueTorch, new Vector2(0f, -1.5f), 90, default, 1.2f);
                    d.noGravity = true;
                }
            }
            else if (c <= windup + JudgmentDashTicks)
            {
                NPC.noGravity = true;
                NPC.damage = ContactDamage(1.7f);
                if (c == windup + 1)
                {
                    Vector2 aim = hAim.ToRotationVector2();
                    NPC.velocity = aim * Math.Min(26f * spd, 46f);
                    NPC.direction = NPC.spriteDirection = aim.X >= 0f ? 1 : -1;
                    SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
                    if (server)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + aim * 34f, Vector2.Zero,
                            ModContent.ProjectileType<AscendantSlashProjectile>(), GetProjectileDamage(46f), 3f, Main.myPlayer,
                            0f, hAim);
                    }
                }
                NPC.velocity *= 0.99f;

                Dust t = Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(12f, 30f), DustID.BlueCrystalShard,
                    -NPC.velocity * 0.1f, 80, default, 1.3f);
                t.noGravity = true;

                if (c == windup + JudgmentDashTicks && lastSlash && server)
                {
                    // Finishing slash: a horizontal energy wave in the facing direction.
                    float dirX = NPC.direction >= 0 ? 1f : -1f;
                    float waveAngle = dirX > 0f ? 0f : MathHelper.Pi;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(dirX * 30f, -6f),
                        new Vector2(dirX * Math.Min(13.5f * spd, 20f), 0f),
                        ModContent.ProjectileType<AscendantSlashProjectile>(), GetProjectileDamage(52f), 4f, Main.myPlayer,
                        1f, waveAngle);
                }
                if (c == windup + JudgmentDashTicks && lastSlash)
                    SoundEngine.PlaySound(SoundID.Item122, NPC.Center);

                // Phase 3: every slash leaves a crystal fan behind; the finisher also sends a wave the other way.
                if (Desperate && server && c == windup + JudgmentDashTicks)
                {
                    int shard = ModContent.ProjectileType<StellarShardProjectile>();
                    for (int i = -2; i <= 2; i++)
                    {
                        Vector2 v = (hAim + i * 0.28f).ToRotationVector2() * 9f;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, v, shard, GetProjectileDamage(32f), 1f, Main.myPlayer);
                    }
                    if (lastSlash)
                    {
                        float back = NPC.direction >= 0 ? -1f : 1f;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(back * 30f, -6f),
                            new Vector2(back * Math.Min(13.5f * spd, 20f), 0f), ModContent.ProjectileType<AscendantSlashProjectile>(),
                            GetProjectileDamage(52f), 4f, Main.myPlayer, 1f, back > 0f ? 0f : MathHelper.Pi);
                    }
                }
            }
            else
            {
                NPC.velocity.X *= 0.78f;
                if (flyMode)
                    NPC.velocity.Y *= 0.78f;
                if (c >= windup + JudgmentDashTicks + JudgmentRecover && server)
                {
                    if (hSub < slashes - 1)
                    {
                        hSub++;
                        hTimer = 0;
                        NPC.netUpdate = true;
                    }
                    else
                    {
                        EndHumanoidAttack();
                    }
                }
            }
        }

        // ---------------------------------------------------------------- B: Starfall Pursuit
        // hSub: 0 vanish, 1 hover + telegraph, 2 dive, 3 recovery. hAux counts completed strikes.
        private int StarfallHover() => Math.Max(12, 30 - (int)(DaybreakLevel * 10f) - (Phase2 ? 4 : 0) - (Desperate ? 6 : 0));

        private void StarfallAI(Player player, bool server, float spd)
        {
            int strikes = Desperate ? 3 : (Phase2 ? 2 : 1);
            int c = hTimer;

            switch (hSub)
            {
                case 0: // vanish in a burst of crystal energy
                    NPC.dontTakeDamage = true;
                    NPC.damage = 0;
                    NPC.velocity.X *= 0.7f;
                    if (flyMode)
                        NPC.velocity.Y *= 0.7f;
                    if (c == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                        CrystalBurst(NPC.Center, 26, 7f);
                    }
                    if (c >= 14 && server)
                    {
                        NPC.Center = FindStarfallSpot(player);
                        NPC.velocity = Vector2.Zero;
                        hSub = 1;
                        hTimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;

                case 1: // reappear above / beside the target and lock the strike point
                    NPC.noGravity = true;
                    NPC.velocity = Vector2.Zero;
                    NPC.damage = 0;
                    FaceTarget(player);
                    if (c == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                        CrystalBurst(NPC.Center, 22, 6f);
                    }
                    if (c == 6 && server)
                    {
                        float lx = player.Center.X + player.velocity.X * 12f;
                        float gy = FindGroundSurface(lx, player.Center.Y - 100f);
                        hDest = new Vector2(lx, gy);
                        NPC.netUpdate = true;
                    }
                    if (c >= StarfallHover() && server)
                    {
                        float diveSpeed = Math.Min(25f * Math.Min(spd, 2f), 46f);
                        float dy = Math.Max(60f, hDest.Y - NPC.Bottom.Y);
                        float frames = dy / diveSpeed;
                        float vx = MathHelper.Clamp((hDest.X - NPC.Center.X) / Math.Max(4f, frames), -16f, 16f);
                        NPC.velocity = new Vector2(vx, diveSpeed);
                        hSub = 2;
                        hTimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;

                case 2: // descending sword strike
                    NPC.noGravity = true;
                    NPC.damage = ContactDamage(2f);
                    if (c == 1)
                        SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
                    {
                        Dust t = Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(10f, 34f), DustID.BlueCrystalShard,
                            new Vector2(0f, -3f), 80, default, 1.4f);
                        t.noGravity = true;
                    }
                    if (server && (NPC.collideY || NPC.Bottom.Y >= hDest.Y - 2f || c > 45))
                        StarfallImpact(spd);
                    break;

                default: // recovery
                    NPC.noGravity = flyMode;
                    NPC.velocity.X *= 0.7f;
                    if (flyMode)
                        NPC.velocity.Y *= 0.7f;
                    NPC.damage = 0;
                    if (c >= 18 && server)
                    {
                        if (hAux + 1 < strikes)
                        {
                            hAux++;   // Phase 2: second teleport + strike
                            hSub = 0;
                            hTimer = 0;
                            NPC.netUpdate = true;
                        }
                        else
                        {
                            EndHumanoidAttack();
                        }
                    }
                    break;
            }
        }

        private static Vector2 FindStarfallSpotFor(Player player)
        {
            int w = HumanoidWidth;
            int h = HumanoidHeight;
            for (int attempt = 0; attempt < 14; attempt++)
            {
                float side = Main.rand.NextBool() ? 1f : -1f;
                Vector2 c = player.Center + new Vector2(side * Main.rand.NextFloat(60f, 170f), -Main.rand.NextFloat(300f, 380f));
                Vector2 tl = c - new Vector2(w * 0.5f, h * 0.5f);
                if (!Collision.SolidCollision(tl, w, h))
                    return c;
            }
            for (float up = 220f; up >= 60f; up -= 40f)
            {
                Vector2 c = player.Center + new Vector2(0f, -up);
                Vector2 tl = c - new Vector2(w * 0.5f, h * 0.5f);
                if (!Collision.SolidCollision(tl, w, h))
                    return c;
            }
            return player.Center + new Vector2(0f, -60f);
        }

        private Vector2 FindStarfallSpot(Player player) => FindStarfallSpotFor(player);

        private void StarfallImpact(float spd)
        {
            NPC.velocity = Vector2.Zero;
            hSub = 3;
            hTimer = 0;
            NPC.netUpdate = true;

            int blast = GetProjectileDamage(60f);
            Vector2 foot = NPC.Bottom + new Vector2(0f, -8f);
            Projectile.NewProjectile(NPC.GetSource_FromAI(), foot, Vector2.Zero,
                ModContent.ProjectileType<AscendantBlastProjectile>(), blast, 4f, Main.myPlayer, 210f, 0f, 0f);

            int shockDamage = GetProjectileDamage(42f);
            float groundY = FindGroundSurface(NPC.Center.X, NPC.Bottom.Y - 24f);
            for (int side = -1; side <= 1; side += 2)
            {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(NPC.Center.X, groundY - 2f),
                    new Vector2(side * Math.Min(9f * spd, 13f), 0f), ModContent.ProjectileType<StellarShockwaveProjectile>(),
                    shockDamage, 2f, Main.myPlayer);
            }

            if (Desperate)
            {
                // Phase 3: delayed secondary blasts ring the impact point.
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int k = 1; k <= 2; k++)
                    {
                        float bx = NPC.Center.X + side * k * 190f;
                        float by = FindGroundSurface(bx, NPC.Bottom.Y - 40f) - 20f;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(bx, by), Vector2.Zero,
                            ModContent.ProjectileType<AscendantBlastProjectile>(), GetProjectileDamage(50f), 3f, Main.myPlayer,
                            110f, 26f + k * 10f, 0f);
                    }
                }
            }

            if (Phase2)
            {
                int shard = ModContent.ProjectileType<StellarShardProjectile>();
                for (int i = 0; i < (Desperate ? 16 : 8); i++)
                {
                    Vector2 v = new Vector2(Main.rand.NextFloat(-6f, 6f), Main.rand.NextFloat(-12f, -7f));
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom + new Vector2(Main.rand.Next(-30, 31), -20f),
                        v, shard, shockDamage, 1f, Main.myPlayer);
                }
            }
        }

        // ---------------------------------------------------------------- C: Astral Dominion
        private const int DominionLaunchStart = 48;

        private int DominionFireGap() => Math.Max(5, 14 - (int)(DaybreakLevel * 5f) - (Phase2 ? 2 : 0) - (Desperate ? 3 : 0));

        private void DominionAI(Player player, bool server, float spd)
        {
            int c = hTimer;
            int fireGap = DominionFireGap();
            const int spawnStart = 6;
            const int spawnGap = 6;
            const int aimLead = 12;
            int endTick = DominionLaunchStart + (AscendantBladeProjectile.BladeCount - 1) * fireGap + 30;

            NPC.noGravity = true;
            NPC.damage = ContactDamage(0.5f);
            FaceTarget(player);

            // Hover above and to the side of the target.
            Vector2 anchor = new Vector2(player.Center.X + (NPC.Center.X < player.Center.X ? -1f : 1f) * 220f, player.Center.Y - 150f);
            Vector2 want = Vector2.Clamp((anchor - NPC.Center) * 0.06f, new Vector2(-9f * spd), new Vector2(9f * spd));
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, 0.2f);

            if (c == 2)
                SoundEngine.PlaySound(SoundID.Item29, NPC.Center);

            if (!server)
                return;

            int slot = (c - spawnStart) / spawnGap;
            if (c >= spawnStart && (c - spawnStart) % spawnGap == 0 && slot < AscendantBladeProjectile.BladeCount)
            {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero,
                    ModContent.ProjectileType<AscendantBladeProjectile>(), GetProjectileDamage(48f), 0f, Main.myPlayer,
                    NPC.whoAmI, slot, 0f);
            }

            for (int k = 0; k < AscendantBladeProjectile.BladeCount; k++)
            {
                int launchAt = DominionLaunchStart + k * fireGap;
                if (c == launchAt - aimLead)
                    SetBladeMode(k, 1f);
                if (c == launchAt)
                    LaunchBlade(k, player, spd);
            }

            // Phase 2: a slow double spiral of orbs layered over the blade volley.
            if (Phase2 && c >= DominionLaunchStart && c <= endTick - 20 && c % (Desperate ? 3 : 5) == 0)
            {
                float angle = (c - DominionLaunchStart) * 0.24f;
                int orb = ModContent.ProjectileType<StellarOrbProjectile>();
                int damage = GetProjectileDamage(28f);
                Vector2 core = HumanoidCore(NPC);
                int arms = Desperate ? 4 : 2;
                for (int s = 0; s < arms; s++)
                {
                    Vector2 v = (angle + s * MathHelper.TwoPi / arms).ToRotationVector2() * 5.2f * Math.Min(spd, 1.5f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), core, v, orb, damage, 1f, Main.myPlayer);
                }
            }

            if (c >= endTick)
                EndHumanoidAttack();
        }

        private Projectile FindBlade(int slot)
        {
            int type = ModContent.ProjectileType<AscendantBladeProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (p.active && p.type == type && (int)p.ai[0] == NPC.whoAmI && (int)p.ai[1] == slot && p.ai[2] < 2f)
                    return p;
            }
            return null;
        }

        private void SetBladeMode(int slot, float mode)
        {
            Projectile p = FindBlade(slot);
            if (p == null)
                return;
            p.ai[2] = mode;
            p.netUpdate = true;
        }

        private void LaunchBlade(int slot, Player player, float spd)
        {
            Projectile p = FindBlade(slot);
            if (p == null)
                return;

            Vector2 toTarget = (player.Center + player.velocity * 9f - p.Center).SafeNormalize(Vector2.UnitX * NPC.direction);
            float angle = toTarget.ToRotation();
            if (Phase2)
            {
                // Phase 2: alternating fan offsets so the volley sweeps instead of stacking on one line.
                angle += (slot % 2 == 0 ? 1f : -1f) * (0.12f + 0.05f * slot);
            }

            p.velocity = angle.ToRotationVector2() * Math.Min(14.5f * spd, 21f);
            p.ai[2] = 2f;
            p.netUpdate = true;
        }

        // ---------------------------------------------------------------- D: Absolute Supernova
        private const int SupernovaRise = 18;
        private const float SupernovaRadius = 240f;

        private int SupernovaCharge() => Math.Max(40, 82 - (int)(DaybreakLevel * 22f) - (Desperate ? 16 : 0));

        private void SupernovaAI(Player player, bool server)
        {
            int charge = SupernovaCharge();
            int boom = SupernovaRise + charge;
            int waves = Desperate ? 5 : (Phase2 ? 3 : 1);
            int waveGap = Desperate ? 13 : 18;
            int c = hTimer;

            NPC.damage = ContactDamage(0.4f);
            NPC.noGravity = flyMode || c < boom + 4;
            Vector2 core = HumanoidCore(NPC);

            if (c < boom)
            {
                NPC.velocity.X *= 0.85f;
                NPC.velocity.Y = c < SupernovaRise ? -3.4f : NPC.velocity.Y * 0.8f;

                float p = MathHelper.Clamp((c - SupernovaRise) / (float)charge, 0f, 1f);
                if (c == 2)
                    SoundEngine.PlaySound(SoundID.Item29, NPC.Center);
                if (c > SupernovaRise && c % 3 == 0)
                {
                    Vector2 pos = core + Main.rand.NextVector2CircularEdge(150f, 150f);
                    Dust d = Dust.NewDustPerfect(pos, DustID.BlueCrystalShard, (core - pos) * 0.09f, 80, default, 1.2f + p);
                    d.noGravity = true;
                }
                Lighting.AddLight(core, 0.5f + p, 0.9f + p * 0.5f, 1.4f);

                if (c == SupernovaRise && server)
                {
                    // The warning circle is a harmless projectile that detonates exactly when the charge ends.
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), core, Vector2.Zero,
                        ModContent.ProjectileType<AscendantBlastProjectile>(), GetProjectileDamage(72f), 6f, Main.myPlayer,
                        SupernovaRadius, charge, 1f);
                }
            }
            else
            {
                NPC.velocity.X *= 0.9f;
            }

            if (c == boom)
            {
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
                CometShake.Punch(core, 7f, 7f, 30, 1800f, "AscendantSupernova");
            }

            if (server)
            {
                for (int w = 0; w < waves; w++)
                {
                    if (c == boom + w * waveGap)
                        SpawnRadialWave(w, core);
                }

                if (c >= boom + (waves - 1) * waveGap + 30)
                    EndHumanoidAttack();
            }
        }

        // 24 spokes with a small gap between orbs. Every wave is rotated by half a step, so players
        // must shift to the new gap: the "additional shockwave waves" of Phase 2.
        private void SpawnRadialWave(int wave, Vector2 core)
        {
            int count = Desperate ? 32 : 24;
            float offset = (wave % 2 == 0 ? 0f : MathHelper.Pi / count) + wave * 0.05f;
            float speed = (5.6f + wave * 0.5f) * Math.Min(HumanoidSpeed, 1.5f);
            int damage = GetProjectileDamage(38f);
            int orb = ModContent.ProjectileType<StellarOrbProjectile>();
            for (int i = 0; i < count; i++)
            {
                float a = MathHelper.TwoPi * i / count + offset;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), core, a.ToRotationVector2() * speed, orb, damage, 1f, Main.myPlayer);
            }
        }

        // ---------------------------------------------------------------- E: End of Eternity
        private const int EternitySpawnTick = 12;

        private int EternityTelegraph() => Math.Max(64, 104 - (int)(DaybreakLevel * 28f) - (Desperate ? 14 : 0));

        private void EternityAI(Player player, bool server)
        {
            int tele = EternityTelegraph();
            int c = hTimer;
            int fireTick = EternitySpawnTick + tele;

            NPC.noGravity = true;
            NPC.damage = ContactDamage(0.3f);
            NPC.velocity.X *= 0.85f;
            NPC.velocity.Y = c < 30 ? -3.5f : NPC.velocity.Y * 0.8f;
            FaceTarget(player);

            if (c == EternitySpawnTick)
            {
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
                CometShake.Punch(NPC.Center, 4f, 5f, 24, 2000f, "EternityRaise");
                if (server)
                {
                    int type = ModContent.ProjectileType<AscendantEternityProjectile>();
                    int damage = GetProjectileDamage(85f);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, type, damage, 8f, Main.myPlayer,
                            side, NPC.whoAmI, tele);
                    }
                }
            }

            if (c >= EternitySpawnTick && c < fireTick)
            {
                AscendantPresentation.SetWarning((c - EternitySpawnTick) / 30f);
                if (c % 2 == 0)
                {
                    Vector2 sword = NPC.Center + new Vector2(NPC.direction * 24f, -90f);
                    Dust d = Dust.NewDustPerfect(sword + Main.rand.NextVector2Circular(8f, 40f), DustID.BlueTorch,
                        new Vector2(0f, -3f), 80, default, 1.4f);
                    d.noGravity = true;
                }
            }

            if (c == fireTick)
                CometShake.Punch(NPC.Center, 5f, 6f, 30, 2200f, "EternitySlash");

            // Echo: while the first wall is still sweeping, new walls are drawn in from the far edges of the arena
            // and close in on the player. Each one gets a fresh safe lane, so the player must keep reading the lane.
            bool echo = Phase2 || Desperate;
            int echoTick = fireTick + 34;
            if (echo && server && (c == echoTick || (Desperate && c == echoTick + 50)))
            {
                int type = ModContent.ProjectileType<AscendantEternityProjectile>();
                int damage = GetProjectileDamage(85f);
                int echoTele = Desperate ? 40 : 50;
                bool second = c != echoTick;
                for (int side = -1; side <= 1; side += 2)
                {
                    if (!second && side != (NPC.direction >= 0 ? -1 : 1) && !Desperate)
                        continue; // Phase 2: a single echo, from the side the boss is not facing
                    Vector2 spawn = new Vector2(player.Center.X + side * 980f, player.Center.Y);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), spawn, Vector2.Zero, type, damage, 8f, Main.myPlayer,
                        -side, NPC.whoAmI, echoTele);
                }
            }

            int lastTick = fireTick + 90 + 18 + (echo ? 70 : 0) + (Desperate ? 50 : 0);
            if (server && c >= lastTick)
                EndHumanoidAttack();
        }

        // ---------------------------------------------------------------- first-encounter withdrawal
        private void BeginWithdraw()
        {
            hState = HumanoidState.Withdraw;
            prevHState = HumanoidState.Withdraw;
            hTimer = 0;
            NPC.netUpdate = true;
            ClearBossProjectiles(); // server copy; clients clear when they see the state change
        }

        private void WithdrawAI(bool server)
        {
            NPC.damage = 0;
            NPC.velocity.X *= 0.8f;
            if (flyMode)
                NPC.velocity.Y *= 0.8f;
            int c = hTimer;
            Vector2 core = HumanoidCore(NPC);

            if (c == 1)
            {
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
                if (server)
                    Announce("Mods.CelestialArsenal.Messages.AscendantWithdrawing", AnnounceColor);
            }

            // Rift opens beside the boss, then pulls it in.
            Vector2 rift = NPC.Center + new Vector2(NPC.direction * 34f, -4f);
            if (c % 2 == 0)
            {
                Dust d = Dust.NewDustPerfect(rift + new Vector2(Main.rand.NextFloat(-6f, 6f), Main.rand.NextFloat(-70f, 70f)),
                    DustID.PurpleTorch, new Vector2(0f, Main.rand.NextFloat(-1f, 1f)), 90, default, 1.4f);
                d.noGravity = true;
            }
            if (c > 60 && c % 2 == 0)
            {
                Dust d = Dust.NewDustPerfect(core + Main.rand.NextVector2Circular(40f, 50f), DustID.BlueCrystalShard,
                    (rift - core) * 0.08f, 90, default, 1.2f);
                d.noGravity = true;
            }
            Lighting.AddLight(rift, 0.6f, 0.4f, 1f);

            if (c >= 150 && server)
            {
                // The boss is NOT killed: no OnKill, no loot, no downed flag. It simply leaves.
                DownedBossSystem.ascendantEncounterResolved = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
                Announce("Mods.CelestialArsenal.Messages.AscendantWithdrew", AnnounceColor);
                SoundEngine.PlaySound(SoundID.Item107, NPC.Center);
                ClearBossProjectiles();
                NPC.active = false;
                NPC.netUpdate = true;
            }
        }
    }
}

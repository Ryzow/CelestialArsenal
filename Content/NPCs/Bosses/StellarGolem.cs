using System;
using System.IO;
using Microsoft.Xna.Framework;
using ReLogic.Content;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Relics;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    // Boss pre-Hardmode. Sprite MODULAR: tubuhnya dipecah jadi 8 bagian (kepala, torso, 2 bahu, 2 lengan bawah, 2 kaki)
    // dan digerakkan lewat kode, jadi animasinya tidak terbatas pada frame gambar.
    // Texture: StellarGolem.png (gambar utuh), StellarGolemPart_*.png dan StellarGolemPart_*_P2.png (fase 2).
    // Shared body / AI for BOTH bosses. The concrete bosses live in StellarGolem.Variants.cs:
    //   StellarGolem           - the Colossal Stellar Golem (night boss).
    //   StellarGolemAscendant  - the Humanoid Ascendant (its own boss, summoned with the Ascendant Sigil).
    public abstract partial class StellarGolemBase : ModNPC
    {
        /// <summary>True for StellarGolemAscendant, false for the Colossal Stellar Golem.</summary>
        protected abstract bool IsAscendantBoss { get; }

        public override string BossHeadTexture => Texture + "_BossHead";
        // ---------------- state (NPC.ai[0]) ----------------
        private const int StateSpawn = 0;
        private const int StateWalk = 1;
        private const int StateSlam = 2;
        private const int StateBeam = 3;
        private const int StateOrbs = 4;
        private const int StateTransition = 5;
        private const int StateBasicAttack = 6;
        private const int StateDying = 7;
        private const int StateMeteorRain = 9;
        private const int StateNova = 10;
        private const int StateDespawn = 11;
        private const int StateSpikeWave = 12;       // duri kristal menjalar ke dua arah
        private const int StateShardSpiral = 13;     // pusaran peluru berputar dari inti
        private const int StateStarfallCurtain = 14; // tirai bintang jatuh dengan celah aman (fase 2)
        private const int StateOrbCage = 15;         // sangkar bola yang menyempit di sekitar player (fase 2)
        private const int StateTripleRush = 16;      // tiga terjangan beruntun (fase 2)
        private const float BodyScale = 1.15f;

        private ref float State => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        private ref float LastAttack => ref NPC.ai[3];
        private bool Phase2 => NPC.ai[2] >= 1f;

        private float visualTime;
        private float walkPhase;
        private int hurtTimer;
        // Daybreak enrage is independent from ai[2], which remains reserved for Phase 2.
        private bool DaybreakEnraged;
        private int DaybreakTicks;
        private float RawDaybreakLevel => MathHelper.Clamp(DaybreakTicks / 54000f, 0f, 1f);
        // Effective enrage level (0..1). Same linear daytime ramp as before; during the first Ascendant
        // survival encounter it starts at 50% so the boss is overwhelming from the first second.
        private float DaybreakLevel => (Form == FormHumanoid && survivalEvent)
            ? 0.5f + 0.5f * RawDaybreakLevel
            : RawDaybreakLevel;
        // Targets: up to 2.75x damage, +30 defense, 1.6x speed at full enrage.
        private float EnrageDamageMultiplier => 1f + DaybreakLevel * 1.75f;
        private float EnrageSpeedMultiplier => 1f + DaybreakLevel * 0.6f;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(DaybreakEnraged);
            writer.Write(DaybreakTicks);
            WriteAscendantState(writer);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            DaybreakEnraged = reader.ReadBoolean();
            DaybreakTicks = reader.ReadInt32();
            ReadAscendantState(reader);
        }

        private int GetProjectileDamage(float baseDamage)
        {
            return (int)(NPC.GetAttackDamage_ForProjectiles(baseDamage, baseDamage) * EnrageDamageMultiplier * FormDamageMult);
        }

        // ---------------- data rig (koordinat pada gambar 125x124) ----------------
        private struct PartDef
        {
            public string Name;
            public Vector2 Rest;   // pojok kiri atas bagian pada gambar utuh
            public Vector2 Pivot;  // titik putar (sendi) pada gambar utuh
            public PartDef(string name, Vector2 rest, Vector2 pivot) { Name = name; Rest = rest; Pivot = pivot; }
        }

        private const int LegL = 0, LegR = 1, Torso = 2, Head = 3, ForeL = 4, ForeR = 5, ShoulderL = 6, ShoulderR = 7;

        private static readonly PartDef[] Defs =
        {
            // Legs include a 12px hip extension hidden under the torso, so they never separate from the body.
            new PartDef("LegL",      new Vector2(28, 59), new Vector2(50, 70)),
            new PartDef("LegR",      new Vector2(67, 68), new Vector2(80, 74)),
            new PartDef("Torso",     new Vector2(35, 26), new Vector2(65, 76)),
            new PartDef("Head",      new Vector2(48, 7),  new Vector2(66, 26)),
            new PartDef("ForearmL",  new Vector2(7, 43),  new Vector2(31, 46)),
            new PartDef("ForearmR",  new Vector2(95, 43), new Vector2(98, 46)),
            new PartDef("ShoulderL", new Vector2(24, 17), new Vector2(42, 34)),
            new PartDef("ShoulderR", new Vector2(83, 19), new Vector2(89, 35)),
        };

        private static readonly Vector2 Hip = new Vector2(65f, 76f);
        private static readonly Vector2 CoreFrame = new Vector2(65f, 44f);
        private static readonly Vector2 FeetAnchor = new Vector2(65f, 118f);

        // Posisi inti di dada (dipakai oleh sinar dan peluru)
        public static Vector2 CorePosition(NPC npc) =>
            npc.ModNPC is StellarGolemBase g && g.Form == FormHumanoid
                ? HumanoidCore(npc)
                : npc.Bottom + (CoreFrame - FeetAnchor);

        private struct Pose
        {
            public float Lean, Bob, Head, ShL, ShR, ForeL, ForeR, LegL, LegR, Glow;
            public float StepL, StepR, LiftL, LiftR;   // foot slide / lift (frame pixels) so steps look like steps
            public Vector2 Shake;
        }

        public override void SetStaticDefaults()
    {
        Main.npcFrameCount[Type] = 1;
        NPCID.Sets.MPAllowedEnemies[Type] = true;
        NPCID.Sets.BossBestiaryPriority.Add(Type);
    }

    public override void BossHeadSlot(ref int index)
    {
        // This slot is used by the boss icon on the map and in the boss health UI.
        index = ModContent.GetModBossHeadSlot(BossHeadTexture);
    }

        public override void BossHeadRotation(ref float rotation)
        {
            rotation = NPC.rotation;
        }

        public override void BossHeadSpriteEffects(ref SpriteEffects spriteEffects)
        {
            spriteEffects = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        }
        public override void SetDefaults()
        {
            NPC.width = 78;
            NPC.height = 120;
            NPC.damage = 68;
            NPC.defense = 20;
            NPC.lifeMax = 6800;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.boss = true;
            NPC.BossBar = IsAscendantBoss
                ? ModContent.GetInstance<AscendantBossBar>()
                : ModContent.GetInstance<StellarGolemBossBar>();
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.lavaImmune = true;
            NPC.npcSlots = 10f;
            NPC.value = IsAscendantBoss ? Item.buyPrice(gold: 25) : Item.buyPrice(gold: 5);
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.buffImmune[BuffID.Confused] = true;
            NPC.buffImmune[BuffID.OnFire] = true;
            Music = IsAscendantBoss ? MusicID.LunarBoss : MusicID.Boss2;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.8f * bossAdjustment);
            NPC.damage = (int)(NPC.damage * 0.7f);
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            if (IsAscendantBoss)
            {
                // Ascendant rewards. A first-encounter withdrawal never reaches this code (the NPC is deactivated, not killed).
                LeadingConditionRule ascendant = new LeadingConditionRule(new AscendantKillCondition());
                ascendant.OnSuccess(ItemDropRule.Common(ModContent.ItemType<AscendantStarCore>(), 1, 1, 1));
                ascendant.OnSuccess(ItemDropRule.Common(ModContent.ItemType<FragmentsOfEternity>(), 1, 6, 10));
                ascendant.OnSuccess(ItemDropRule.BossBag(ModContent.ItemType<AscendantTreasureBag>()));
                ascendant.OnSuccess(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<AscendantRelic>()));
                LeadingConditionRule ascendantNormal = new LeadingConditionRule(new Conditions.NotExpert());
                ascendantNormal.OnSuccess(ItemDropRule.Common(ModContent.ItemType<AstralVerdict>(), 10));   // 10%
                ascendantNormal.OnSuccess(ItemDropRule.Common(ModContent.ItemType<AscendantMantle>(), 100, 1, 1)); // 1%
                ascendant.OnSuccess(ascendantNormal);
                npcLoot.Add(ascendant);
                return;
            }

            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<StellarTreasureBag>()));
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<StellarGolemRelic>()));

            // Mode normal: drop langsung
            LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
            notExpert.OnSuccess(ItemDropRule.OneFromOptions(1,
                ModContent.ItemType<AethelredGreatblade>(),
                ModContent.ItemType<StellarCoreStaff>(),
                ModContent.ItemType<StellarChakram>()));
            notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<HeartOfTheGolem>(), 3));
            notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<StellarCore>(), 1, 6, 9));
            npcLoot.Add(notExpert);

            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StellarGolemTrophy>(), 10));
        }

        public override void OnKill()
        {
            if (!IsAscendantBoss)
            {
                NPC.SetEventFlagCleared(ref DownedBossSystem.downedStellarGolem, -1);
                return;
            }

            if (Form == FormHumanoid)
            {
                bool changed = !DownedBossSystem.downedAscendant || !DownedBossSystem.ascendantEncounterResolved;
                DownedBossSystem.downedAscendant = true;
                DownedBossSystem.ascendantEncounterResolved = true;
                if (changed && Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }

        public override bool CheckDead()
        {
            // Jangan langsung mati: mainkan animasi hancur dulu
            if (State == StateDying)
                return true;

            // Never die during the transformation: restore the HP it had at sunrise.
            if (Form == FormTransforming)
            {
                NPC.life = Math.Max(1, savedLife);
                NPC.netUpdate = true;
                return false;
            }

            NPC.noGravity = false;
            State = StateDying;
            Timer = 0;
            NPC.life = 1;
            NPC.dontTakeDamage = true;
            NPC.velocity.X = 0f;
            NPC.netUpdate = true;
            return false;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            hurtTimer = 8;
            for (int i = 0; i < 4; i++)
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.BlueCrystalShard,
                    hit.HitDirection * 2f, -2f, 100, default, 1.2f);
                d.noGravity = true;
            }
        }

        // ================================================================ AI
        public override void AI()
        {
            visualTime++;
            if (hurtTimer > 0)
                hurtTimer--;

            SyncFormState();
            drawFacing = MathHelper.Lerp(drawFacing == 0f ? NPC.direction : drawFacing, NPC.direction == 0 ? 1 : NPC.direction, 0.3f);

            // gravitasi (humanoid hover states set noGravity)
            if (!NPC.noGravity && NPC.velocity.Y < 12f)
                NPC.velocity.Y += 0.35f;

            bool server = Main.netMode != NetmodeID.MultiplayerClient;

            if (State == StateDying)
            {
                DyingAI(server);
                return;
            }

            // Pick a living target explicitly. TargetClosest can otherwise leave the boss
            // following a dead player in edge cases (especially when several players die).
            int livingTarget = FindClosestLivingPlayer();
            if (livingTarget < 0)
            {
                BeginDespawn(server);
                DespawnAI(server);
                return;
            }
            if (NPC.target != livingTarget)
            {
                NPC.target = livingTarget;
                NPC.netUpdate = true;
            }
            Player player = Main.player[livingTarget];

            if (State == StateDespawn)
            {
                DespawnAI(server);
                return;
            }

            // The encounter persists after sunrise. Enrage ramps through the day instead
            // of despawning, and its state is synchronized without touching Phase 2 AI.
            if (Main.dayTime && server && !DaybreakEnraged)
            {
                DaybreakEnraged = true;
                DaybreakTicks = 0;
                NPC.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            }
            if (DaybreakEnraged && Main.dayTime && server)
            {
                DaybreakTicks = Math.Min(DaybreakTicks + 1, 54000);
                if (DaybreakTicks % 60 == 0)
                    NPC.netUpdate = true;
            }

            // Daybreak with the Golem still alive: it cracks open (same cinematic as before). At the moment the body
            // bursts, the Golem silently hands over to the Ascendant, a completely different boss that merely
            // looks like the same one (see HandOffToAscendant).
            if (!IsAscendantBoss && Main.dayTime && server && Form == FormColossal && CanBeginTransformation())
                BeginTransformation();

            // A summoned Ascendant (Ascendant Sigil) rises from a cracked husk on its first tick.
            // A handed-over one (ai[3] == 1) skips straight to the burst, so the swap is seamless.
            if (IsAscendantBoss && server && !riseStarted && Form == FormColossal)
            {
                riseStarted = true;
                BeginTransformation();
                if (NPC.ai[3] == 1f)
                    formTimer = XBreak - 1;
            }

            NPC.defense = NPC.defDefense + (int)(DaybreakLevel * 30f) + (Form == FormHumanoid ? 44 + (Phase2 ? 10 : 0) + (Desperate ? 16 : 0) : 0);
            Lighting.AddLight(CorePosition(NPC), 0.2f, 0.7f, 1f);
            NPC.damage = (int)(NPC.defDamage * (Phase2 ? 1.3f : 1f) * EnrageDamageMultiplier);

            // masuk fase 2 saat HP di bawah 50%
            if (!Phase2 && State != StateTransition && Form != FormTransforming && NPC.life <= NPC.lifeMax * 0.5f && server)
            {
                State = StateTransition;
                Timer = 0;
                NPC.netUpdate = true;
            }

            if (Form == FormTransforming)
            {
                TransformAI(server);
                return;
            }
            if (Form == FormHumanoid && State == StateWalk)
            {
                HumanoidAI(player, server);
                return;
            }

            switch ((int)State)
            {
                case StateSpawn: SpawnAI(server); break;
                case StateWalk: WalkAI(player, server); break;
                case StateSlam: SlamAI(player, server); break;
                case StateBeam: BeamAI(player, server); break;
                case StateOrbs: OrbsAI(player, server); break;
                case StateTransition: TransitionAI(server); break;
                case StateBasicAttack: BasicAttackAI(player, server); break;
                case StateMeteorRain: MeteorRainAI(player, server); break;
                case StateNova: NovaAI(player, server); break;
                case StateSpikeWave: SpikeWaveAI(player, server); break;
                case StateShardSpiral: ShardSpiralAI(player, server); break;
                case StateStarfallCurtain: StarfallCurtainAI(player, server); break;
                case StateOrbCage: OrbCageAI(player, server); break;
                case StateTripleRush: TripleRushAI(player, server); break;
            }
        }

        private int FindClosestLivingPlayer()
        {
            int closest = -1;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player candidate = Main.player[i];
                if (!candidate.active || candidate.dead)
                    continue;
                float distance = Vector2.DistanceSquared(NPC.Center, candidate.Center);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    closest = i;
                }
            }
            return closest;
        }

        private void BeginDespawn(bool server)
        {
            if (State == StateDespawn || State == StateDying)
                return;

            State = StateDespawn;
            Timer = 0f;
            NPC.noGravity = false;
            NPC.dontTakeDamage = true;
            NPC.damage = 0;
            NPC.velocity = Vector2.Zero;
            NPC.netUpdate = true;
            if (server)
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
        }

        private void DespawnAI(bool server)
        {
            Timer++;
            NPC.dontTakeDamage = true;
            NPC.damage = 0;
            NPC.velocity *= 0.88f;

            // Pull the modular body into its core and dissolve it in a short starburst.
            if (Timer % 3f == 0f)
            {
                for (int i = 0; i < 4; i++)
                {
                    Vector2 pos = NPC.Center + Main.rand.NextVector2Circular(42f, 55f);
                    Vector2 velocity = (CorePosition(NPC) - pos).SafeNormalize(Vector2.Zero) * Main.rand.NextFloat(1.5f, 4f);
                    Dust d = Dust.NewDustPerfect(pos, DustID.BlueTorch, velocity, 90, default, Main.rand.NextFloat(1f, 1.6f));
                    d.noGravity = true;
                }
            }

            if (Timer == 1f)
                CometShake.Punch(NPC.Center, 3f, 4f, 18, 900f, "GolemDespawn");

            if (Timer >= 60f && server)
            {
                // Despawn is not a death: no loot, no kill flag, no death animation callback.
                NPC.active = false;
                NPC.netUpdate = true;
            }
        }

        private void SpawnAI(bool server)
        {
            NPC.dontTakeDamage = true;
            NPC.velocity.X = 0f;
            Timer++;
            if (Timer == 1)
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            if (Timer % 6 == 0)
                BurstDust(3, 2f);
            if (Timer >= 90)
            {
                NPC.dontTakeDamage = false;
                State = StateWalk;
                Timer = 0;
                if (server) NPC.netUpdate = true;
            }
        }

        private void WalkAI(Player player, bool server)
        {
            NPC.dontTakeDamage = false;
            NPC.damage = (int)(NPC.defDamage * (Phase2 ? 1.3f : 1f) * EnrageDamageMultiplier);
            float dx = player.Center.X - NPC.Center.X;
            float dir = Math.Sign(dx);
            if (dir != 0f)
                NPC.direction = NPC.spriteDirection = (int)dir;
            float max = (Phase2 ? 4.2f : 2.8f) * EnrageSpeedMultiplier;

            if (Math.Abs(dx) > 70f)
                NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X + dir * 0.18f, -max, max);
            else
                NPC.velocity.X *= 0.72f;

            // Jump toward elevated players or recover from walls/stalls. Avoid exact-zero Y checks.
            bool grounded = NPC.collideY || Math.Abs(NPC.velocity.Y) < 0.1f;
            if (grounded && (NPC.collideX || player.Center.Y < NPC.Center.Y - 120f || (Math.Abs(dx) > 260f && Timer > 35f)))
            {
                NPC.velocity.Y = (Phase2 ? -14.5f : -12f) * (1f + DaybreakLevel * 0.12f);
                NPC.velocity.X = MathHelper.Clamp(dx / 22f, -9.5f, 9.5f);
                NPC.netUpdate = true;
            }

            // Tidak ada jeda cooldown antar-serangan. Walk hanya dipakai untuk mengejar/
            // mengatur jarak, lalu langsung masuk ke serangan berikutnya.
            Timer++;
            if (Timer >= Math.Max(16f, (Phase2 ? 28f : 42f) - DaybreakLevel * 14f) && (grounded || Timer >= 68f) && server)
                StartNextAttack();
        }

        private void StartNextAttack()
        {
            int next;
            // Phase 1: slam, beam and meteor rain. Phase 2 adds orb barrage and nova.
            if (Main.rand.NextBool(5))
            {
                next = StateBasicAttack;
            }
            else
            {
                int[] pool = Phase2
                    ? new[] { StateSlam, StateBeam, StateOrbs, StateMeteorRain, StateNova,
                              StateSpikeWave, StateShardSpiral, StateStarfallCurtain, StateOrbCage, StateTripleRush }
                    : new[] { StateSlam, StateBeam, StateMeteorRain, StateSpikeWave, StateShardSpiral };
                do
                {
                    next = pool[Main.rand.Next(pool.Length)];
                } while (next == (int)LastAttack && pool.Length > 1);
                LastAttack = next;
            }

            State = next;
            Timer = 0f;
            NPC.localAI[0] = 0f;
            NPC.velocity.X *= 0.35f;
            NPC.netUpdate = true;
        }

        // Serangan biasa: ancang-ancang singkat lalu menerjang player.
        // Damage berasal dari kontak NPC, sehingga tidak membuat projectile tambahan.
        private void BasicAttackAI(Player player, bool server)
        {
            Timer++;
            NPC.dontTakeDamage = false;
            NPC.damage = 0; // contact damage is enabled only during the actual rush window

            float dx = player.Center.X - NPC.Center.X;
            if (Math.Abs(dx) > 1f)
                NPC.direction = NPC.spriteDirection = Math.Sign(dx);

            if (Timer < 18f)
            {
                NPC.velocity.X *= 0.75f;
            }
            else if (Timer == 18f)
            {
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
                NPC.damage = (int)(NPC.defDamage * (Phase2 ? 1.65f : 1.25f) * EnrageDamageMultiplier);
                NPC.velocity.X = NPC.direction * (Phase2 ? 13f : 10f) * EnrageSpeedMultiplier;
                for (int i = 0; i < 12; i++)
                {
                    Dust slash = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.BlueCrystalShard,
                        NPC.direction * Main.rand.NextFloat(2f, 6f), Main.rand.NextFloat(-3f, 1f), 80, default, 1.5f);
                    slash.noGravity = true;
                }
            }
            else if (Timer < 34f)
            {
                NPC.velocity.X *= 0.94f;
            }
            else
            {
                NPC.damage = (int)(NPC.defDamage * EnrageDamageMultiplier);
                EndAttack(server);
            }
        }

        private void EndAttack(bool server)
        {
            NPC.damage = (int)(NPC.defDamage * EnrageDamageMultiplier);
            if (server)
            {
                // Serangan berantai: tidak ada cooldown/idle panjang di antara pola serangan.
                StartNextAttack();
            }
            else
            {
                State = StateWalk;
                Timer = 0f;
            }
        }

        // Serangan A: Crystal Slam
        // Crystal Slam: lompat, jatuh menghentak tanah, lalu memunculkan duri kristal.
        // localAI[0] menandai impact agar tidak terpicu berulang kali saat masih menyentuh tanah.
        private void SlamAI(Player player, bool server)
        {
            Timer++;
            NPC.dontTakeDamage = false;

            // Ancang-ancang lalu lompatan yang jelas.
            if (Timer == 1f)
            {
                NPC.localAI[0] = 0f;
                // Aim the leap at the player's current position; keep enough lift for a readable arc.
                float targetDx = player.Center.X - NPC.Center.X;
                float flightTime = Phase2 ? 27f : 30f;
                NPC.velocity.X = MathHelper.Clamp(targetDx / flightTime, -8.5f, 8.5f);
                NPC.velocity.Y = Phase2 ? -15.5f : -13.5f;
                NPC.direction = NPC.spriteDirection = Math.Sign(targetDx) == 0 ? NPC.direction : Math.Sign(targetDx);
                SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
            }

            // Mid-flight steering keeps the leap aimed at the player instead of a fixed stale direction.
            if (Timer > 2f && Timer < 28f && NPC.localAI[0] == 0f)
            {
                float remaining = Math.Max(8f, 30f - Timer);
                float desiredX = MathHelper.Clamp((player.Center.X - NPC.Center.X) / remaining, -8.5f, 8.5f);
                NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, desiredX, 0.12f);
                if (Math.Abs(player.Center.X - NPC.Center.X) > 90f)
                    NPC.direction = NPC.spriteDirection = player.Center.X > NPC.Center.X ? 1 : -1;
            }

            // Commit to a fast downward slam after the apex.
            if (Timer >= 26f && NPC.velocity.Y > -1.5f && NPC.localAI[0] == 0f)
            {
                NPC.velocity.Y = Phase2 ? 21f : 17f;
                NPC.velocity.X = MathHelper.Clamp((player.Center.X - NPC.Center.X) * 0.045f, -9f, 9f);
            }

            // Trigger once on actual ground contact.
            if (Timer >= 25f && NPC.collideY && NPC.velocity.Y >= 0f && NPC.localAI[0] == 0f)
            {
                NPC.localAI[0] = 1f;
                NPC.velocity.X = 0f;
                SoundEngine.PlaySound(SoundID.Item14, NPC.Bottom);
                CometShake.Punch(NPC.Bottom, 12f, 8f, 30, 1800f, "GolemSlam");

                for (int i = 0; i < 32; i++)
                {
                    Vector2 velocity = new Vector2(Main.rand.NextFloat(-6f, 6f), Main.rand.NextFloat(-7f, -1.5f));
                    Dust d = Dust.NewDustPerfect(NPC.Bottom + new Vector2(Main.rand.Next(-54, 55), -4f), DustID.BlueCrystalShard,
                        velocity, 80, default, Main.rand.NextFloat(1.1f, 1.8f));
                    d.noGravity = true;
                }

                if (server)
                {
                    int damage = GetProjectileDamage(Phase2 ? 46f : 38f);
                    int spikeType = ModContent.ProjectileType<StellarCrystalSpikeProjectile>();
                    // Satu jalur duri menjalar dari kaki boss menuju posisi player, bukan spawn mendadak di bawah player.
                    // Beberapa duri diberi delay agar terlihat seperti gelombang yang merambat.
                    float direction = player.Center.X >= NPC.Center.X ? 1f : -1f;
                    float targetX = player.Center.X;
                    float startX = NPC.Center.X + direction * (NPC.width * 0.42f);
                    float groundY = FindGroundSurface(startX, NPC.Bottom.Y);
                    int spikeCount = Phase2 ? 6 : 4;
                    float spikeSpeed = Phase2 ? 10.5f : 8.2f;
                    for (int i = 0; i < spikeCount; i++)
                    {
                        Vector2 spawn = new Vector2(startX, groundY - 2f);
                        Vector2 velocity = new Vector2(direction * spikeSpeed, 0f);
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), spawn, velocity, spikeType, damage, 2f,
                            Main.myPlayer, targetX, i * (Phase2 ? 3f : 5f), groundY);
                    }

                    // Gelombang menjalar dan serpihan tambahan untuk fase dua.
                    // Gelombang menjalar dan serpihan tambahan untuk fase dua.
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float shockwaveGroundY = FindGroundSurface(NPC.Center.X, NPC.Bottom.Y);

                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            new Vector2(NPC.Center.X, shockwaveGroundY - 2f),
                            new Vector2(side * (Phase2 ? 10f : 7.5f), 0f),
                            ModContent.ProjectileType<StellarShockwaveProjectile>(),
                            damage,
                            2f,
                            Main.myPlayer
                        );
                    }

                    if (Phase2)
                    {
                        int shard = ModContent.ProjectileType<StellarShardProjectile>();
                        for (int i = 0; i < 10; i++)
                        {
                            Vector2 velocity = new Vector2(Main.rand.NextFloat(-6.5f, 6.5f), Main.rand.NextFloat(-12f, -7f));
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom + new Vector2(Main.rand.Next(-35, 36), -18f),
                                velocity, shard, damage, 1f, Main.myPlayer);
                        }
                    }
                }
            }

            // Recovery yang singkat, kemudian kembali ke AI berjalan.
            if (NPC.localAI[0] == 1f)
            {
                NPC.velocity.X *= 0.82f;
                if (Timer >= (Phase2 ? 43f : 49f))
                    EndAttack(server);
            }
            else if (Timer >= 100f)
            {
                // Failsafe jika arena tidak memiliki lantai yang bisa diinjak.
                EndAttack(server);
            }
        }

        private static float FindGroundSurface(float worldX, float fromY)
        {
            int tileX = Math.Clamp((int)(worldX / 16f), 10, Main.maxTilesX - 11);
            int startY = Math.Clamp((int)(fromY / 16f), 10, Main.maxTilesY - 40);
            for (int tileY = startY; tileY < Math.Min(startY + 40, Main.maxTilesY - 10); tileY++)
            {
                Tile tile = Main.tile[tileX, tileY];
                if (tile != null && tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType])
                    return tileY * 16f;
            }
            return fromY;
        }

        // Serangan B: Star Beam
        private void BeamAI(Player player, bool server)
        {
            Timer++;
            NPC.velocity.X *= 0.85f;

            if (Timer == 2)
            {
                SoundEngine.PlaySound(SoundID.Item15, NPC.Center);
                if (server)
                {
                    Vector2 core = CorePosition(NPC);
                    float angle = (player.Center - core).ToRotation();
                    float sweep = Phase2 ? (player.Center.X < NPC.Center.X ? -0.022f : 0.022f) : 0f;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), core, Vector2.Zero,
                        ModContent.ProjectileType<StellarBeamProjectile>(),
                        GetProjectileDamage(Phase2 ? 50f : 42f), 0f, Main.myPlayer, angle, NPC.whoAmI, sweep);
                }
            }

            if (Timer == StellarBeamProjectile.ChargeTime + 2)
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);

            if (Timer >= StellarBeamProjectile.ChargeTime + StellarBeamProjectile.FireTime + (Phase2 ? 4 : 10))
                EndAttack(server);
        }

        // Serangan C (fase 2): hujan bola bintang
        private void OrbsAI(Player player, bool server)
        {
            Timer++;
            NPC.velocity.X *= 0.85f;

            if (Timer >= 10 && Timer <= 82 && (Timer - 10f) % Math.Max(7, (Phase2 ? 12 : 18) - (int)(DaybreakLevel * 5f)) == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item9, NPC.Center);
                if (server)
                {
                    Vector2 core = CorePosition(NPC);
                    float baseAngle = (player.Center - core).ToRotation();
                    int count = Phase2 ? 7 : 5;
                    int damage = GetProjectileDamage(34f);
                    for (int i = 0; i < count; i++)
                    {
                        float a = baseAngle + (i - (count - 1) / 2f) * (Phase2 ? 0.24f : 0.20f);
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), core, a.ToRotationVector2() * (Phase2 ? 8.5f : 7f) * EnrageSpeedMultiplier,
                            ModContent.ProjectileType<StellarOrbProjectile>(), damage, 1f, Main.myPlayer);
                    }
                }
            }

            if (Timer >= (Phase2 ? 94 : 88))
                EndAttack(server);
        }

        // Serangan D: Meteor Rain. Fase 1 has a smaller, readable volley; phase 2
        // combines staggered aimed meteors with a wider falling spread.
        private void MeteorRainAI(Player player, bool server)
        {
            Timer++;
            NPC.velocity.X *= 0.88f;
            NPC.dontTakeDamage = false;

            if (Timer == 1f)
                SoundEngine.PlaySound(SoundID.Item8, NPC.Center);

            int interval = Math.Max(5, (Phase2 ? 8 : 12) - (int)(DaybreakLevel * 3f));
            if (Timer >= 12f && Timer <= (Phase2 ? 68f : 48f) && ((int)Timer - 12) % interval == 0 && server)
            {
                Vector2 target = player.Center;
                int count = Phase2 ? 3 : 2;
                int shardType = ModContent.ProjectileType<StellarShardProjectile>();
                int damage = GetProjectileDamage(Phase2 ? 38f : 30f);
                for (int i = 0; i < count; i++)
                {
                    float spread = (i - (count - 1) * 0.5f) * (Phase2 ? 76f : 92f);
                    float spawnY = MathHelper.Clamp(target.Y - (Phase2 ? 440f : 360f) - Main.rand.NextFloat(0f, 90f),
                        32f, Main.maxTilesY * 16f - 160f);
                    Vector2 spawn = new Vector2(MathHelper.Clamp(target.X + spread + Main.rand.NextFloat(-24f, 24f),
                        16f, Main.maxTilesX * 16f - 16f), spawnY);
                    Vector2 aim = new Vector2(target.X + Main.rand.NextFloat(-35f, 35f) - spawn.X, 0f);
                    Vector2 velocity = new Vector2(MathHelper.Clamp(aim.X * 0.012f, -3.5f, 3.5f), (Phase2 ? 7.5f : 6.5f) * EnrageSpeedMultiplier);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), spawn, velocity, shardType, damage, 1f, Main.myPlayer);
                }
                SoundEngine.PlaySound(SoundID.Item9, player.Center);
            }

            if (Timer >= (Phase2 ? 82f : 60f))
                EndAttack(server);
        }

        // Serangan E (fase 2): Nova ring. The warning ring gives the player a moment
        // to reposition, then stars fire in two rotating radial waves.
        private void NovaAI(Player player, bool server)
        {
            Timer++;
            NPC.velocity.X *= 0.82f;
            NPC.dontTakeDamage = false;

            Vector2 core = CorePosition(NPC);
            if (Timer <= 24f)
            {
                float pulse = 1f + 0.25f * (float)Math.Sin(Timer * 0.65f);
                Lighting.AddLight(core, 0.2f * pulse, 0.65f * pulse, 1f * pulse);
                if (Timer % 4f == 0f)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        float angle = MathHelper.TwoPi * i / 8f + Timer * 0.035f;
                        Dust d = Dust.NewDustPerfect(core + angle.ToRotationVector2() * 44f,
                            DustID.BlueTorch, angle.ToRotationVector2() * 1.5f, 100, default, 1.25f);
                        d.noGravity = true;
                    }
                }
            }
            else if ((Timer == 25f || Timer == 43f) && server)
            {
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
                int count = Timer == 25f ? 12 : 16;
                float rotation = Timer == 25f ? 0f : MathHelper.Pi / count;
                int damage = GetProjectileDamage(42f);
                int orbType = ModContent.ProjectileType<StellarOrbProjectile>();
                for (int i = 0; i < count; i++)
                {
                    float angle = MathHelper.TwoPi * i / count + rotation;
                    Vector2 velocity = angle.ToRotationVector2() * (Timer == 25f ? 6.2f : 7.2f) * EnrageSpeedMultiplier;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), core, velocity, orbType, damage, 1f, Main.myPlayer);
                }
            }

            if (Timer >= 62f)
                EndAttack(server);
        }

        // ================= Serangan tambahan (v0.4.0) =================
        private float curtainSafeX;

        // Serangan F: Spike Wave. Menghentak tanah, duri kristal menjalar ke KIRI dan KANAN sekaligus.
        private void SpikeWaveAI(Player player, bool server)
        {
            Timer++;
            NPC.dontTakeDamage = false;
            NPC.velocity.X *= 0.8f;

            if (Timer < 22f && (int)Timer % 3 == 0)
            {
                Dust d = Dust.NewDustPerfect(NPC.Bottom + new Vector2(Main.rand.Next(-50, 51), -4f),
                    DustID.BlueCrystalShard, new Vector2(0f, -Main.rand.NextFloat(1f, 3f)), 80, default, 1.3f);
                d.noGravity = true;
            }

            if (Timer == 22f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Bottom);
                CometShake.Punch(NPC.Bottom, 9f, 6f, 24, 1500f, "GolemSpikeWave");
                if (server)
                {
                    int damage = GetProjectileDamage(Phase2 ? 44f : 36f);
                    int spikeType = ModContent.ProjectileType<StellarCrystalSpikeProjectile>();
                    int count = Phase2 ? 7 : 5;
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float startX = NPC.Center.X + side * NPC.width * 0.42f;
                        float groundY = FindGroundSurface(startX, NPC.Bottom.Y);
                        for (int i = 0; i < count; i++)
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(startX, groundY - 2f),
                                new Vector2(side * (Phase2 ? 10f : 8f), 0f), spikeType, damage, 2f, Main.myPlayer,
                                NPC.Center.X + side * 760f, i * 4f, groundY);
                    }
                }
            }

            if (Timer >= (Phase2 ? 56f : 64f))
                EndAttack(server);
        }

        // Serangan G: Shard Spiral. Inti memutar pusaran peluru; pemain harus bergerak mengikuti celahnya.
        private void ShardSpiralAI(Player player, bool server)
        {
            Timer++;
            NPC.dontTakeDamage = false;
            NPC.velocity.X *= 0.85f;

            Vector2 core = CorePosition(NPC);
            Lighting.AddLight(core, 0.3f, 0.8f, 1.2f);

            int arms = Phase2 ? 4 : 3;
            int period = Math.Max(3, 5 - (int)(DaybreakLevel * 2f));
            if (Timer >= 16f && Timer <= 112f && ((int)Timer - 16) % period == 0)
            {
                if (Timer == 16f)
                    SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
                if (server)
                {
                    int damage = GetProjectileDamage(Phase2 ? 32f : 27f);
                    int orbType = ModContent.ProjectileType<StellarOrbProjectile>();
                    float spin = (Timer - 16f) * 0.105f * (Phase2 && NPC.whoAmI % 2 == 0 ? -1f : 1f);
                    for (int k = 0; k < arms; k++)
                    {
                        float a = spin + MathHelper.TwoPi * k / arms;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), core, a.ToRotationVector2() * 5.6f * EnrageSpeedMultiplier,
                            orbType, damage, 1f, Main.myPlayer);
                    }
                }
            }

            if (Timer >= 124f)
                EndAttack(server);
        }

        // Serangan H (fase 2): Starfall Curtain. Bintang jatuh di seluruh arena kecuali satu celah aman.
        private void StarfallCurtainAI(Player player, bool server)
        {
            Timer++;
            NPC.dontTakeDamage = false;
            NPC.velocity.X *= 0.85f;

            if (Timer == 1f)
            {
                curtainSafeX = player.Center.X;
                SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
            }

            const float step = 96f;
            const float safeHalf = 76f;

            // Peringatan: debu naik di kolom yang berbahaya
            if (Timer >= 4f && Timer < 34f && (int)Timer % 2 == 0)
            {
                for (int i = -9; i <= 9; i++)
                {
                    float x = curtainSafeX + i * step;
                    if (Math.Abs(x - curtainSafeX) < safeHalf)
                        continue;
                    Dust d = Dust.NewDustPerfect(new Vector2(x, player.Center.Y - 280f + Main.rand.NextFloat(-60f, 60f)),
                        DustID.BlueTorch, new Vector2(0f, 1.5f), 100, default, 1.1f);
                    d.noGravity = true;
                }
            }

            if ((Timer == 34f || Timer == 64f) && server)
            {
                SoundEngine.PlaySound(SoundID.Item9, player.Center);
                int damage = GetProjectileDamage(36f);
                int shardType = ModContent.ProjectileType<StellarShardProjectile>();
                float offset = Timer == 34f ? 0f : step * 0.5f;
                float topY = MathHelper.Clamp(player.Center.Y - 520f, 32f, Main.maxTilesY * 16f - 160f);
                for (int i = -9; i <= 9; i++)
                {
                    float x = curtainSafeX + i * step + offset;
                    if (Math.Abs(x - curtainSafeX) < safeHalf)
                        continue;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        new Vector2(MathHelper.Clamp(x, 16f, Main.maxTilesX * 16f - 16f), topY),
                        new Vector2(0f, 8.2f * EnrageSpeedMultiplier), shardType, damage, 1f, Main.myPlayer);
                }
            }

            if (Timer >= 92f)
                EndAttack(server);
        }

        // Serangan I (fase 2): Orb Cage. Cincin bola menyempit di sekitar player; ada celah untuk kabur.
        private void OrbCageAI(Player player, bool server)
        {
            Timer++;
            NPC.dontTakeDamage = false;
            NPC.velocity.X *= 0.85f;

            const float radius = 340f;
            const int count = 18;

            if (Timer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item15, NPC.Center);
                curtainSafeX = Main.rand.NextFloat(MathHelper.TwoPi);   // dipakai sebagai sudut celah
            }

            if (Timer < 26f && (int)Timer % 3 == 0)
            {
                for (int i = 0; i < count; i++)
                {
                    float a = MathHelper.TwoPi * i / count;
                    Dust d = Dust.NewDustPerfect(player.Center + a.ToRotationVector2() * radius,
                        DustID.BlueTorch, Vector2.Zero, 100, default, 1.2f);
                    d.noGravity = true;
                }
            }

            if (Timer == 26f && server)
            {
                SoundEngine.PlaySound(SoundID.Item122, player.Center);
                int damage = GetProjectileDamage(36f);
                int orbType = ModContent.ProjectileType<StellarOrbProjectile>();
                float gap = Main.rand.NextFloat(MathHelper.TwoPi);
                Vector2 center = player.Center;
                for (int i = 0; i < count; i++)
                {
                    float a = MathHelper.TwoPi * i / count;
                    float diff = Math.Abs(MathHelper.WrapAngle(a - gap));
                    if (diff < 0.42f)
                        continue;   // celah sekitar 2 bola
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), center + a.ToRotationVector2() * radius,
                        -a.ToRotationVector2() * 3.3f * EnrageSpeedMultiplier, orbType, damage, 1f, Main.myPlayer);
                }
            }

            if (Timer >= 78f)
                EndAttack(server);
        }

        // Serangan J (fase 2): Triple Rush. Tiga terjangan beruntun, masing-masing dengan ancang-ancang.
        private void TripleRushAI(Player player, bool server)
        {
            Timer++;
            NPC.dontTakeDamage = false;
            NPC.damage = 0;

            int segment = (int)((Timer - 1f) / 42f);
            float t = (Timer - 1f) % 42f;

            if (segment >= 3)
            {
                NPC.damage = (int)(NPC.defDamage * EnrageDamageMultiplier);
                EndAttack(server);
                return;
            }

            if (t < 18f)
            {
                float dx = player.Center.X - NPC.Center.X;
                if (Math.Abs(dx) > 1f)
                    NPC.direction = NPC.spriteDirection = Math.Sign(dx);
                NPC.velocity.X *= 0.7f;
                if (t == 1f)
                    SoundEngine.PlaySound(SoundID.Item15, NPC.Center);
                if ((int)t % 3 == 0)
                {
                    Dust d = Dust.NewDustPerfect(NPC.Center + new Vector2(NPC.direction * 30f, 0f) + Main.rand.NextVector2Circular(20f, 40f),
                        DustID.BlueCrystalShard, new Vector2(NPC.direction * 2f, 0f), 80, default, 1.3f);
                    d.noGravity = true;
                }
            }
            else if (t == 18f)
            {
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
                NPC.damage = (int)(NPC.defDamage * 1.7f * EnrageDamageMultiplier);
                NPC.velocity.X = NPC.direction * 14f * EnrageSpeedMultiplier;
            }
            else if (t < 34f)
            {
                NPC.damage = (int)(NPC.defDamage * 1.7f * EnrageDamageMultiplier);
                NPC.velocity.X *= 0.95f;
            }
            else
            {
                NPC.velocity.X *= 0.7f;
            }
        }

        private void TransitionAI(bool server)
        {
            NPC.dontTakeDamage = true;
            NPC.velocity.X = 0f;
            Timer++;

            if (Timer == 1)
            {
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                CometShake.Punch(NPC.Center, 12f, 6f, 50, 2200f, "GolemPhase2");
                if (Form == FormHumanoid)
                    ClearBossProjectiles();
            }
            if (Timer % 4 == 0)
                BurstDust(4, 4f);

            if (Timer >= 110)
            {
                NPC.ai[2] = 1f; // fase 2
                if (Form == FormHumanoid)
                {
                    // Phase 2 ignition ends: humanoid resumes with a clean state (Phase 2 itself is only ai[2]).
                    hState = HumanoidState.Stalk;
                    prevHState = HumanoidState.Stalk;
                    hTimer = 0;
                    hSub = 0;
                    hAux = 0;
                }
                NPC.dontTakeDamage = false;
                State = StateWalk;
                Timer = 0;
                if (server) NPC.netUpdate = true;
            }
        }

        private void DyingAI(bool server)
        {
            Timer++;
            NPC.velocity.X = 0f;
            NPC.dontTakeDamage = true;
            NPC.noGravity = false;

            if (!projectilesClearedForDeath)
            {
                projectilesClearedForDeath = true;
                ClearBossProjectiles();
            }

            if (Timer % 5 == 0)
                BurstDust(5, 5f);
            if (Timer % 20 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                CometShake.Punch(NPC.Center, 6f, 8f, 18, 2000f, "GolemDeath");
            }

            if (Timer >= 150 && server)
            {
                NPC.dontTakeDamage = false;
                NPC.life = 0;
                NPC.checkDead();
            }
        }

        private void BurstDust(int count, float speed)
        {
            for (int i = 0; i < count; i++)
            {
                Dust d = Dust.NewDustPerfect(CorePosition(NPC) + Main.rand.NextVector2Circular(30f, 40f),
                    i % 2 == 0 ? DustID.BlueCrystalShard : DustID.YellowStarDust,
                    Main.rand.NextVector2Circular(speed, speed), 100, default, 1.4f);
                d.noGravity = true;
            }
        }

        // ================================================================ ANIMASI (modular)
        private Pose ComputePose()
        {
            if (Form == FormTransforming)
                return TransformPose();

            Pose p = default;
            float t = visualTime;
            float breathe = (float)Math.Sin(t * 0.05f);

            // pose dasar: bernapas
            p.Bob = breathe * 1.2f;
            p.Head = breathe * 0.03f;
            p.ShL = 0.06f + breathe * 0.03f;
            p.ShR = -0.06f - breathe * 0.03f;
            p.ForeL = 0.08f;
            p.ForeR = -0.08f;
            p.Glow = 0.35f + 0.1f * breathe;

            switch ((int)State)
            {
                case StateWalk:
                    {
                        float speed = Math.Abs(NPC.velocity.X);
                        float gait = MathHelper.Clamp(speed / 2.8f, 0f, 1f);
                        if (speed > 0.12f)
                            walkPhase += speed * 0.085f;
                        float s = (float)Math.Sin(walkPhase) * gait;
                        float cs = (float)Math.Cos(walkPhase) * gait;
                        float c = Math.Abs(cs);
                        // Small swing around the hip + foot lift, instead of a big rotation that tore the legs off the torso.
                        p.LegL = s * 0.28f;
                        p.LegR = -s * 0.28f;
                        p.StepL = s * 2f;
                        p.StepR = -s * 2f;
                        p.LiftL = Math.Max(0f, cs) * 3f;
                        p.LiftR = Math.Max(0f, -cs) * 3f;
                        p.Bob = -c * 1.8f;
                        p.ShL += -s * 0.22f;
                        p.ShR += s * 0.22f;
                        p.ForeL += s * 0.12f;
                        p.ForeR -= s * 0.12f;
                        p.Lean = NPC.velocity.X * 0.018f;
                        p.Head += NPC.velocity.X * 0.006f;
                        break;
                    }
                case StateSlam:
                    {
                        // Arms lift during takeoff, legs tuck in flight, then arms drive down on impact.
                        if (Timer < 24f)
                        {
                            float e = EaseOut(Timer / 24f);
                            p.ShL = MathHelper.Lerp(0.1f, 1.35f, e);
                            p.ShR = MathHelper.Lerp(-0.1f, -1.35f, e);
                            p.ForeL = 0.45f * e; p.ForeR = -0.45f * e;
                            p.LegL = -0.5f * e; p.LegR = 0.5f * e;
                            p.Bob = -5f * e; p.Lean = -0.08f * e;
                        }
                        else if (NPC.localAI[0] == 0f)
                        {
                            p.ShL = 1.1f; p.ShR = -1.1f;
                            p.ForeL = 0.5f; p.ForeR = -0.5f;
                            p.LegL = -0.42f; p.LegR = 0.42f;
                            p.Bob = -4f; p.Lean = 0.12f;
                        }
                        else
                        {
                            float e = MathHelper.Clamp((Timer - 26f) / 22f, 0f, 1f);
                            p.ShL = MathHelper.Lerp(-1.25f, 0.08f, e); p.ShR = MathHelper.Lerp(1.25f, -0.08f, e);
                            p.ForeL = MathHelper.Lerp(-0.4f, 0.08f, e); p.ForeR = MathHelper.Lerp(0.4f, -0.08f, e);
                            p.LegL = MathHelper.Lerp(0.25f, 0f, e); p.LegR = MathHelper.Lerp(-0.25f, 0f, e);
                            p.Bob = MathHelper.Lerp(4f, 0f, e);
                        }
                        p.Glow = NPC.localAI[0] == 1f ? 1.1f : 0.65f;
                        break;
                    }
                case StateBeam:
                    {
                        float charge = MathHelper.Clamp(Timer / StellarBeamProjectile.ChargeTime, 0f, 1f);
                        p.ShL = 0.9f * charge; p.ShR = -0.9f * charge;
                        p.ForeL = 0.4f * charge; p.ForeR = -0.4f * charge;
                        p.Lean = -0.06f * charge;
                        p.Head = -0.12f * charge;
                        p.Glow = 0.4f + 1.1f * charge;
                        if (Timer > StellarBeamProjectile.ChargeTime)
                        {
                            p.Glow = 1.8f;
                            p.Shake = new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1f, 1f)) * 1.4f;
                        }
                        break;
                    }
                case StateOrbs:
                    {
                        float flick = (float)Math.Sin(Timer * 0.3f);
                        p.ShL = 0.5f; p.ShR = -0.5f;
                        p.ForeL = 0.6f + flick * 0.3f; p.ForeR = -0.6f + flick * 0.3f;
                        p.Lean = flick * 0.04f;
                        p.Glow = 0.8f + 0.4f * Math.Abs(flick);
                        break;
                    }
                case StateSpikeWave:
                    {
                        float e = EaseOut(MathHelper.Clamp(Timer / 20f, 0f, 1f));
                        float drop = Timer >= 22f ? EaseOut(MathHelper.Clamp((Timer - 22f) / 14f, 0f, 1f)) : 0f;
                        p.ShL = 1.25f * e * (1f - drop); p.ShR = -1.25f * e * (1f - drop);
                        p.ForeL = 0.5f * e; p.ForeR = -0.5f * e;
                        p.Bob = Timer < 22f ? 2f * e : 0f;
                        p.Glow = 0.6f + 0.6f * e;
                        break;
                    }
                case StateShardSpiral:
                case StateStarfallCurtain:
                case StateOrbCage:
                    {
                        float flick = (float)Math.Sin(Timer * 0.22f);
                        p.ShL = 0.8f; p.ShR = -0.8f;
                        p.ForeL = 0.5f + flick * 0.25f; p.ForeR = -0.5f - flick * 0.25f;
                        p.Head = -0.08f;
                        p.Glow = 0.9f + 0.4f * Math.Abs(flick);
                        break;
                    }
                case StateTripleRush:
                    {
                        float rt = (Timer - 1f) % 42f;
                        float wind = rt < 18f ? rt / 18f : 0f;
                        p.ShL = 0.6f * wind - (rt >= 18f ? 0.4f : 0f); p.ShR = -0.6f * wind + (rt >= 18f ? 0.4f : 0f);
                        p.Lean = rt >= 18f && rt < 34f ? 0.14f * NPC.direction : -0.05f * wind;
                        p.LegL = rt >= 18f && rt < 34f ? 0.35f : 0f; p.LegR = rt >= 18f && rt < 34f ? -0.35f : 0f;
                        p.Glow = 0.5f + 0.8f * wind;
                        break;
                    }
                case StateTransition:
                    {
                        float e = EaseOut(Math.Min(1f, Timer / 30f));
                        p.ShL = 1.5f * e; p.ShR = -1.5f * e;
                        p.ForeL = 0.5f * e; p.ForeR = -0.5f * e;
                        p.Head = -0.35f * e;
                        p.Lean = -0.05f * e;
                        p.Glow = 1.0f + 0.9f * (float)Math.Sin(Timer * 0.4f);
                        p.Shake = new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1f, 1f)) * 2.5f;
                        break;
                    }
                case StateSpawn:
                    {
                        float e = EaseOut(Math.Min(1f, Timer / 90f));
                        p.Bob = (1f - e) * 26f;
                        p.Head = (1f - e) * 0.5f;
                        p.ShL = 0.5f * (1f - e); p.ShR = -0.5f * (1f - e);
                        p.Glow = 0.2f + 0.9f * e;
                        break;
                    }
            }

            // Pose lompat menggunakan rig modular yang sama: kaki terangkat dan lengan terbuka.
            // Tidak memerlukan tekstur baru; pose berubah otomatis saat boss berada di udara.
            if (State == StateWalk && Math.Abs(NPC.velocity.Y) > 0.8f)
            {
                float jumpBlend = MathHelper.Clamp(Math.Abs(NPC.velocity.Y) / 11f, 0f, 1f);
                p.Bob -= 3.5f * jumpBlend;
                p.LegL = -0.34f * jumpBlend;
                p.LegR = 0.34f * jumpBlend;
                p.ShL -= 0.22f * jumpBlend;
                p.ShR += 0.22f * jumpBlend;
                p.ForeL -= 0.18f * jumpBlend;
                p.ForeR += 0.18f * jumpBlend;
                p.Lean = -NPC.velocity.X * 0.018f;
            }

            if (hurtTimer > 0)
                p.Lean -= 0.04f * hurtTimer / 8f;

            if (Phase2 && State != StateTransition)
                p.Glow += 0.35f + 0.15f * (float)Math.Sin(t * 0.12f);

            return p;
        }

        private static float EaseOut(float x) => 1f - (1f - x) * (1f - x);

        private static Asset<Texture2D>[] normalTex;
        private static Asset<Texture2D>[] phase2Tex;
        private static Asset<Texture2D> glowTex;

        private static void LoadTextures()
        {
            if (normalTex != null)
                return;
            normalTex = new Asset<Texture2D>[Defs.Length];
            phase2Tex = new Asset<Texture2D>[Defs.Length];
            for (int i = 0; i < Defs.Length; i++)
            {
                normalTex[i] = ModContent.Request<Texture2D>("CelestialArsenal/Content/NPCs/Bosses/StellarGolemPart_" + Defs[i].Name);
                phase2Tex[i] = ModContent.Request<Texture2D>("CelestialArsenal/Content/NPCs/Bosses/StellarGolemPart_" + Defs[i].Name + "_P2");
            }
            glowTex = ModContent.Request<Texture2D>("CelestialArsenal/Content/NPCs/Bosses/StellarCoreGlow");
        }

        public override void Unload()
        {
            normalTex = null;
            phase2Tex = null;
            glowTex = null;
            hTex = null;
            hTexP2 = null;
            hTexRage = null;
            hWing = null;
        }

        private Vector2 FrameToWorld(Vector2 p) => NPC.Bottom + (p - FeetAnchor) * BodyScale;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            LoadTextures();

            // Humanoid and the late transformation stages use their own renderer.
            if (Form == FormHumanoid)
            {
                DrawHumanoid(screenPos, drawColor);
                return false;
            }
            if (Form == FormTransforming && State != StateDespawn && formTimer >= XBreak)
            {
                DrawTransformStage(screenPos, drawColor);
                return false;
            }

            bool p2 = Phase2 || State == StateTransition && Timer > 55f;
            Asset<Texture2D>[] set = p2 ? phase2Tex : normalTex;

            Color color = Color.Lerp(drawColor, Color.White, 0.6f);
            if (hurtTimer > 0)
                color = Color.Lerp(color, new Color(255, 120, 120), 0.45f * hurtTimer / 8f);

            if (State == StateDying)
            {
                DrawShatter(set, color, screenPos);
                return false;
            }
            if (State == StateDespawn)
            {
                DrawDissolve(set, color, screenPos);
                return false;
            }

            Pose pose = ComputePose();

            // Transformasi torso: miring di sekitar pinggul + naik-turun
            Vector2 bobOffset = new Vector2(0f, pose.Bob) + pose.Shake;
            Vector2 TorsoXform(Vector2 p) => Hip + (p - Hip).RotatedBy(pose.Lean) + bobOffset;

            // Kaki (menempel di tanah)
            DrawPart(set, LegL, Defs[LegL].Pivot + new Vector2(pose.StepL, pose.Bob * 0.55f - pose.LiftL), pose.LegL, color, screenPos);
            DrawPart(set, LegR, Defs[LegR].Pivot + new Vector2(pose.StepR, pose.Bob * 0.55f - pose.LiftR), pose.LegR, color, screenPos);

            // Torso, kepala
            DrawPart(set, Torso, TorsoXform(Defs[Torso].Pivot), pose.Lean, color, screenPos);
            DrawPart(set, Head, TorsoXform(Defs[Head].Pivot), pose.Lean + pose.Head, color, screenPos);

            // Bahu dan lengan bawah (lengan bawah ikut bergerak bersama bahu)
            Vector2 shLPivot = TorsoXform(Defs[ShoulderL].Pivot);
            Vector2 shRPivot = TorsoXform(Defs[ShoulderR].Pivot);
            Vector2 elbowL = shLPivot + (TorsoXform(Defs[ForeL].Pivot) - shLPivot).RotatedBy(pose.ShL);
            Vector2 elbowR = shRPivot + (TorsoXform(Defs[ForeR].Pivot) - shRPivot).RotatedBy(pose.ShR);

            DrawPart(set, ForeL, elbowL, pose.Lean + pose.ShL + pose.ForeL, color, screenPos);
            DrawPart(set, ForeR, elbowR, pose.Lean + pose.ShR + pose.ForeR, color, screenPos);
            DrawPart(set, ShoulderL, shLPivot, pose.Lean + pose.ShL, color, screenPos);
            DrawPart(set, ShoulderR, shRPivot, pose.Lean + pose.ShR, color, screenPos);

            // Cahaya inti (additif: warna dengan alpha 0)
            Texture2D glow = glowTex.Value;
            Vector2 corePos = FrameToWorld(TorsoXform(CoreFrame)) - screenPos;
            float g = Math.Max(0f, pose.Glow);
            float pulse = 1f + 0.08f * (float)Math.Sin(visualTime * 0.2f);
            Main.EntitySpriteDraw(glow, corePos, null, new Color(60, 190, 255, 0) * MathHelper.Clamp(g, 0f, 1.6f),
                0f, glow.Size() * 0.5f, (0.9f + g * 0.9f) * pulse, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(glow, corePos, null, new Color(220, 250, 255, 0) * MathHelper.Clamp(g * 0.7f, 0f, 1f),
                0f, glow.Size() * 0.5f, (0.35f + g * 0.35f) * pulse, SpriteEffects.None, 0);

            if (Form == FormTransforming)
                DrawCracks();

            // Fase 2: aura cyan di sekeliling tubuh
            if (p2)
            {
                Vector2 bodyPos = FrameToWorld(TorsoXform(new Vector2(65f, 62f))) - screenPos;
                Main.EntitySpriteDraw(glow, bodyPos, null, new Color(40, 150, 220, 0) * (0.35f + 0.1f * (float)Math.Sin(visualTime * 0.1f)),
                    0f, glow.Size() * 0.5f, 3.2f, SpriteEffects.None, 0);
            }

            return false;
        }

        private void DrawPart(Asset<Texture2D>[] set, int index, Vector2 pivotFrame, float rotation, Color color, Vector2 screenPos, float scale = BodyScale)
        {
            Texture2D tex = set[index].Value;
            Vector2 origin = Defs[index].Pivot - Defs[index].Rest;
            SpriteEffects effects = NPC.direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Main.EntitySpriteDraw(tex, FrameToWorld(pivotFrame) - screenPos, null, color, rotation, origin, scale, effects, 0);
        }

        // Animasi kematian: tiap bagian terlempar, berputar dan jatuh
        private static readonly Vector2[] ShatterVel =
        {
            new Vector2(-0.6f, -1.2f), new Vector2(0.7f, -1.0f), new Vector2(0f, -2.2f), new Vector2(0.1f, -3.4f),
            new Vector2(-2.4f, -1.8f), new Vector2(2.5f, -1.9f), new Vector2(-1.8f, -2.8f), new Vector2(1.9f, -2.9f)
        };
        private static readonly float[] ShatterSpin = { -0.03f, 0.03f, 0.01f, 0.05f, -0.06f, 0.06f, -0.04f, 0.04f };

        private void DrawDissolve(Asset<Texture2D>[] set, Color color, Vector2 screenPos)
        {
            float t = MathHelper.Clamp(Timer / 60f, 0f, 1f);
            float fade = 1f - t;
            Vector2 core = CoreFrame;
            for (int i = 0; i < Defs.Length; i++)
            {
                Vector2 from = Defs[i].Pivot;
                Vector2 inward = Vector2.Lerp(from, core, EaseOut(t));
                Vector2 wobble = new Vector2((float)Math.Sin(Timer * 0.22f + i) * (1f - t) * 5f,
                    (float)Math.Cos(Timer * 0.19f + i * 0.7f) * (1f - t) * 5f);
                DrawPart(set, i, inward + wobble, (i % 2 == 0 ? 1f : -1f) * t * 1.8f,
                    color * fade, screenPos, MathHelper.Lerp(BodyScale, 0.12f, t));
            }

            Texture2D glow = glowTex.Value;
            Vector2 corePos = FrameToWorld(core) - screenPos;
            float pulse = (float)Math.Sin(t * MathHelper.Pi);
            Main.EntitySpriteDraw(glow, corePos, null, new Color(80, 200, 255, 0) * MathHelper.Clamp(0.35f + pulse, 0f, 1f),
                0f, glow.Size() * 0.5f, 0.7f + pulse * 2.2f, SpriteEffects.None, 0);
        }

        private void DrawShatter(Asset<Texture2D>[] set, Color color, Vector2 screenPos)
        {
            float t = Timer;
            float fade = MathHelper.Clamp(1f - (t - 100f) / 50f, 0f, 1f);
            for (int i = 0; i < Defs.Length; i++)
            {
                Vector2 offset = ShatterVel[i] * t * 0.55f + new Vector2(0f, 0.012f * t * t);
                Vector2 pivot = Defs[i].Pivot + offset;
                DrawPart(set, i, pivot, ShatterSpin[i] * t, color * fade, screenPos);
            }

            Texture2D glow = glowTex.Value;
            float g = MathHelper.Clamp(t / 150f, 0f, 1f) * (float)(1.0 + 0.3 * Math.Sin(t * 0.5));
            Main.EntitySpriteDraw(glow, FrameToWorld(CoreFrame + new Vector2(0f, t * 0.05f)) - screenPos, null,
                new Color(120, 220, 255, 0) * (g * fade), 0f, glow.Size() * 0.5f, 1.5f + g * 2.5f, SpriteEffects.None, 0);
        }
    }
}

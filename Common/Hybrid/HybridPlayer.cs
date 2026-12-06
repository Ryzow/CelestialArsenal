using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Buffs;
using CelestialArsenal.Content.Items.Hybrid;

namespace CelestialArsenal.Common.Hybrid
{
    // Inti class Melee/Magic: "Celestial Energy".
    //  * Setiap hit senjata hybrid mengisi Energy (ayunan fisik > proyektil sihir).
    //  * Saat Energy penuh, hit berikutnya melepas Celestial Burst + Celestial Surge (buff 6 detik).
    //  * Energy hanya disimpan di client pemilik; efeknya (proyektil & buff) disinkronkan oleh Terraria.
    public class HybridPlayer : ModPlayer
    {
        public const float MaxEnergy = 100f;
        public const int SurgeBaseTime = 360;

        public float Energy;
        public int DecayDelay;
        public int EnergyHitCooldown;
        public int LastHitKind;     // 0 = belum ada, 1 = fisik (ayunan), 2 = sihir (proyektil)
        public int LastHitTime;
        public int RhythmStacks;
        public int RhythmTimer;
        public int ManaRecoverCooldown;
        public int CrystalHits;     // hitungan hit untuk ledakan kristal (Shardburst Cutlass)
        public bool NearEnemy;
        public int SurgeTotal = SurgeBaseTime;   // durasi Surge terakhir (untuk UI)

        // Anti-eksploit: satu target tidak boleh memberi energi dua kali dalam 6 tick untuk jenis serangan yang sama
        private int lastNpcPhysical = -1, lastNpcMagical = -1;
        private uint lastTickPhysical, lastTickMagical;

        // Diatur oleh aksesori setiap frame
        public float EnergyGainBonus;   // pengali tambahan; diambil nilai terbesar (tidak menumpuk)
        public bool Sigil;              // Duelist's Sigil
        public bool Rhythm;             // Stellar Rhythm Charm
        public bool Ward;               // Starwarden Gauntlet
        public bool Conduit;            // Astral Conduit
        public bool Anklet;             // Starstep Anklet
        public bool Aegis;              // Aegis of Glimmer
        public bool Afterglow;          // Astral Overflow Prism
        public bool Resolve;            // Eclipse Resolve Sash
        public float BurstDamageBonus;  // Lunar Whetstone
        public float ManaDiscount;      // Twin Aspect Locket (hanya untuk kemampuan hybrid)

        // Status senjata
        public int ComboHits;           // Auroracite Prism Glaive: hit beruntun
        public int ComboTimer;
        public int EchoCooldown;        // Moonsilver Arc Saber
        public int HasteTimer;          // Starstep Anklet
        public int DashTimer;           // Umbralite Eclipse Edge
        public int DashDamage;
        public Vector2 DashDir;
        private bool wasSurge;
        private bool bossNear;

        public override void ResetEffects()
        {
            EnergyGainBonus = 0f;
            Sigil = Rhythm = Ward = Conduit = false;
            Anklet = Aegis = Afterglow = Resolve = false;
            BurstDamageBonus = 0f;
            ManaDiscount = 0f;
        }

        // Biaya mana kemampuan hybrid: pengali mana pemain + diskon khusus hybrid
        public int ManaCost(int baseCost)
        {
            return Math.Max(1, (int)(baseCost * Player.manaCost * (1f - Math.Min(0.4f, ManaDiscount))));
        }

        public override void OnRespawn()
        {
            Energy = 0f;
            RhythmStacks = 0;
            CrystalHits = 0;
        }

        public float Energy01 => MathHelper.Clamp(Energy / MaxEnergy, 0f, 1f);

        // Sisa waktu Surge (0-1) untuk tampilan bar
        public float SurgeLeft01
        {
            get
            {
                int i = Player.FindBuffIndex(ModContent.BuffType<CelestialSurgeBuff>());
                if (i < 0)
                    return 0f;
                return MathHelper.Clamp(Player.buffTime[i] / (float)Math.Max(1, SurgeTotal), 0f, 1f);
            }
        }

        public bool InSurge => Player.HasBuff(ModContent.BuffType<CelestialSurgeBuff>());

        public bool ShowBar
        {
            get
            {
                var cfg = ModContent.GetInstance<CelestialArsenalClientConfig>();
                if (cfg != null && !cfg.ShowEnergyBar)
                    return false;
                return Player.active && !Player.dead && (Energy > 0.5f || InSurge || IsHybrid(Player.HeldItem?.DamageType));
            }
        }

        public static bool IsHybrid(DamageClass dc)
        {
            return dc != null && dc.CountsAsClass<MeleeMagicDamageClass>();
        }

        public override void PostUpdateEquips()
        {
            // Rhythm: bonus damage per tumpukan ritme (maks 5)
            if (Rhythm && RhythmStacks > 0)
                Player.GetDamage<MeleeMagicDamageClass>() += 0.03f * RhythmStacks;

            // Starstep Anklet: lari lebih cepat setelah hit hybrid
            if (Anklet && HasteTimer > 0)
            {
                Player.moveSpeed += 0.15f;
                Player.maxRunSpeed += 1.5f;
            }

            // Aegis of Glimmer: pertahanan bersyarat (energi >= 50 atau Surge)
            if (Aegis)
                Player.statDefense += InSurge ? 6 : (Energy >= 50f ? 4 : 0);

            // Eclipse Resolve Sash: saat ada boss, energi lebih cepat & damage naik
            if (Resolve)
            {
                if (Main.GameUpdateCount % 30 == 0)
                    bossNear = BossAlive();
                if (bossNear)
                {
                    EnergyGainBonus += 0.25f;
                    Player.GetDamage<MeleeMagicDamageClass>() += 0.05f;
                }
            }

            // Starwarden Gauntlet: pertahanan saat musuh dekat (dicek tiap 10 tick)
            if (Ward)
            {
                if (Main.GameUpdateCount % 10 == 0)
                    NearEnemy = EnemyWithin(128f);
                if (NearEnemy)
                    Player.statDefense += 5;
            }
        }

        private static bool BossAlive()
        {
            for (int i = 0; i < Main.maxNPCs; i++)
                if (Main.npc[i].active && Main.npc[i].boss)
                    return true;
            return false;
        }

        public void StartDash(Vector2 direction, int damage)
        {
            DashDir = direction.SafeNormalize(new Vector2(Player.direction, 0f));
            DashDamage = damage;
            DashTimer = 14;
        }

        private bool EnemyWithin(float range)
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC n = Main.npc[i];
                if (n.active && !n.friendly && n.lifeMax > 5 && !n.dontTakeDamage
                    && Vector2.DistanceSquared(n.Center, Player.Center) < range * range)
                    return true;
            }
            return false;
        }

        public override void PostUpdate()
        {
            if (EnergyHitCooldown > 0) EnergyHitCooldown--;
            if (ManaRecoverCooldown > 0) ManaRecoverCooldown--;
            if (LastHitTime < 600) LastHitTime++;
            if (EchoCooldown > 0) EchoCooldown--;
            if (HasteTimer > 0) HasteTimer--;
            if (ComboTimer > 0 && --ComboTimer == 0) ComboHits = 0;

            // Phase Dash (Umbralite Eclipse Edge): meluncur ke arah kursor sambil meledakkan energi
            if (DashTimer > 0)
            {
                DashTimer--;
                Player.velocity = DashDir * 15f;
                Player.fallStart = (int)(Player.position.Y / 16f);
                if (Player.whoAmI == Main.myPlayer && DashTimer % 5 == 0)
                    Projectile.NewProjectile(Player.GetSource_Misc("PhaseDash"), Player.Center, Vector2.Zero,
                        ModContent.ProjectileType<CelestialBurstProjectile>(), DashDamage, 4f, Player.whoAmI, ai0: 0f);
                if (DashTimer == 0)
                    Player.velocity *= 0.3f;
            }

            // Astral Overflow Prism: sisa energi saat Surge berakhir
            bool surge = InSurge;
            if (wasSurge && !surge && Afterglow && Player.whoAmI == Main.myPlayer)
            {
                Energy = Math.Max(Energy, 40f);
                DecayDelay = 240;
            }
            wasSurge = surge;

            if (RhythmTimer > 0 && --RhythmTimer == 0)
                RhythmStacks = 0;
            if (!Rhythm)
                RhythmStacks = 0;

            // Energy menurun perlahan bila tidak bertarung
            if (DecayDelay > 0)
                DecayDelay--;
            else if (Energy > 0f && !InSurge)
                Energy = Math.Max(0f, Energy - (Conduit ? 0.1f : 0.25f));
            Energy = MathHelper.Clamp(Energy, 0f, MaxEnergy);

            if (Main.dedServ)
                return;

            if (InSurge && Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2Circular(14f, 22f),
                    Main.rand.NextBool() ? DustID.PinkFairy : DustID.BlueTorch, new Vector2(0f, -0.6f), 100, default, 1.1f);
                d.noGravity = true;
            }
            else if (Energy >= MaxEnergy * 0.9f && Main.rand.NextBool(8))
            {
                Dust d = Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2Circular(16f, 24f),
                    DustID.YellowStarDust, Vector2.Zero, 100, default, 0.9f);
                d.noGravity = true;
            }
        }

        // ---------------- Hit handler ----------------
        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (IsHybrid(item.DamageType))
                OnHybridHit(target, hit, true);
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Ledakan hybrid tidak boleh mengisi Energy lagi (menghindari loop)
            if (proj.type == ModContent.ProjectileType<CelestialBurstProjectile>())
                return;
            if (IsHybrid(proj.DamageType))
                OnHybridHit(target, hit, false);
        }

        private void OnHybridHit(NPC target, NPC.HitInfo hit, bool physical)
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            if (target.friendly || (target.lifeMax <= 5 && target.type != NPCID.TargetDummy))
                return;

            // Satu hit yang tercatat dua kali (mis. hit proyektil menembus yang sama) tidak boleh memberi energi ganda
            uint now = Main.GameUpdateCount;
            if (physical)
            {
                if (target.whoAmI == lastNpcPhysical && now - lastTickPhysical < 6)
                    return;
                lastNpcPhysical = target.whoAmI;
                lastTickPhysical = now;
            }
            else
            {
                if (target.whoAmI == lastNpcMagical && now - lastTickMagical < 6)
                    return;
                lastNpcMagical = target.whoAmI;
                lastTickMagical = now;
            }

            int kind = physical ? 1 : 2;
            float gain = physical ? 7f : 3f;
            if (hit.Crit)
                gain += 2f;
            gain *= HybridEnergyTable.Get(Player.HeldItem);

            if (Anklet)
                HasteTimer = 180;
            ComboHits = Math.Min(4, ComboHits + 1);
            ComboTimer = 120;

            // Bonus untuk bergantian fisik <-> sihir dalam 1,5 detik
            bool alternated = LastHitKind != 0 && LastHitKind != kind && LastHitTime < 90;
            if (alternated)
            {
                if (Sigil)
                    gain += 5f;
                if (Rhythm)
                {
                    RhythmStacks = Math.Min(5, RhythmStacks + 1);
                    RhythmTimer = 180;
                }
            }
            else if (Rhythm && RhythmStacks > 0)
            {
                RhythmTimer = 180;
            }
            LastHitKind = kind;
            LastHitTime = 0;

            // Starwarden Gauntlet: hit fisik memulihkan sedikit mana
            if (Ward && physical && ManaRecoverCooldown <= 0 && Player.statMana < Player.statManaMax2)
            {
                ManaRecoverCooldown = 30;
                Player.statMana = Math.Min(Player.statManaMax2, Player.statMana + 4);
                Player.ManaEffect(4);
            }

            if (EnergyHitCooldown > 0 || InSurge)
                return;
            EnergyHitCooldown = 3;

            GainEnergy(gain);
            if (Energy >= MaxEnergy)
                Release(target, hit);
        }

        public void GainEnergy(float amount)
        {
            Energy = Math.Min(MaxEnergy, Energy + amount * (1f + EnergyGainBonus));
            DecayDelay = Conduit ? 420 : 240;
        }

        // Dipakai senjata yang mengonsumsi Energy (mis. Astralite Phase Saber)
        public bool TrySpendEnergy(float amount)
        {
            if (Energy < amount)
                return false;
            Energy -= amount;
            return true;
        }

        private void Release(NPC target, NPC.HitInfo hit)
        {
            if (InSurge)
                return;     // Surge hanya boleh aktif sekali per pemicu
            Energy = 0f;
            int damage = (int)(Math.Max(20, hit.SourceDamage) * (1f + BurstDamageBonus));
            Projectile.NewProjectile(Player.GetSource_Misc("CelestialSurge"), target.Center, Vector2.Zero,
                ModContent.ProjectileType<CelestialBurstProjectile>(), damage, 6f, Player.whoAmI, ai0: 1f);

            SurgeTotal = SurgeBaseTime + (Conduit ? 180 : 0);
            Player.AddBuff(ModContent.BuffType<CelestialSurgeBuff>(), SurgeTotal);
            SoundEngine.PlaySound(SoundID.Item45, target.Center);
            CombatText.NewText(Player.getRect(), new Color(255, 160, 230),
                Language.GetTextValue("Mods.CelestialArsenal.Common.CelestialSurge"));
        }
    }
}

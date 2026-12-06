using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Buffs;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal
{
    // Menyimpan efek set armor, aksesoris dan combo pedang untuk tiap pemain
    public class CelestialArsenalPlayer : ModPlayer
    {
        // Diaktifkan oleh armor / aksesoris tiap frame
        public bool StarfallSet;
        public bool CometSet;
        public DamageClass SetBonusClass;   // class helm yang dipakai (null = hybrid melee/magic)
        public bool CometBoots;
        public bool StarfallMantle;
        public bool AscendantMantle;
        public bool ShellAmulet;
        public bool UmbraliteSet;   // set Umbralite: Shadowflame saat menyerang
        public bool AstralEmblem;
        public bool SolariteSet, SolarEmblem, EmberScroll, FangCharm, CarapaceBand, MothWings;   // konten Solarite
        public int SunburstCooldown, HealCooldown, ManaCooldown, ThornCooldown;   // Astralite Emblem: bintang pengejar saat kritis

        public int StarHits;        // hitungan hit untuk Starfall Set
        public int BurstCooldown;   // cooldown Meteor Burst (Comet Set)
        public int MantleCooldown;  // cooldown Starfall Mantle
        public int BootsTimer;      // jarak antar api Comet Boots
        public int SwingCombo;      // hitungan ayunan untuk Comet Rain
        public int ComboTimer;      // combo hangus kalau berhenti mengayun
        public int EmblemCooldown;  // cooldown bintang Astralite Emblem

        public override void ResetEffects()
        {
            StarfallSet = false;
            CometSet = false;
            SetBonusClass = null;
            CometBoots = false;
            StarfallMantle = false;
            AscendantMantle = false;
            ShellAmulet = false;
            UmbraliteSet = false;
            AstralEmblem = false;
            SolariteSet = SolarEmblem = EmberScroll = FangCharm = CarapaceBand = MothWings = false;
        }

        public override void PostUpdate()
        {
            if (SunburstCooldown > 0) SunburstCooldown--;
            if (HealCooldown > 0) HealCooldown--;
            if (ManaCooldown > 0) ManaCooldown--;
            if (ThornCooldown > 0) ThornCooldown--;
            if (MothWings && !Main.dedServ && Player.velocity.Y != 0f && Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustPerfect(Player.Center + new Vector2(-Player.direction * 8f, 0f) + Main.rand.NextVector2Circular(10f, 12f),
                    Main.rand.NextBool() ? DustID.PurpleTorch : DustID.YellowStarDust, Vector2.Zero, 100, default, 1f);
                d.noGravity = true;
            }
            if (BurstCooldown > 0)
                BurstCooldown--;
            if (MantleCooldown > 0)
                MantleCooldown--;
            if (EmblemCooldown > 0)
                EmblemCooldown--;
            if (ComboTimer > 0 && --ComboTimer == 0)
                SwingCombo = 0;

            // Comet Boots: meninggalkan api komet saat berlari cepat
            if (CometBoots && Player.whoAmI == Main.myPlayer && Player.velocity.Y == 0f
                && Math.Abs(Player.velocity.X) > 4f && ++BootsTimer >= 6)
            {
                BootsTimer = 0;
                int damage = (int)Player.GetTotalDamage<MeleeMagicDamageClass>().ApplyTo(14f);
                Projectile.NewProjectile(Player.GetSource_Misc("CometBoots"),
                    Player.Bottom + new Vector2(-Player.direction * 6f, -8f), Vector2.Zero,
                    ModContent.ProjectileType<CometEmberProjectile>(), damage, 0f, Player.whoAmI);
            }

            if (Main.dedServ)
                return;

            // Aura kecil agar set armor terasa "hidup"
            if (StarfallSet && Main.rand.NextBool(18))
            {
                Dust d = Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2Circular(22f, 30f),
                    DustID.YellowStarDust, new Vector2(0f, -0.4f), 100, default, 0.9f);
                d.noGravity = true;
            }
            if (CometSet && BurstCooldown <= 0 && Main.rand.NextBool(22))
            {
                // Percikan biru = Meteor Burst siap dipakai
                Dust d = Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2Circular(20f, 28f),
                    DustID.BlueTorch, Vector2.Zero, 100, default, 1f);
                d.noGravity = true;
            }

            // Ascendant Mantle: crystalline trail while moving fast
            if (AscendantMantle && Player.velocity.Length() > 5.5f && Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2Circular(10f, 18f),
                    Main.rand.NextBool(3) ? DustID.YellowStarDust : DustID.BlueCrystalShard,
                    -Player.velocity * 0.12f, 80, default, 1.2f);
                d.noGravity = true;
            }
        }

        // ---------------- Starfall Set: tiap hit ke-5 memanggil bintang jatuh ----------------
        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            SolarHit(target, hit, item.DamageType);
            TryStarfall(item.DamageType, target);
            TryOnHitEffects(item.DamageType, target, hit);
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            SolarHit(target, hit, proj.DamageType);
            TryOnHitEffects(proj.DamageType, target, hit);

            // Bintang yang dipanggil set ini tidak dihitung lagi
            if (proj.type == ModContent.ProjectileType<StarfallStarProjectile>() && proj.ai[0] == 1f)
                return;
            TryStarfall(proj.DamageType, target);
        }

        // ---------------- Efek set Umbralite & Astralite Emblem ----------------
        private void TryOnHitEffects(DamageClass damageClass, NPC target, NPC.HitInfo hit)
        {
            bool meleeMagic = damageClass.CountsAsClass(DamageClass.Melee) || damageClass.CountsAsClass(DamageClass.Magic);
            bool setClass = SetBonusClass != null && damageClass.CountsAsClass(SetBonusClass);
            if (!meleeMagic && !setClass)
                return;

            // Set Umbralite: 25% peluang membakar musuh dengan Shadowflame
            if (UmbraliteSet && Main.rand.NextBool(4))
                target.AddBuff(BuffID.ShadowFlame, 240);

            // Astralite Emblem: serangan kritis melepas satu bintang pengejar (cooldown 0,75 detik)
            if (AstralEmblem && meleeMagic && hit.Crit && EmblemCooldown <= 0 && Player.whoAmI == Main.myPlayer)
            {
                EmblemCooldown = 45;
                int damage = (int)Player.GetTotalDamage<MeleeMagicDamageClass>().ApplyTo(26f);
                Vector2 vel = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.5f) * 9f;
                OreBoltProjectile.Spawn(Player.GetSource_Misc("AstraliteEmblem"), Player.Center, vel, damage, 2f,
                    Player.whoAmI, 4, true, 1);
            }
        }

        private void TryStarfall(DamageClass damageClass, NPC target)
        {
            if (!StarfallSet || Player.whoAmI != Main.myPlayer)
                return;
            if ((!damageClass.CountsAsClass<MeleeMagicDamageClass>() && !(SetBonusClass != null && damageClass.CountsAsClass(SetBonusClass))) || !target.CanBeChasedBy())
                return;

            StarHits++;
            if (StarHits < 5)
                return;
            StarHits = 0;

            int damage = (int)Player.GetTotalDamage(SetBonusClass ?? ModContent.GetInstance<MeleeMagicDamageClass>()).ApplyTo(30f);
            for (int i = 0; i < 2; i++)
            {
                Vector2 spawn = new Vector2(target.Center.X + Main.rand.Next(-60, 61), target.Center.Y - 520f - i * 60f);
                Vector2 vel = (target.Center - spawn).SafeNormalize(Vector2.UnitY) * 15f;
                Projectile.NewProjectile(Player.GetSource_Misc("StarfallSet"), spawn, vel,
                    ModContent.ProjectileType<StarfallStarProjectile>(), damage, 2f, Player.whoAmI, ai0: 1f);
            }

            SoundEngine.PlaySound(SoundID.Item9, Player.Center);
            CombatText.NewText(Player.getRect(), new Color(255, 230, 120),
                Language.GetTextValue("Mods.CelestialArsenal.Common.StarfallCall"));
        }

        // ---------------- Saat terkena damage ----------------
        public override void OnHurt(Player.HurtInfo info)
        {
            Sunburst();
            if (Player.whoAmI != Main.myPlayer)
                return;

            // Starfall Mantle: lingkaran 8 bintang pengejar (cooldown 8 detik)
            if (StarfallMantle && MantleCooldown <= 0)
            {
                MantleCooldown = 480;
                int damage = (int)Player.GetTotalDamage<MeleeMagicDamageClass>().ApplyTo(22f);
                for (int i = 0; i < 8; i++)
                {
                    Vector2 vel = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 8f) * 8f;
                    Projectile.NewProjectile(Player.GetSource_Misc("StarfallMantle"), Player.Center, vel,
                        ModContent.ProjectileType<StarfallStarProjectile>(), damage, 2f, Player.whoAmI);
                }
                SoundEngine.PlaySound(SoundID.Item9, Player.Center);
            }

            // Comet Set: Meteor Burst + Meteor Shell. Meteor Shell Amulet mempercepat dan memperpanjangnya
            if (CometSet && BurstCooldown <= 0)
            {
                BurstCooldown = ShellAmulet ? 360 : 600;   // 6 atau 10 detik
                int damage = (int)Player.GetTotalDamage(SetBonusClass ?? ModContent.GetInstance<MeleeMagicDamageClass>()).ApplyTo(60f);

                // ai[0] = 2 -> mode Meteor Burst (ledakan langsung di sekitar player)
                Projectile.NewProjectile(Player.GetSource_Misc("CometSet"), Player.Center, Vector2.Zero,
                    ModContent.ProjectileType<CometProjectile>(), damage, 8f, Player.whoAmI, ai0: 2f);

                Player.AddBuff(ModContent.BuffType<MeteorShellBuff>(), ShellAmulet ? 480 : 300);
                CombatText.NewText(Player.getRect(), new Color(120, 230, 255),
                    Language.GetTextValue("Mods.CelestialArsenal.Common.MeteorBurst"));
            }
        }
        // Solar Emblem, Fang Charm, Ember Scroll
        private void SolarHit(NPC target, NPC.HitInfo hit, DamageClass dc)
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            if (SolarEmblem)
                target.AddBuff(BuffID.OnFire, 180);
            if (FangCharm && hit.Crit && dc.CountsAsClass(DamageClass.Melee) && HealCooldown <= 0 && Player.statLife < Player.statLifeMax2)
            {
                HealCooldown = 60;
                Player.Heal(8);
            }
            if (EmberScroll && dc.CountsAsClass(DamageClass.Magic) && ManaCooldown <= 0)
            {
                ManaCooldown = 20;
                Player.statMana = Math.Min(Player.statManaMax2, Player.statMana + 10);
                Player.ManaEffect(10);
            }
        }

        // Solarite Set: Sunburst, 6 percikan api melingkar saat terkena damage
        private void Sunburst()
        {
            if (Player.whoAmI != Main.myPlayer || !SolariteSet || SunburstCooldown > 0)
                return;
            SunburstCooldown = 480;
            int damage = (int)Player.GetTotalDamage(SetBonusClass ?? DamageClass.Melee).ApplyTo(42f);
            for (int i = 0; i < 6; i++)
            {
                Vector2 vel = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 6f) * 7f;
                int idx = Projectile.NewProjectile(Player.GetSource_Misc("SolariteSet"), Player.Center, vel,
                    ModContent.ProjectileType<SunflareStaffBolt>(), damage, 3f, Player.whoAmI, 1f, 1f);
                Main.projectile[idx].DamageType = SetBonusClass ?? DamageClass.Melee;
            }
            SoundEngine.PlaySound(SoundID.Item45, Player.Center);
        }

        // Carapace Band: penyerang menerima sebagian damage
        public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
        {
            if (!CarapaceBand || ThornCooldown > 0 || Player.whoAmI != Main.myPlayer)
                return;
            ThornCooldown = 30;
            int dmg = Math.Max(24, hurtInfo.Damage / 2);
            npc.SimpleStrikeNPC(dmg, Player.direction, false, 3f);
        }
    }
}

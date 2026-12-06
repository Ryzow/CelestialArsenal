using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Pembayaran mana yang menghormati pengurang mana (Mana Flower, armor, dll)
    public static class CometMana
    {
        public static int Cost(Player player, int baseCost)
        {
            if (baseCost <= 0)
                return 0;
            return Math.Max(1, (int)(baseCost * player.manaCost));
        }

        // true jika berhasil bayar (atau gratis). Tidak memicu minum potion otomatis.
        public static bool TryPay(Player player, int baseCost)
        {
            int cost = Cost(player, baseCost);
            if (cost <= 0)
                return true;

            if (player.CheckMana(cost, true, true))
            {
                player.manaRegenDelay = (int)player.maxRegenDelay; // regen mana tertunda seperti senjata magic
                return true;
            }
            return false;
        }

        public static void AddStarTooltip(Mod mod, List<TooltipLine> tooltips)
        {
            int cost = ModContent.GetInstance<CelestialArsenalConfig>().StarManaCost;
            if (cost > 0)
                tooltips.Add(new TooltipLine(mod, "StarMana",
                    Language.GetTextValue("Mods.CelestialArsenal.Common.StarMana", cost)));
        }

        // Baris tooltip dinamis (angka mengikuti config)
        public static void AddTooltips(Mod mod, List<TooltipLine> tooltips, bool hasCharge)
        {
            var cfg = ModContent.GetInstance<CelestialArsenalConfig>();

            if (cfg.CometManaCost > 0)
                tooltips.Add(new TooltipLine(mod, "CometMana",
                    Language.GetTextValue("Mods.CelestialArsenal.Common.CometMana", cfg.CometManaCost)));

            if (hasCharge && cfg.BigCometManaCost > 0)
                tooltips.Add(new TooltipLine(mod, "BigCometMana",
                    Language.GetTextValue("Mods.CelestialArsenal.Common.BigCometMana", cfg.BigCometManaCost)));

            if (hasCharge && cfg.RightClickCooldownSeconds > 0f)
                tooltips.Add(new TooltipLine(mod, "BigCometCooldown",
                    Language.GetTextValue("Mods.CelestialArsenal.Common.BigCometCooldown",
                        cfg.RightClickCooldownSeconds.ToString("0.#"))));
        }
    }

    // Screen shake yang menghormati config client
    public static class CometShake
    {
        public static void Punch(Vector2 position, float strength, float cyclesPerSecond, int frames,
            float falloffDistance, string id)
        {
            if (Main.dedServ)
                return;

            var cfg = ModContent.GetInstance<CelestialArsenalClientConfig>();
            if (!cfg.ScreenShake || cfg.ScreenShakeIntensity <= 0f)
                return;

            Main.instance.CameraModifiers.Add(new PunchCameraModifier(position, Main.rand.NextVector2Unit(),
                strength * cfg.ScreenShakeIntensity, cyclesPerSecond, frames, falloffDistance, id));
        }
    }

    // Panggilan komet tambahan: critical hit dan Comet Rain (combo ayunan ke-3)
    public static class CometCalls
    {
        // Komet jatuh dari langit tepat ke musuh yang terkena critical hit
        public static void OnCrit(Player player, Item item, NPC target, int count)
        {
            if (player.whoAmI != Main.myPlayer || !target.CanBeChasedBy())
                return;

            int damage = player.GetWeaponDamage(item);
            IEntitySource source = player.GetSource_ItemUse(item);
            for (int i = 0; i < count; i++)
            {
                Vector2 spawn = new Vector2(target.Center.X + Main.rand.Next(-70, 71), target.Center.Y - 600f - i * 70f);
                Vector2 vel = (target.Center - spawn).SafeNormalize(Vector2.UnitY) * 14f;
                Projectile.NewProjectile(source, spawn, vel, ModContent.ProjectileType<CometProjectile>(),
                    damage, item.knockBack, player.whoAmI);
            }
        }

        // Ayunan ke-3 memanggil Comet Rain. Mengembalikan jumlah komet untuk ayunan ini.
        public static int NextSwing(Player player, int normalCount, int rainCount)
        {
            var mp = player.GetModPlayer<CelestialArsenalPlayer>();
            mp.SwingCombo++;
            mp.ComboTimer = 90;
            if (mp.SwingCombo < 3)
                return normalCount;

            mp.SwingCombo = 0;
            SoundEngine.PlaySound(SoundID.Item45, player.Center);
            CombatText.NewText(player.getRect(), new Color(120, 220, 255),
                Language.GetTextValue("Mods.CelestialArsenal.Common.CometRain"));
            return rainCount;
        }

        // Jatuhkan sejumlah komet menyebar di sekitar kursor; berhenti kalau mana habis
        public static void Rain(Player player, IEntitySource source, int count, int damage, float knockback, float speed)
        {
            var cfg = ModContent.GetInstance<CelestialArsenalConfig>();
            Vector2 target = Main.MouseWorld;

            for (int i = 0; i < count; i++)
            {
                if (!CometMana.TryPay(player, cfg.CometManaCost))
                    break;

                float offset = count > 1
                    ? (i - (count - 1) / 2f) * 150f + Main.rand.Next(-40, 41)
                    : Main.rand.Next(-250, 251);

                Vector2 spawn = new Vector2(target.X + offset, player.Center.Y - 700f);
                Vector2 aim = new Vector2(target.X + offset * 0.4f, target.Y);
                Vector2 dir = (aim - spawn).SafeNormalize(Vector2.UnitY) * speed;
                Projectile.NewProjectile(source, spawn, dir, ModContent.ProjectileType<CometProjectile>(),
                    damage, knockback, player.whoAmI);
            }
        }
    }
}

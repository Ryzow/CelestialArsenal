using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Pedang besar hybrid. Tiap ayunan melepas 2 pecahan kristal pengejar. Texture: AethelredGreatblade.png (48x49)
    public class AethelredGreatblade : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/AethelredGreatblade";
        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 49;

            Item.damage = 52;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 7f;
            Item.crit = 6;
            Item.scale = 1.1f;

            Item.useTime = 26;
            Item.useAnimation = 26;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.LightRed;

            Item.shoot = ModContent.ProjectileType<CelestiteShardProjectile>();
            Item.shootSpeed = 12f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int cost = ModContent.GetInstance<CelestialArsenalConfig>().StarManaCost * 2;
            if (!CometMana.TryPay(player, cost))
                return false;

            for (int i = -1; i <= 1; i += 2)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.14f), type, damage, knockback, player.whoAmI);
            return false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int cost = ModContent.GetInstance<CelestialArsenalConfig>().StarManaCost * 2;
            if (cost > 0)
                tooltips.Add(new TooltipLine(Mod, "GreatbladeMana",
                    Language.GetTextValue("Mods.CelestialArsenal.Common.StarMana", cost)));
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                    DustID.BlueCrystalShard, 0f, 0f, 100, default, 1.1f);
                d.noGravity = true;
            }
        }
    }
}

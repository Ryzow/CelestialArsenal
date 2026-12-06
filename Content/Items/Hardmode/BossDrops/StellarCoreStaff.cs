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
    // Tongkat hybrid: bola inti yang meledak jadi bintang. Texture: StellarCoreStaff.png (40x38)
    public class StellarCoreStaff : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/StellarCoreStaff";
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 38;

            Item.damage = 44;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 4f;
            Item.crit = 6;

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item43;

            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.LightRed;

            Item.shoot = ModContent.ProjectileType<CoreOrbProjectile>();
            Item.shootSpeed = 9f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!CometMana.TryPay(player, ModContent.GetInstance<CelestialArsenalConfig>().CoreStaffManaCost))
                return false;

            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            return false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int cost = ModContent.GetInstance<CelestialArsenalConfig>().CoreStaffManaCost;
            if (cost > 0)
                tooltips.Add(new TooltipLine(Mod, "CoreStaffMana",
                    Language.GetTextValue("Mods.CelestialArsenal.Common.CoreStaffMana", cost)));
        }
    }
}

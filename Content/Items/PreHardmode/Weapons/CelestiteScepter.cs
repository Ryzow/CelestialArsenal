using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Tongkat hybrid: menembakkan 3 pecahan kristal pengejar. Texture: CelestiteScepter.png (32x32)
    public class CelestiteScepter : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/CelestiteScepter";
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;

            Item.damage = 26;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 3f;
            Item.crit = 4;

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 17;
            Item.useAnimation = 17;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item43;

            Item.value = Item.sellPrice(gold: 1, silver: 50);
            Item.rare = ItemRarityID.Orange;

            Item.shoot = ModContent.ProjectileType<CelestiteShardProjectile>();
            Item.shootSpeed = 13f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!CometMana.TryPay(player, ModContent.GetInstance<CelestialArsenalConfig>().ScepterManaCost))
                return false;

            for (int i = -1; i <= 1; i++)
            {
                Vector2 v = velocity.RotatedBy(i * 0.12f);
                Projectile.NewProjectile(source, position, v, type, damage, knockback, player.whoAmI);
            }
            return false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int cost = ModContent.GetInstance<CelestialArsenalConfig>().ScepterManaCost;
            if (cost > 0)
                tooltips.Add(new TooltipLine(Mod, "ScepterMana",
                    Language.GetTextValue("Mods.CelestialArsenal.Common.ScepterMana", cost)));
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 8)
                .AddIngredient(ModContent.ItemType<WispEssence>(), 6)
                .AddIngredient(ItemID.FallenStar, 4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

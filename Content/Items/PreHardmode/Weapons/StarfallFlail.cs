using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Flail hybrid melee/magic. Texture: StarfallFlail.png (32x32)
    public class StarfallFlail : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/StarfallFlail";
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;

            Item.damage = 27;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 6.5f;
            Item.crit = 4;

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 45;
            Item.useAnimation = 45;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(gold: 1, silver: 50);
            Item.rare = ItemRarityID.Orange;

            Item.shoot = ModContent.ProjectileType<StarfallFlailProjectile>();
            Item.shootSpeed = 12f;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            CometMana.AddStarTooltip(Mod, tooltips);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 8)
                .AddIngredient(ModContent.ItemType<StarboundGel>(), 6)
                .AddIngredient(ItemID.FallenStar, 4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

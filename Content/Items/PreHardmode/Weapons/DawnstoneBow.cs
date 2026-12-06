using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Busur awal dari Dawnstone. Texture: DawnstoneBow.png (28x52)
    public class DawnstoneBow : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/DawnstoneBow";
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 52;

            Item.damage = 12;
            Item.DamageType = DamageClass.Ranged;
            Item.knockBack = 1.8f;
            Item.crit = 4;

            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.autoReuse = false;
            Item.UseSound = SoundID.Item5;

            Item.value = Item.sellPrice(silver: 13, copper: 90);
            Item.rare = ItemRarityID.White;

            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 7.2f;
            Item.useAmmo = AmmoID.Arrow;
        }

        // Anak panah kayu berubah menjadi anak panah api
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity,
            ref int type, ref int damage, ref float knockback)
        {
            if (type == ProjectileID.WoodenArrowFriendly)
                type = ProjectileID.FireArrow;
        }

        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-4f, 0f);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<DawnstoneBar>(), 7)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

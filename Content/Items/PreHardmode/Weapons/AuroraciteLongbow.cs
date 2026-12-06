using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Busur panjang Auroracite. Setiap tembakan melepas bolt aurora pengejar. Texture: AuroraciteLongbow.png (32x60)
    public class AuroraciteLongbow : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/AuroraciteLongbow";

        private int shotCounter;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 60;

            Item.damage = 59;
            Item.DamageType = DamageClass.Ranged;
            Item.knockBack = 2f;
            Item.crit = 4;

            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.autoReuse = false;
            Item.UseSound = SoundID.Item5;

            Item.value = Item.sellPrice(silver: 85) * 4;
            Item.rare = ItemRarityID.Pink;

            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 10f;
            Item.useAmmo = AmmoID.Arrow;
        }

        // Anak panah kayu berubah menjadi anak panah beku
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity,
            ref int type, ref int damage, ref float knockback)
        {
            if (type == ProjectileID.WoodenArrowFriendly)
                type = ProjectileID.FrostburnArrow;
        }

        // Selain anak panah, melepas bolt ore pengejar
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            shotCounter++;
            if (shotCounter >= 1)
            {
                shotCounter = 0;
                OreBoltProjectile.Spawn(source, position, velocity.SafeNormalize(Vector2.UnitX) * 9f,
                    (int)(damage * 0.4f), knockback, player.whoAmI, 2, true, 1, DamageClass.Ranged);
            }
            return true;
        }

        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-4f, 0f);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AuroraciteBar>(), 10)
                .AddIngredient(ModContent.ItemType<AuroraScale>(), 5)
                .AddIngredient(ItemID.FallenStar, 4)
                .AddTile(ModContent.TileType<StarforgeAnvilTile>())
                .Register();
        }
    }
}

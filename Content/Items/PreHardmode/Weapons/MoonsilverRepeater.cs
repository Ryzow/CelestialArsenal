using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Busur cepat dari Moonsilver. Setiap tembakan ke-3 melepas bolt bulan pengejar. Texture: MoonsilverRepeater.png (28x52)
    public class MoonsilverRepeater : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/MoonsilverRepeater";

        private int shotCounter;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 52;

            Item.damage = 14;
            Item.DamageType = DamageClass.Ranged;
            Item.knockBack = 2f;
            Item.crit = 4;

            Item.useTime = 17;
            Item.useAnimation = 17;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item5;

            Item.value = Item.sellPrice(silver: 45);
            Item.rare = ItemRarityID.Blue;

            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 8.5f;
            Item.useAmmo = AmmoID.Arrow;
        }

        // Selain anak panah, melepas bolt ore pengejar
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            shotCounter++;
            if (shotCounter >= 3)
            {
                shotCounter = 0;
                OreBoltProjectile.Spawn(source, position, velocity.SafeNormalize(Vector2.UnitX) * 9f,
                    (int)(damage * 0.6f), knockback, player.whoAmI, 1, true, 1, DamageClass.Ranged);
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
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 9)
                .AddIngredient(ModContent.ItemType<MoonFang>(), 3)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

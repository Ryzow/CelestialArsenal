using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Tongkat sabit bulan. Texture: MoonsilverStaff.png (48x48)
    public class MoonsilverStaff : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/MoonsilverStaff";
        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 48;

            Item.damage = 19;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 3.5f;
            Item.crit = 4;
            Item.mana = 5;

            Item.useTime = 27;
            Item.useAnimation = 27;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item8;

            Item.value = Item.sellPrice(silver: 30);
            Item.rare = ItemRarityID.Blue;

            Item.shoot = ModContent.ProjectileType<OreBoltProjectile>();
            Item.shootSpeed = 9f;
        }

        // Melepas bolt bulan yang mengejar musuh
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 tip = position + velocity.SafeNormalize(Vector2.UnitX) * 34f;
            OreBoltProjectile.Spawn(source, tip, velocity, damage, knockback, player.whoAmI, 1, true, 1);
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 8)
                .AddIngredient(ItemID.FallenStar, 4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

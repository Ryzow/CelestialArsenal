using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Buffs;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Summoner setelah Eye of Cthulhu: memanggil Aurora Familiar. Texture: AuroraciteFamiliarStaff.png (48x48)
    public class AuroraciteFamiliarStaff : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/AuroraciteFamiliarStaff";

        public override void SetStaticDefaults()
        {
            ItemID.Sets.GamepadWholeScreenUseRange[Item.type] = true;
            ItemID.Sets.LockOnIgnoresCollision[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 48;

            Item.damage = 48;
            Item.DamageType = DamageClass.Summon;
            Item.knockBack = 2.5f;
            Item.mana = 12;
            Item.noMelee = true;

            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item44;

            Item.value = Item.sellPrice(silver: 90) * 4;
            Item.rare = ItemRarityID.Pink;

            Item.buffType = ModContent.BuffType<AuroraFamiliarBuff>();
            Item.shoot = ModContent.ProjectileType<AuroraFamiliarProjectile>();
        }

        // Minion muncul di posisi kursor
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity,
            ref int type, ref int damage, ref float knockback)
        {
            position = Main.MouseWorld;
            player.LimitPointToPlayerReachableArea(ref position);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2);
            Projectile projectile = Projectile.NewProjectileDirect(source, position, Vector2.Zero, type, damage, knockback, Main.myPlayer);
            projectile.originalDamage = Item.damage;
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AuroraciteBar>(), 10)
                .AddIngredient(ModContent.ItemType<AuroraScale>(), 5)
                .AddIngredient(ModContent.ItemType<GuardianCore>(), 2)
                .AddTile(ModContent.TileType<StarforgeAnvilTile>())
                .Register();
        }
    }
}

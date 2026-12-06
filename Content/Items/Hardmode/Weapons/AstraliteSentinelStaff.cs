using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Buffs;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Tongkat summoner dari Astralite. Texture: AstraliteSentinelStaff.png (48x48)
    public class AstraliteSentinelStaff : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/Weapons/AstraliteSentinelStaff";
        public override void SetStaticDefaults()
        {
            ItemID.Sets.GamepadWholeScreenUseRange[Item.type] = true;
            ItemID.Sets.LockOnIgnoresCollision[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 48;

            Item.damage = 24;
            Item.DamageType = DamageClass.Summon;
            Item.knockBack = 2.5f;
            Item.mana = 12;
            Item.noMelee = true;

            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item44;

            Item.value = Item.sellPrice(gold: 2, silver: 90);
            Item.rare = ItemRarityID.LightRed;

            Item.buffType = ModContent.BuffType<AstralSentinelBuff>();
            Item.shoot = ModContent.ProjectileType<AstralSentinelProjectile>();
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
            // Buff menjaga minion tetap hidup dan membuatnya bisa dilepas dengan benar
            player.AddBuff(Item.buffType, 2);
            Projectile projectile = Projectile.NewProjectileDirect(source, position, Vector2.Zero, type, damage, knockback, Main.myPlayer);
            projectile.originalDamage = Item.damage;
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AstraliteBar>(), 10)
                .AddIngredient(ModContent.ItemType<StellarCore>(), 4)
                .AddIngredient(ItemID.FallenStar, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

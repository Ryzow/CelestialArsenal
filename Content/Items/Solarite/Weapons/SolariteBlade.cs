using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    public class SolariteBlade : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Weapons/SolariteBlade";

        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 36;
            Item.damage = 49;
            Item.DamageType = DamageClass.Melee;
            Item.knockBack = 5f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.shoot = ModContent.ProjectileType<SolarWaveProjectile>();
            Item.shootSpeed = 9f;
            Item.value = Item.sellPrice(silver: 90) * 4;
            Item.rare = ItemRarityID.LightRed;
        }

        // Setiap ayunan melepaskan gelombang api yang menembus musuh
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 0.7f), knockback, player.whoAmI);
            return false;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<SolariteBar>(), 12)
                .AddIngredient(ModContent.ItemType<HoundFang>(), 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

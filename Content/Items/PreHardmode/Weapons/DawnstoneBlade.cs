using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Pedang awal dari Dawnstone (setara Iron/Silver). Texture: DawnstoneBlade.png (48x48)
    public class DawnstoneBlade : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/DawnstoneBlade";
        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 48;

            Item.damage = 14;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 4.2f;
            Item.crit = 4;

            Item.useTime = 23;
            Item.useAnimation = 23;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(silver: 15, copper: 50);
            Item.rare = ItemRarityID.White;

            Item.shoot = ModContent.ProjectileType<OreBoltProjectile>();
            Item.shootSpeed = 8f;
        }

        // Tiap ayunan melepas bolt fajar kecil (50% damage, tanpa mana)
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            OreBoltProjectile.Spawn(source, position, velocity, (int)(damage * 0.5f), knockback, player.whoAmI, 0, false, 1);
            return false;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(4))
            {
                Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                    DustID.GoldFlame, 0f, 0f, 100, default, 1f);
                d.noGravity = true;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<DawnstoneBar>(), 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

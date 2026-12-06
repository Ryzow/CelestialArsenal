using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Pedang besar dari Astralite (setelah Stellar Golem). Texture: AstraliteGreatsword.png (56x56)
    public class AstraliteGreatsword : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/Weapons/AstraliteGreatsword";
        public override void SetDefaults()
        {
            Item.width = 56;
            Item.height = 56;

            Item.damage = 44;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 6.5f;
            Item.crit = 6;

            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(gold: 3, silver: 42);
            Item.rare = ItemRarityID.LightRed;

            Item.shoot = ModContent.ProjectileType<OreBoltProjectile>();
            Item.shootSpeed = 10f;
        }

        // Tiap ayunan melepas dua bintang pengejar (50% damage)
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = -1; i <= 1; i += 2)
                OreBoltProjectile.Spawn(source, position, velocity.RotatedBy(i * 0.14f), (int)(damage * 0.5f), knockback,
                    player.whoAmI, 4, true, 1);
            return false;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                    DustID.PinkFairy, 0f, 0f, 100, default, 1.1f);
                d.noGravity = true;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AstraliteBar>(), 12)
                .AddIngredient(ModContent.ItemType<StellarCore>(), 4)
                .AddIngredient(ItemID.FallenStar, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

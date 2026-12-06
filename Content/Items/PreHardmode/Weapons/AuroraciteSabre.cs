using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Pedang lengkung dari Auroracite (setelah Eye of Cthulhu). Texture: AuroraciteSabre.png (48x48)
    public class AuroraciteSabre : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/AuroraciteSabre";
        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 48;

            Item.damage = 67;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 4.5f;
            Item.crit = 5;

            Item.useTime = 21;
            Item.useAnimation = 21;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(silver: 70, copper: 40) * 4;
            Item.rare = ItemRarityID.Pink;

            Item.shoot = ModContent.ProjectileType<OreBoltProjectile>();
            Item.shootSpeed = 11f;
        }

        // Tiap ayunan melepas gelombang aurora yang menembus 2 musuh (60% damage)
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            OreBoltProjectile.Spawn(source, position, velocity, (int)(damage * 0.6f), knockback, player.whoAmI, 2, false, 2);
            return false;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(4))
            {
                Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                    DustID.GreenTorch, 0f, 0f, 100, default, 1f);
                d.noGravity = true;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AuroraciteBar>(), 10)
                .AddIngredient(ModContent.ItemType<HuskCore>(), 4)
                .AddIngredient(ItemID.FallenStar, 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

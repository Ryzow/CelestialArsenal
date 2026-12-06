using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Senjata sinergi Surge: biasa saja di luar Surge, tetapi selama Celestial Surge setiap ayunan melepas tiga bintang pengejar.
    // Texture: CelestialSurgeblade.png (52x52)
    public class CelestialSurgeblade : ModItem, IHybridWeapon
    {
        public float EnergyMultiplier => 1.3f;

        public override void SetDefaults()
        {
            Item.width = 52;
            Item.height = 52;

            Item.damage = 56;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 6f;
            Item.crit = 6;

            Item.useTime = 27;
            Item.useAnimation = 27;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.LightRed;

            Item.shoot = ModContent.ProjectileType<OreBoltProjectile>();
            Item.shootSpeed = 10f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!player.GetModPlayer<HybridPlayer>().InSurge)
                return false;
            for (int i = -1; i <= 1; i++)
                OreBoltProjectile.Spawn(source, position, velocity.RotatedBy(i * 0.2f), (int)(damage * 0.55f), knockback,
                    player.whoAmI, 4, true, 2);
            return false;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (!Main.rand.NextBool(3))
                return;
            bool surge = player.GetModPlayer<HybridPlayer>().InSurge;
            Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                surge ? DustID.YellowStarDust : DustID.PinkFairy, 0f, 0f, 100, default, surge ? 1.4f : 1f);
            d.noGravity = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AstraliteBar>(), 10)
                .AddIngredient(ModContent.ItemType<StellarCore>(), 3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

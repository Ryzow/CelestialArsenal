using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Senjata berat: lambat, tetapi tiap hit memberi banyak Celestial Energy dan hit kritis meledakkan meteor kecil.
    // Texture: MeteorbreakerMaul.png (46x46)
    public class MeteorbreakerMaul : ModItem, IHybridWeapon
    {
        public float EnergyMultiplier => 2f;

        public override void SetDefaults()
        {
            Item.width = 46;
            Item.height = 46;

            Item.damage = 38;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 8.5f;
            Item.crit = 8;

            Item.useTime = 40;
            Item.useAnimation = 40;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(gold: 1, silver: 80);
            Item.rare = ItemRarityID.Orange;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (player.whoAmI != Main.myPlayer || !hit.Crit)
                return;
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Center, Vector2.Zero,
                ModContent.ProjectileType<CelestialBurstProjectile>(), System.Math.Max(10, hit.SourceDamage / 2), 5f,
                player.whoAmI, ai0: 0f);
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (!Main.rand.NextBool(3))
                return;
            Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                DustID.Torch, 0f, 0f, 100, default, 1.2f);
            d.noGravity = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MeteoriteBar, 14)
                .AddIngredient(ItemID.FallenStar, 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Setiap hit ke-3 memecah kristal menjadi ledakan sihir di musuh. Texture: ShardburstCutlass.png (44x44)
    public class ShardburstCutlass : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 44;

            Item.damage = 28;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 5f;
            Item.crit = 6;

            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(gold: 1, silver: 40);
            Item.rare = ItemRarityID.Orange;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            HybridPlayer hp = player.GetModPlayer<HybridPlayer>();
            if (++hp.CrystalHits < 3)
                return;
            hp.CrystalHits = 0;

            int damage = System.Math.Max(8, (int)(hit.SourceDamage * 0.7f));
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Center, Vector2.Zero,
                ModContent.ProjectileType<CelestialBurstProjectile>(), damage, 3f, player.whoAmI, ai0: 0f);
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (!Main.rand.NextBool(4))
                return;
            Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                DustID.BlueCrystalShard, 0f, 0f, 100, default, 1f);
            d.noGravity = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 10)
                .AddIngredient(ItemID.FallenStar, 4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

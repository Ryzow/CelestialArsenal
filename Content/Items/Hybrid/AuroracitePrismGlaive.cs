using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Spectrum Combo: makin banyak hit beruntun (maks 4), makin banyak Hybrid Wave tiap ayunan. Texture: AuroracitePrismGlaive.png (50x50)
    public class AuroracitePrismGlaive : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 50;
            Item.height = 50;

            Item.damage = 62;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 5.5f;
            Item.crit = 6;

            Item.useTime = 28;
            Item.useAnimation = 28;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.Pink;

            Item.shoot = ModContent.ProjectileType<HybridWaveProjectile>();
            Item.shootSpeed = 11f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int hits = player.GetModPlayer<HybridPlayer>().ComboHits;
            int waves = 1 + (hits + 1) / 2;   // 0-1 hit: 1, 2-3: 2, 4: 3
            float spread = 0.16f;
            for (int i = 0; i < waves; i++)
            {
                float angle = (i - (waves - 1) / 2f) * spread;
                HybridWaveProjectile.Spawn(source, position, velocity.RotatedBy(angle), (int)(damage * 0.7f), knockback,
                    player.whoAmI, false, 2);
            }
            return false;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (!Main.rand.NextBool(3))
                return;
            Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                DustID.GreenTorch, 0f, 0f, 100, default, 1.1f);
            d.noGravity = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AuroraciteBar>(), 12)
                .AddIngredient(ModContent.ItemType<AuroraScale>(), 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

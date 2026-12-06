using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Combo tiga ayunan: dua tebasan cepat, lalu penutup yang melepas tiga Hybrid Wave (6 mana).
    // Texture: StarweaverGladius.png (40x40)
    public class StarweaverGladius : ModItem, IHybridWeapon
    {
        public const int ManaCost = 6;
        public float EnergyMultiplier => 0.75f;
        private int combo;
        private uint lastUse;

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;

            Item.damage = 24;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 3.5f;
            Item.crit = 5;

            Item.useTime = 16;
            Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(gold: 1, silver: 30);
            Item.rare = ItemRarityID.Orange;

            Item.shoot = ModContent.ProjectileType<HybridWaveProjectile>();
            Item.shootSpeed = 10f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (Main.GameUpdateCount - lastUse > 50)
                combo = 0;
            lastUse = Main.GameUpdateCount;
            combo = (combo + 1) % 3;
            if (combo != 0)
                return false;

            int cost = player.GetModPlayer<HybridPlayer>().ManaCost(ManaCost);
            if (!player.CheckMana(cost, true))
                return false;
            player.manaRegenDelay = (int)player.maxRegenDelay;

            for (int i = -1; i <= 1; i++)
                HybridWaveProjectile.Spawn(source, position, velocity.RotatedBy(i * 0.18f), (int)(damage * 0.9f), knockback,
                    player.whoAmI, false, 1);
            return false;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (!Main.rand.NextBool(4))
                return;
            Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                combo == 1 ? DustID.PinkFairy : DustID.BlueTorch, 0f, 0f, 100, default, 1f);
            d.noGravity = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 8)
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 4)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

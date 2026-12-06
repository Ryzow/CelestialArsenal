using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Melee/Magic awal. Ayunan bergantian: fisik (gratis) -> sihir (5 mana, melepas Hybrid Wave).
    // Texture: TwilightTwinblades.png (40x40)
    public class TwilightTwinblades : ModItem
    {
        public const int ManaCost = 5;
        private bool nextSwingMagic;

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;

            Item.damage = 17;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 4f;
            Item.crit = 4;

            Item.useTime = 19;
            Item.useAnimation = 19;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(silver: 60);
            Item.rare = ItemRarityID.Blue;

            Item.shoot = ModContent.ProjectileType<HybridWaveProjectile>();
            Item.shootSpeed = 9f;
        }

        // Ayunan sihir hanya terjadi bila mana cukup; bila tidak, tetap mengayun secara fisik
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool magic = nextSwingMagic;
            nextSwingMagic = !nextSwingMagic;
            if (!magic)
                return false;

            int cost = player.GetModPlayer<HybridPlayer>().ManaCost(ManaCost);
            if (!player.CheckMana(cost, true))
            {
                nextSwingMagic = false;
                return false;
            }
            player.manaRegenDelay = (int)player.maxRegenDelay;

            HybridWaveProjectile.Spawn(source, position, velocity, (int)(damage * 0.8f), knockback, player.whoAmI, false, 0);
            return false;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (!Main.rand.NextBool(3))
                return;
            Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                nextSwingMagic ? DustID.PurpleTorch : DustID.GoldFlame, 0f, 0f, 100, default, 1f);
            d.noGravity = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<DawnstoneBar>(), 6)
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

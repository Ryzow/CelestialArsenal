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
    // Klik kiri: tebasan fisik yang mengisi Celestial Energy.
    // Klik kanan: Starlance (12 mana) - tiga bintang pengejar; jika Energy >= 30, 30 Energy diubah menjadi Hybrid Wave besar.
    // Texture: AstralitePhaseSaber.png (50x50)
    public class AstralitePhaseSaber : ModItem
    {
        public const int AltManaCost = 12;
        public const float AltEnergyCost = 30f;

        public override void SetDefaults()
        {
            Item.width = 50;
            Item.height = 50;

            Item.damage = 50;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 6f;
            Item.crit = 6;

            Item.useTime = 26;
            Item.useAnimation = 26;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(gold: 4);
            Item.rare = ItemRarityID.LightRed;

            Item.shoot = ModContent.ProjectileType<HybridWaveProjectile>();
            Item.shootSpeed = 11f;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                int cost = player.GetModPlayer<HybridPlayer>().ManaCost(AltManaCost);
                if (player.statMana < cost)
                    return false;
                Item.useTime = 30;
                Item.useAnimation = 30;
                Item.useStyle = ItemUseStyleID.Shoot;
                Item.noMelee = true;
                Item.UseSound = SoundID.Item9;
            }
            else
            {
                Item.useTime = 26;
                Item.useAnimation = 26;
                Item.useStyle = ItemUseStyleID.Swing;
                Item.noMelee = false;
                Item.UseSound = SoundID.Item1;
            }
            return true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse != 2)
                return false;   // tebasan fisik saja

            int cost = player.GetModPlayer<HybridPlayer>().ManaCost(AltManaCost);
            if (!player.CheckMana(cost, true))
                return false;
            player.manaRegenDelay = (int)player.maxRegenDelay;

            for (int i = -1; i <= 1; i++)
                OreBoltProjectile.Spawn(source, position, velocity.RotatedBy(i * 0.16f), (int)(damage * 0.6f), knockback,
                    player.whoAmI, 4, true, 3);

            HybridPlayer hp = player.GetModPlayer<HybridPlayer>();
            if (hp.TrySpendEnergy(AltEnergyCost))
                HybridWaveProjectile.Spawn(source, position, velocity * 0.9f, (int)(damage * 1.4f), knockback, player.whoAmI, true, 4);
            return false;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (!Main.rand.NextBool(3))
                return;
            Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                DustID.PinkFairy, 0f, 0f, 100, default, 1.1f);
            d.noGravity = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AstraliteBar>(), 12)
                .AddIngredient(ModContent.ItemType<StellarCore>(), 3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

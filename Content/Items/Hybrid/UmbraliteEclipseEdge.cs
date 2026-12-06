using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Klik kiri: tebasan cepat yang mengisi Energy (+20%).
    // Klik kanan: Phase Dash ke arah kursor (20 Energy), meledakkan energi sepanjang jalur. Texture: UmbraliteEclipseEdge.png (48x48)
    public class UmbraliteEclipseEdge : ModItem, IHybridWeapon
    {
        public const float DashEnergyCost = 20f;
        public float EnergyMultiplier => 1.2f;

        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 48;

            Item.damage = 78;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 5f;
            Item.crit = 8;

            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(gold: 8);
            Item.rare = ItemRarityID.LightPurple;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                HybridPlayer hp = player.GetModPlayer<HybridPlayer>();
                if (hp.Energy < DashEnergyCost || hp.DashTimer > 0)
                    return false;
                Item.UseSound = SoundID.Item8;
            }
            else
            {
                Item.UseSound = SoundID.Item1;
            }
            return true;
        }

        public override bool? UseItem(Player player)
        {
            if (player.altFunctionUse == 2 && player.whoAmI == Main.myPlayer)
            {
                HybridPlayer hp = player.GetModPlayer<HybridPlayer>();
                if (hp.TrySpendEnergy(DashEnergyCost))
                {
                    Vector2 dir = Main.MouseWorld - player.Center;
                    hp.StartDash(dir, System.Math.Max(10, (int)(player.GetTotalDamage<MeleeMagicDamageClass>().ApplyTo(Item.damage) * 0.6f)));
                    for (int i = 0; i < 14; i++)
                    {
                        Dust d = Dust.NewDustPerfect(player.Center, DustID.PurpleTorch,
                            Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.3f);
                        d.noGravity = true;
                    }
                }
            }
            return null;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (!Main.rand.NextBool(3))
                return;
            Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                DustID.PurpleTorch, 0f, 0f, 100, default, 1.1f);
            d.noGravity = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<UmbraliteBar>(), 12)
                .AddIngredient(ItemID.SoulofFright, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

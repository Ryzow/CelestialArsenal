using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Tools
{
    // Pickaxe power 85. Texture: AstralitePickaxe.png (40x40, pixel art 20x20 yang diperbesar 2x)
    public class AstralitePickaxe : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/Tools/AstralitePickaxe";
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;

            Item.damage = 26;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 4f;
            Item.crit = 4;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 10;
            Item.useAnimation = 14;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.pick = 85;

            Item.value = Item.sellPrice(gold: 3, silver: 68);
            Item.rare = ItemRarityID.LightRed;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                    DustID.PinkFairy, 0f, 0f, 100, default, 1f);
                d.noGravity = true;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AstraliteBar>(), 14)
                .AddIngredient(ModContent.ItemType<StellarCore>(), 3)
                .AddIngredient(ItemID.FallenStar, 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

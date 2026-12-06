using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Tools
{
    // Pickaxe power 50. Texture: MoonsilverPickaxe.png (40x40, pixel art 20x20 yang diperbesar 2x)
    public class MoonsilverPickaxe : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Tools/MoonsilverPickaxe";
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;

            Item.damage = 8;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 2.5f;
            Item.crit = 4;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 15;
            Item.useAnimation = 21;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.pick = 50;

            Item.value = Item.sellPrice(silver: 41, copper: 40);
            Item.rare = ItemRarityID.Blue;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                    DustID.WhiteTorch, 0f, 0f, 100, default, 1f);
                d.noGravity = true;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 12)
                .AddRecipeGroup(RecipeGroupID.Wood, 4)
                .AddIngredient(ItemID.FallenStar, 2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

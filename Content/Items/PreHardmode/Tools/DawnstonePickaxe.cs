using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Tools
{
    // Pickaxe power 45. Texture: DawnstonePickaxe.png (40x40, pixel art 20x20 yang diperbesar 2x)
    public class DawnstonePickaxe : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Tools/DawnstonePickaxe";
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;

            Item.damage = 6;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 2.5f;
            Item.crit = 4;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 16;
            Item.useAnimation = 22;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.pick = 45;

            Item.value = Item.sellPrice(silver: 22, copper: 70);
            Item.rare = ItemRarityID.White;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                    DustID.GoldFlame, 0f, 0f, 100, default, 1f);
                d.noGravity = true;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<DawnstoneBar>(), 12)
                .AddRecipeGroup(RecipeGroupID.Wood, 4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

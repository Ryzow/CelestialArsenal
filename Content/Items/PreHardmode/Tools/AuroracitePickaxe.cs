using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Tools
{
    // Pickaxe power 55. Texture: AuroracitePickaxe.png (40x40, pixel art 20x20 yang diperbesar 2x)
    public class AuroracitePickaxe : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Tools/AuroracitePickaxe";
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;

            Item.damage = 31;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 3f;
            Item.crit = 4;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 14;
            Item.useAnimation = 20;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.pick = 140;

            Item.value = Item.sellPrice(silver: 78, copper: 90) * 4;
            Item.rare = ItemRarityID.Pink;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                    DustID.GreenTorch, 0f, 0f, 100, default, 1f);
                d.noGravity = true;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AuroraciteBar>(), 12)
                .AddIngredient(ModContent.ItemType<StarboundGel>(), 6)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

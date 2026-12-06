using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Tools
{
    // Texture: SolaritePickaxe.png (40x40)
    public class SolaritePickaxe : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Tools/SolaritePickaxe";

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.damage = 31;
            Item.DamageType = DamageClass.Melee;
            Item.knockBack = 3f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 15;
            Item.useAnimation = 22;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.pick = 110;
            Item.value = Item.sellPrice(silver: 60) * 4;
            Item.rare = ItemRarityID.LightRed;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                    DustID.OrangeTorch, 0f, 0f, 100, default, 1f);
                d.noGravity = true;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<SolariteBar>(), 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

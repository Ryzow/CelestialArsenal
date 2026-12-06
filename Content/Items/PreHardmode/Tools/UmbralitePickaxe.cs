using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Tools
{
    // Pickaxe power 70. Texture: UmbralitePickaxe.png (40x40, pixel art 20x20 yang diperbesar 2x)
    public class UmbralitePickaxe : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Tools/UmbralitePickaxe";
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;

            Item.damage = 48;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 4f;
            Item.crit = 4;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 12;
            Item.useAnimation = 17;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.pick = 190;

            Item.value = Item.sellPrice(gold: 1, silver: 86) * 4;
            Item.rare = ItemRarityID.LightPurple;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                    DustID.PurpleTorch, 0f, 0f, 100, default, 1f);
                d.noGravity = true;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<UmbraliteBar>(), 14)
                .AddIngredient(ItemID.Bone, 8)
                .AddIngredient(ItemID.SoulofNight, 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

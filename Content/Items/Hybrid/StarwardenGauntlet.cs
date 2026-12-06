using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Texture: StarwardenGauntlet.png (28x28)
    public class StarwardenGauntlet : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.defense = 2;
            Item.value = Item.sellPrice(gold: 1, silver: 50);
            Item.rare = ItemRarityID.Orange;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetKnockback<MeleeMagicDamageClass>() += 0.15f;
            player.GetModPlayer<HybridPlayer>().Ward = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 8)
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

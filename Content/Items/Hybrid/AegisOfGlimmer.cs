using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Texture: AegisOfGlimmer.png (28x28)
    public class AegisOfGlimmer : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.defense = 2;
            Item.value = Item.sellPrice(gold: 1, silver: 40);
            Item.rare = ItemRarityID.Orange;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<HybridPlayer>().Aegis = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 6)
                .AddIngredient(ModContent.ItemType<DawnstoneBar>(), 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

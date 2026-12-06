using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Texture: LunarWhetstone.png (26x26)
    public class LunarWhetstone : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.accessory = true;
            Item.value = Item.sellPrice(gold: 1, silver: 20);
            Item.rare = ItemRarityID.Orange;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<HybridPlayer>().BurstDamageBonus = 0.5f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 6)
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

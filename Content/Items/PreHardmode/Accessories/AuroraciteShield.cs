using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Accessories
{
    // Texture: AuroraciteShield.png (24x28)
    public class AuroraciteShield : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Accessories/AuroraciteShield";

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 28;
            Item.accessory = true;
            Item.defense = 8;
            Item.value = Item.sellPrice(silver: 90) * 4;
            Item.rare = ItemRarityID.Pink;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // Di bawah 50% HP: pengurangan damage tambahan
            if (player.statLife < player.statLifeMax2 / 2)
                player.endurance += 0.14f;
            player.buffImmune[BuffID.Chilled] = true;
            player.buffImmune[BuffID.Frostburn] = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AuroraciteBar>(), 8)
                .AddIngredient(ModContent.ItemType<AuroraScale>(), 4)
                .AddIngredient(ModContent.ItemType<GuardianCore>(), 1)
                .AddTile(ModContent.TileType<StarforgeAnvilTile>())
                .Register();
        }
    }
}

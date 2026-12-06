using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Accessories
{
    
    public class CarapaceBand : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Accessories/CarapaceBand";

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 28;
            Item.accessory = true;
            Item.value = Item.sellPrice(silver: 90) * 4;
            Item.rare = ItemRarityID.LightRed;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statDefense += 5;
            player.endurance += 0.09f;
            player.GetModPlayer<CelestialArsenalPlayer>().CarapaceBand = true; // memantulkan damage ke penyerang
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<ScarabCarapace>(), 12)
                .AddIngredient(ModContent.ItemType<SolariteBar>(), 5)
                .AddIngredient(ItemID.Leather, 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Legs)]
    public class SolariteLeggings : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Armor/SolariteLeggings";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 70) * 4;
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 7;
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.18f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<SolariteBar>(), 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

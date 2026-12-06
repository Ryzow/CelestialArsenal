using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Legs)]
    public class CometGreaves : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/CometGreaves";
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 160);
            Item.rare = ItemRarityID.Orange;
            Item.defense = 5;
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.07f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<StarfallGreaves>())
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 8)
                .AddIngredient(ItemID.MeteoriteBar, 5)
                .AddTile(TileID.Anvils)
                .AddCondition(Condition.TimeNight)
                .Register();
        }
    }
}

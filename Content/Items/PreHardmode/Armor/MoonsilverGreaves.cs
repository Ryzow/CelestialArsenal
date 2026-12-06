using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Texture: MoonsilverGreaves.png (ikon), MoonsilverGreaves_Legs.png (dipakai di kaki)
    [AutoloadEquip(EquipType.Legs)]
    public class MoonsilverGreaves : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/MoonsilverGreaves";
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 31;
            Item.value = Item.sellPrice(silver: 36, copper: 20);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 4;
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.07f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 10)
                .AddIngredient(ItemID.FallenStar, 2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

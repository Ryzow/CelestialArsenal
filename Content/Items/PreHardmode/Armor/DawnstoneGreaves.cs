using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Armor
{
    // Texture: DawnstoneGreaves.png (ikon), DawnstoneGreaves_Legs.png (dipakai di karakter)
    [AutoloadEquip(EquipType.Legs)]
    public class DawnstoneGreaves : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/DawnstoneGreaves";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 31;
            Item.value = Item.sellPrice(silver: 22);
            Item.rare = ItemRarityID.White;
            Item.defense = 3;
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.06f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<DawnstoneBar>(), 10)
                .AddIngredient(ModContent.ItemType<DawnShard>(), 3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

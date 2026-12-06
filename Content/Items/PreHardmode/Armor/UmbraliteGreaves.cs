using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Texture: UmbraliteGreaves.png (ikon), UmbraliteGreaves_Legs.png (dipakai di kaki)
    [AutoloadEquip(EquipType.Legs)]
    public class UmbraliteGreaves : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/UmbraliteGreaves";
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(gold: 1, silver: 68) * 4;
            Item.rare = ItemRarityID.LightPurple;
            Item.defense = 10;
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.16f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<UmbraliteBar>(), 12)
                .AddIngredient(ItemID.SoulofSight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

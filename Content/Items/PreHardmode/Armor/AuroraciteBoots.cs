using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Armor
{
    // Texture: AuroraciteBoots.png (ikon), AuroraciteBoots_Legs.png (dipakai di karakter)
    [AutoloadEquip(EquipType.Legs)]
    public class AuroraciteBoots : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/AuroraciteBoots";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 70) * 4;
            Item.rare = ItemRarityID.Pink;
            Item.defense = 8;
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.14f;
            player.GetDamage(DamageClass.Generic) += 0.07f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AuroraciteBar>(), 10)
                .AddIngredient(ModContent.ItemType<AuroraScale>(), 5)
                .AddTile(ModContent.TileType<StarforgeAnvilTile>())
                .Register();
        }
    }
}

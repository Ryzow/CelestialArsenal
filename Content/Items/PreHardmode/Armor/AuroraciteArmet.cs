using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Armor
{
    // Auroracite Armet (Hybrid): ikon AuroraciteArmet.png, equip AuroraciteArmet_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class AuroraciteArmet : ModItem, ISetHelm
    {
        public string SetId => "Auroracite";
        public HelmRole Role => HelmRole.Hybrid;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/AuroraciteArmet";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 60) * 4;
            Item.rare = ItemRarityID.Pink;
            Item.defense = 8;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MeleeMagicDamageClass>() += 0.12f;
            player.GetCritChance<MeleeMagicDamageClass>() += 8;
            player.statManaMax2 += 64;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AuroraciteBar>(), 8)
                .AddIngredient(ModContent.ItemType<AuroraScale>(), 4)
                .AddTile(ModContent.TileType<StarforgeAnvilTile>())
                .Register();
        }
    }
}

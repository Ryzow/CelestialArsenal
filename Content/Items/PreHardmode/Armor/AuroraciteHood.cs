using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Armor
{
    // Texture: AuroraciteHood.png (ikon), AuroraciteHood_Head.png (dipakai di karakter)
    [AutoloadEquip(EquipType.Head)]
    public class AuroraciteHood : ModItem, ISetHelm
    {
        public string SetId => "Auroracite";
        public HelmRole Role => HelmRole.Summoner;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/AuroraciteHood";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 27;
            Item.value = Item.sellPrice(silver: 60) * 4;
            Item.rare = ItemRarityID.Pink;
            Item.defense = 8;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Summon) += 0.12f;
            player.maxMinions += 1;
            player.maxTurrets += 1;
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

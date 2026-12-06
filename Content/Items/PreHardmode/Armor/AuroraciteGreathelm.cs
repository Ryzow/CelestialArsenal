using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Armor
{
    // Auroracite Greathelm (Melee): ikon AuroraciteGreathelm.png, equip AuroraciteGreathelm_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class AuroraciteGreathelm : ModItem, ISetHelm
    {
        public string SetId => "Auroracite";
        public HelmRole Role => HelmRole.Melee;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/AuroraciteGreathelm";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 60) * 4;
            Item.rare = ItemRarityID.Pink;
            Item.defense = 10;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.12f;
            player.GetCritChance(DamageClass.Melee) += 8;
            player.GetAttackSpeed(DamageClass.Melee) += 0.09f;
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

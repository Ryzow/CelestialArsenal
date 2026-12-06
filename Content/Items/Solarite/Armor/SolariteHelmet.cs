using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Head)]
    public class SolariteHelmet : ModItem, ISetHelm
    {
        public string SetId => "Solarite";
        public HelmRole Role => HelmRole.Melee;

        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Armor/SolariteHelmet";

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 22;
            Item.value = Item.sellPrice(silver: 70) * 4;
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 7;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Melee) += 8;
            Lighting.AddLight(player.Center, 0.5f, 0.28f, 0.06f);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<SolariteBar>(), 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

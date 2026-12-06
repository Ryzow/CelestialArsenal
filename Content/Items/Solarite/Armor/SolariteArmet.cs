using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Solarite Armet (Hybrid): ikon SolariteArmet.png, equip SolariteArmet_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class SolariteArmet : ModItem, ISetHelm
    {
        public string SetId => "Solarite";
        public HelmRole Role => HelmRole.Hybrid;

        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Armor/SolariteArmet";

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
            player.GetDamage<MeleeMagicDamageClass>() += 0.09f;
            player.GetCritChance<MeleeMagicDamageClass>() += 6;
            player.statManaMax2 += 30;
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

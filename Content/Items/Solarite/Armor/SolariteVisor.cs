using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Solarite Visor (Ranger): ikon SolariteVisor.png, equip SolariteVisor_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class SolariteVisor : ModItem, ISetHelm
    {
        public string SetId => "Solarite";
        public HelmRole Role => HelmRole.Ranger;

        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Armor/SolariteVisor";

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
            player.GetDamage(DamageClass.Ranged) += 0.09f;
            player.GetCritChance(DamageClass.Ranged) += 6;
            player.ammoCost80 = true;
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

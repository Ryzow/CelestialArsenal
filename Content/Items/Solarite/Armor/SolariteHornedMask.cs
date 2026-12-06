using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Solarite Horned Mask (Summoner): ikon SolariteHornedMask.png, equip SolariteHornedMask_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class SolariteHornedMask : ModItem, ISetHelm
    {
        public string SetId => "Solarite";
        public HelmRole Role => HelmRole.Summoner;

        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Armor/SolariteHornedMask";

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
            player.GetDamage(DamageClass.Summon) += 0.09f;
            player.maxMinions += 1;
            player.maxTurrets += 1;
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

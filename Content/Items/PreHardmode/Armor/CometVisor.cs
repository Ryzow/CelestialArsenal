using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Comet Visor (Ranger): ikon CometVisor.png, equip CometVisor_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class CometVisor : ModItem, ISetHelm
    {
        public string SetId => "Comet";
        public HelmRole Role => HelmRole.Ranger;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/CometVisor";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 180);
            Item.rare = ItemRarityID.Orange;
            Item.defense = 5;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += 0.08f;
            player.GetCritChance(DamageClass.Ranged) += 5;
            player.ammoCost75 = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<StarfallVisor>())
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 6)
                .AddIngredient(ItemID.MeteoriteBar, 4)
                .AddTile(TileID.Anvils)
                .AddCondition(Condition.TimeNight)
                .Register();
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Head)]
    public class CometHood : ModItem, ISetHelm
    {
        public string SetId => "Comet";
        public HelmRole Role => HelmRole.Hybrid;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/CometHood";
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 27;
            Item.value = Item.sellPrice(silver: 180);
            Item.rare = ItemRarityID.Orange;
            Item.defense = 5;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MeleeMagicDamageClass>() += 0.06f;
            player.statManaMax2 += 40;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<StarfallHood>())
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 6)
                .AddIngredient(ItemID.MeteoriteBar, 4)
                .AddTile(TileID.Anvils)
                .AddCondition(Condition.TimeNight)
                .Register();
        }
    }
}

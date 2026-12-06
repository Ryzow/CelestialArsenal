using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Texture: MoonsilverHood.png (ikon), MoonsilverHood_Head.png (dipakai di kepala)
    [AutoloadEquip(EquipType.Head)]
    public class MoonsilverHood : ModItem, ISetHelm
    {
        public string SetId => "Moonsilver";
        public HelmRole Role => HelmRole.Hybrid;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/MoonsilverHood";
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 26;
            Item.value = Item.sellPrice(silver: 29);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 4;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MeleeMagicDamageClass>() += 0.06f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 8)
                .AddIngredient(ItemID.FallenStar, 2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

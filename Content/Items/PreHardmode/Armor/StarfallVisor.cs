using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Armor
{
    // Starfall Visor (Ranger): ikon StarfallVisor.png, equip StarfallVisor_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class StarfallVisor : ModItem, ISetHelm
    {
        public string SetId => "Starfall";
        public HelmRole Role => HelmRole.Ranger;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/StarfallVisor";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 90);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 4;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += 0.05f;
            player.GetCritChance(DamageClass.Ranged) += 4;
            player.ammoCost80 = true;
        }

        public override void AddRecipes()
        {
            foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar })
            {
                CreateRecipe()
                    .AddIngredient(bar, 8)
                    .AddIngredient(ItemID.FallenStar, 6)
                    .AddTile(TileID.Anvils)
                    .Register();
            }
        }
    }
}

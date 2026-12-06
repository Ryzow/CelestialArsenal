using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Moonsilver Visor (Ranger): ikon MoonsilverVisor.png, equip MoonsilverVisor_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class MoonsilverVisor : ModItem, ISetHelm
    {
        public string SetId => "Moonsilver";
        public HelmRole Role => HelmRole.Ranger;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/MoonsilverVisor";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 29);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 4;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += 0.06f;
            player.GetCritChance(DamageClass.Ranged) += 4;
            player.ammoCost80 = true;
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

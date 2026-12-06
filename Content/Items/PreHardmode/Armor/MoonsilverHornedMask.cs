using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Moonsilver Horned Mask (Summoner): ikon MoonsilverHornedMask.png, equip MoonsilverHornedMask_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class MoonsilverHornedMask : ModItem, ISetHelm
    {
        public string SetId => "Moonsilver";
        public HelmRole Role => HelmRole.Summoner;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/MoonsilverHornedMask";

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
            player.GetDamage(DamageClass.Summon) += 0.06f;
            player.maxMinions += 1;
            player.maxTurrets += 1;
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

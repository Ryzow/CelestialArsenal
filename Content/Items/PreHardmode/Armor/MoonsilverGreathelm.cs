using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Moonsilver Greathelm (Melee): ikon MoonsilverGreathelm.png, equip MoonsilverGreathelm_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class MoonsilverGreathelm : ModItem, ISetHelm
    {
        public string SetId => "Moonsilver";
        public HelmRole Role => HelmRole.Melee;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/MoonsilverGreathelm";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 29);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 5;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.06f;
            player.GetCritChance(DamageClass.Melee) += 4;
            player.GetAttackSpeed(DamageClass.Melee) += 0.04f;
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

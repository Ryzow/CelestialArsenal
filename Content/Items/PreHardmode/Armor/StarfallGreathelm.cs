using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Armor
{
    // Starfall Greathelm (Melee): ikon StarfallGreathelm.png, equip StarfallGreathelm_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class StarfallGreathelm : ModItem, ISetHelm
    {
        public string SetId => "Starfall";
        public HelmRole Role => HelmRole.Melee;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/StarfallGreathelm";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 90);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 5;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.05f;
            player.GetCritChance(DamageClass.Melee) += 4;
            player.GetAttackSpeed(DamageClass.Melee) += 0.04f;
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

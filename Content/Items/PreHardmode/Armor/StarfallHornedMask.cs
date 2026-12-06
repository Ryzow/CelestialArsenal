using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Armor
{
    // Starfall Horned Mask (Summoner): ikon StarfallHornedMask.png, equip StarfallHornedMask_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class StarfallHornedMask : ModItem, ISetHelm
    {
        public string SetId => "Starfall";
        public HelmRole Role => HelmRole.Summoner;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/StarfallHornedMask";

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
            player.GetDamage(DamageClass.Summon) += 0.05f;
            player.maxMinions += 1;
            player.maxTurrets += 1;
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

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Accessories
{
    // Texture: StarfallMantle.png (28x26)
    [AutoloadEquip(EquipType.Back)]
    public class StarfallMantle : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Accessories/StarfallMantle";
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 26;
            Item.accessory = true;
            Item.defense = 3;
            Item.value = Item.sellPrice(gold: 1, silver: 50);
            Item.rare = ItemRarityID.Orange;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statManaMax2 += 20;
            player.GetModPlayer<CelestialArsenalPlayer>().StarfallMantle = true; // lingkaran bintang saat terkena damage
        }

        public override void AddRecipes()
        {
            foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar })
            {
                CreateRecipe()
                    .AddIngredient(ModContent.ItemType<CelestiteBar>(), 6)
                    .AddIngredient(ModContent.ItemType<HuskCore>(), 6)
                    .AddIngredient(bar, 8)
                    .AddIngredient(ItemID.FallenStar, 8)
                    .AddTile(TileID.Anvils)
                    .Register();
            }
        }
    }
}

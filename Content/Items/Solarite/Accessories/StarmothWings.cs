using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Accessories
{
    [AutoloadEquip(EquipType.Wings)]
    public class StarmothWings : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Accessories/StarmothWings";

        public override void SetStaticDefaults()
        {
            // Waktu terbang pendek: sayap awal untuk pre-hardmode
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(100, 5.5f, 0.9f);
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 28;
            Item.accessory = true;
            Item.value = Item.sellPrice(silver: 90) * 4;
            Item.rare = ItemRarityID.LightRed;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<CelestialArsenalPlayer>().MothWings = true; // jejak debu bintang saat terbang
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<MothScale>(), 18)
                .AddIngredient(ModContent.ItemType<RadiantAlloy>(), 4)
                .AddIngredient(ItemID.Feather, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

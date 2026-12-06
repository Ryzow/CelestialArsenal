using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Accessories
{
    
    public class SolarEmblem : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Accessories/SolarEmblem";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.value = Item.sellPrice(silver: 90) * 4;
            Item.rare = ItemRarityID.LightRed;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 0.12f;
            player.GetCritChance(DamageClass.Generic) += 3;
            player.GetModPlayer<CelestialArsenalPlayer>().SolarEmblem = true; // semua serangan membakar musuh
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<RadiantAlloy>(), 6)
                .AddIngredient(ItemID.FallenStar, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

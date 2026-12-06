using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Accessories
{
    
    public class EmberScroll : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Accessories/EmberScroll";

        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 36;
            Item.accessory = true;
            Item.value = Item.sellPrice(silver: 90) * 4;
            Item.rare = ItemRarityID.LightRed;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statManaMax2 += 60;
            player.GetCritChance(DamageClass.Magic) += 8;
            player.manaCost -= 0.11f;
            player.GetModPlayer<CelestialArsenalPlayer>().EmberScroll = true; // serangan sihir mengembalikan mana
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<FlareEssence>(), 10)
                .AddIngredient(ItemID.Silk, 8)
                .AddIngredient(ModContent.ItemType<RadiantAlloy>(), 3)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

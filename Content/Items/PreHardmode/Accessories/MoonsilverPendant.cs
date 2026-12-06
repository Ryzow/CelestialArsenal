using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Accessories
{
    // Texture: MoonsilverPendant.png (26x23)
    public class MoonsilverPendant : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Accessories/MoonsilverPendant";

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 23;
            Item.accessory = true;
            Item.defense = 0;
            Item.value = Item.sellPrice(silver: 60);
            Item.rare = ItemRarityID.Blue;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetCritChance(DamageClass.Generic) += 6;
            if (!Main.dayTime)
                player.statDefense += 3;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 6)
                .AddIngredient(ModContent.ItemType<MoonFang>(), 3)
                .AddIngredient(ItemID.Chain, 1)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

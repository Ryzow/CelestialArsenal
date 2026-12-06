using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Accessories
{
    // Texture: DawnstoneBand.png (26x22)
    public class DawnstoneBand : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Accessories/DawnstoneBand";

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 22;
            Item.accessory = true;
            Item.defense = 1;
            Item.value = Item.sellPrice(silver: 40);
            Item.rare = ItemRarityID.White;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.lifeRegen += 2;
            if (Main.dayTime)
                player.GetDamage(DamageClass.Generic) += 0.06f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<DawnstoneBar>(), 8)
                .AddIngredient(ModContent.ItemType<DawnShard>(), 4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Texture: StellarRhythmCharm.png (28x28)
    public class StellarRhythmCharm : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.value = Item.sellPrice(gold: 3);
            Item.rare = ItemRarityID.LightRed;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<HybridPlayer>().Rhythm = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<DuelistsSigil>())
                .AddIngredient(ModContent.ItemType<AstraliteBar>(), 6)
                .AddIngredient(ModContent.ItemType<StellarCore>(), 2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

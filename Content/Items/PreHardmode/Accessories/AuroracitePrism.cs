using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Accessories
{
    // Texture: AuroracitePrism.png (32x30)
    public class AuroracitePrism : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Accessories/AuroracitePrism";
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 30;
            Item.accessory = true;
            Item.defense = 4;
            Item.value = Item.sellPrice(silver: 64, copper: 90) * 4;
            Item.rare = ItemRarityID.Pink;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetCritChance<MeleeMagicDamageClass>() += 8;
            player.statManaMax2 += 48;
            player.manaRegenBonus += 20;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AuroraciteBar>(), 8)
                .AddIngredient(ModContent.ItemType<HuskCore>(), 5)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

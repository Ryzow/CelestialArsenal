using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Consumables
{
    // Memberi buff Inferno (api di sekitar pemain)
    public class SunbrewPotion : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Consumables/SunbrewPotion";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 20;
        }

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 28;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.useAnimation = 17;
            Item.useTime = 17;
            Item.useTurn = true;
            Item.UseSound = SoundID.Item3;
            Item.consumable = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.buffType = BuffID.Inferno;
            Item.buffTime = 4 * 60 * 60;
            Item.value = Item.sellPrice(silver: 4) * 4;
            Item.rare = ItemRarityID.LightRed;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BottledWater, 1)
                .AddIngredient(ModContent.ItemType<SunGel>(), 2)
                .AddIngredient(ItemID.Fireblossom, 1)
                .AddTile(TileID.Bottles)
                .Register();
        }
    }
}

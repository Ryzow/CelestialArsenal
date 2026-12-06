using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Buffs;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Consumables
{
    // Texture: StarlightElixir.png (20x26)
    public class StarlightElixir : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Consumables/StarlightElixir";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 20;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 26;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.useAnimation = 17;
            Item.useTime = 17;
            Item.useTurn = true;
            Item.UseSound = SoundID.Item3;
            Item.consumable = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 5);
            Item.rare = ItemRarityID.Orange;
            Item.buffType = ModContent.BuffType<StarlightElixirBuff>();
            Item.buffTime = 28800; // 8 menit
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BottledWater)
                .AddIngredient(ItemID.FallenStar)
                .AddIngredient(ModContent.ItemType<CelestiteOre>())
                .AddTile(TileID.Bottles)
                .Register();
        }
    }
}

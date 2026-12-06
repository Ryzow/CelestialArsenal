using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Buffs;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Ramuan Melee/Magic Pre-Hardmode. Texture: StargazersTonic.png (20x28)
    public class StargazersTonic : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 20;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 28;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.useAnimation = 17;
            Item.useTime = 17;
            Item.useTurn = true;
            Item.UseSound = SoundID.Item3;
            Item.maxStack = 30;
            Item.consumable = true;
            Item.buffType = ModContent.BuffType<StargazersTonicBuff>();
            Item.buffTime = 18000;
            Item.value = Item.sellPrice(silver: 4);
            Item.rare = ItemRarityID.Green;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BottledWater)
                .AddIngredient(ItemID.FallenStar)
                .AddIngredient(ItemID.Daybloom)
                .AddIngredient(ModContent.ItemType<DawnShard>())
                .AddTile(TileID.Bottles)
                .Register();
        }
    }
}

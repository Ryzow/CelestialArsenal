using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Buffs;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Consumables
{
    // Texture: DawnlightDraught.png (20x26)
    public class DawnlightDraught : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Consumables/DawnlightDraught";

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
            Item.value = Item.sellPrice(silver: 3);
            Item.rare = ItemRarityID.White;
            Item.buffType = ModContent.BuffType<DawnlightBuff>();
            Item.buffTime = 21600;   // 6 menit
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BottledWater)
                .AddIngredient(ModContent.ItemType<DawnShard>())
                .AddIngredient(ItemID.Daybloom)
                .AddTile(TileID.Bottles)
                .Register();
        }
    }
}

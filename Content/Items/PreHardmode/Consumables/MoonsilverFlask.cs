using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Buffs;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Consumables
{
    // Texture: MoonsilverFlask.png (24x26)
    public class MoonsilverFlask : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Consumables/MoonsilverFlask";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 20;
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 26;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.useAnimation = 17;
            Item.useTime = 17;
            Item.useTurn = true;
            Item.UseSound = SoundID.Item3;
            Item.consumable = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 4);
            Item.rare = ItemRarityID.Blue;
            Item.buffType = ModContent.BuffType<MoonFlaskBuff>();
            Item.buffTime = 21600;   // 6 menit
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BottledWater)
                .AddIngredient(ModContent.ItemType<MoonFang>())
                .AddIngredient(ItemID.Moonglow)
                .AddTile(TileID.Bottles)
                .Register();
        }
    }
}

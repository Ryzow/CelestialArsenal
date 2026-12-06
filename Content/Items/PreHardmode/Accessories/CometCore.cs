using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Accessories
{
    // Texture: CometCore.png
    public class CometCore : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Accessories/CometCore";
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 22;
            Item.accessory = true;
            Item.defense = 3;
            Item.value = Item.sellPrice(silver: 200);
            Item.rare = ItemRarityID.Orange;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<MeleeMagicDamageClass>() += 0.07f;
            player.GetCritChance<MeleeMagicDamageClass>() += 4;
            player.statManaMax2 += 40;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<StarfallCharm>())
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 6)
                .AddIngredient(ItemID.MeteoriteBar, 4)
                .AddTile(TileID.Anvils)
                .AddCondition(Condition.TimeNight)
                .Register();
        }
    }
}

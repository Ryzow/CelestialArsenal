using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Accessories
{
    
    public class FangCharm : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Accessories/FangCharm";

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 32;
            Item.accessory = true;
            Item.value = Item.sellPrice(silver: 90) * 4;
            Item.rare = ItemRarityID.LightRed;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed(DamageClass.Melee) += 0.14f;
            player.GetCritChance(DamageClass.Melee) += 6;
            player.GetModPlayer<CelestialArsenalPlayer>().FangCharm = true; // kritis melee menyembuhkan
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<HoundFang>(), 12)
                .AddIngredient(ItemID.Leather, 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Texture: ResonanceBand.png (26x26)
    public class ResonanceBand : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.accessory = true;
            Item.value = Item.sellPrice(silver: 80);
            Item.rare = ItemRarityID.Green;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<MeleeMagicDamageClass>() += 0.04f;
            HybridPlayer hp = player.GetModPlayer<HybridPlayer>();
            hp.EnergyGainBonus = System.Math.Max(hp.EnergyGainBonus, 0.25f);
        }

        // Astral Conduit adalah versi lanjutan; keduanya tidak boleh dipakai bersamaan
        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
        {
            return equippedItem.type != ModContent.ItemType<AstralConduit>()
                && incomingItem.type != ModContent.ItemType<AstralConduit>();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<DawnstoneBar>(), 6)
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 6)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

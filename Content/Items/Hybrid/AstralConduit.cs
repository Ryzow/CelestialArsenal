using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Texture: AstralConduit.png (30x30)
    public class AstralConduit : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.accessory = true;
            Item.defense = 2;
            Item.value = Item.sellPrice(gold: 3);
            Item.rare = ItemRarityID.LightRed;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<MeleeMagicDamageClass>() += 0.06f;
            HybridPlayer hp = player.GetModPlayer<HybridPlayer>();
            hp.EnergyGainBonus = System.Math.Max(hp.EnergyGainBonus, 0.4f);
            hp.Conduit = true;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
        {
            return equippedItem.type != ModContent.ItemType<ResonanceBand>()
                && incomingItem.type != ModContent.ItemType<ResonanceBand>();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<ResonanceBand>())
                .AddIngredient(ModContent.ItemType<AstraliteBar>(), 8)
                .AddIngredient(ModContent.ItemType<StellarCore>(), 3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

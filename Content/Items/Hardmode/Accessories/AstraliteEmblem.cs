using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.BossDrops;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Accessories
{
    // Texture: AstraliteEmblem.png (30x30)
    public class AstraliteEmblem : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/Accessories/AstraliteEmblem";
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.accessory = true;
            Item.defense = 3;
            Item.value = Item.sellPrice(gold: 2, silver: 48);
            Item.rare = ItemRarityID.LightRed;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<MeleeMagicDamageClass>() += 0.08f;
            player.GetCritChance<MeleeMagicDamageClass>() += 4;
            player.GetModPlayer<CelestialArsenalPlayer>().AstralEmblem = true; // bintang pengejar saat kritis
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AstraliteBar>(), 8)
                .AddIngredient(ModContent.ItemType<StellarCore>(), 4)
                .AddIngredient(ItemID.FallenStar, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

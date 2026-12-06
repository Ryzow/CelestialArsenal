using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Accessories
{
    // Texture: CometBoots.png (34x28), CometBoots_Shoes.png (sprite sepatu yang dipakai, 40x1120)
    [AutoloadEquip(EquipType.Shoes)]
    public class CometBoots : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Accessories/CometBoots";
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 28;
            Item.accessory = true;
            Item.defense = 2;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ItemRarityID.Orange;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.moveSpeed += 0.12f;
            player.accRunSpeed = Math.Max(player.accRunSpeed, 6.4f);
            player.GetModPlayer<CelestialArsenalPlayer>().CometBoots = true; // jejak api komet saat berlari
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 10)
                .AddIngredient(ModContent.ItemType<CrawlerShell>(), 6)
                .AddIngredient(ItemID.Leather, 4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

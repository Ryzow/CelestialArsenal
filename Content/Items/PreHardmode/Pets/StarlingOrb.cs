using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Buffs;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Pets
{
    // Item pemanggil pet. Texture: StarlingOrb.png (30x30)
    public class StarlingOrb : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Pets/StarlingOrb";
        public override void SetDefaults()
        {
            Item.DefaultToVanitypet(ModContent.ProjectileType<StarlingProjectile>(), ModContent.BuffType<StarlingBuff>());
            Item.width = 30;
            Item.height = 30;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 1);
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                player.AddBuff(Item.buffType, 3600);
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<WispEssence>(), 8)
                .AddIngredient(ItemID.FallenStar, 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

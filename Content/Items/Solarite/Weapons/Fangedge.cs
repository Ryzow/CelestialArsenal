using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    public class Fangedge : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Weapons/Fangedge";

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.damage = 34;
            Item.DamageType = DamageClass.Melee;
            Item.knockBack = 3f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 14;
            Item.useAnimation = 14;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.value = Item.sellPrice(silver: 50) * 4;
            Item.rare = ItemRarityID.LightRed;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Bleeding, 240);
            // Serangan kritis menyembuhkan sedikit
            if (hit.Crit && player.whoAmI == Main.myPlayer && player.statLife < player.statLifeMax2)
                player.Heal(3);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<HoundFang>(), 10)
                .AddIngredient(ModContent.ItemType<SolariteBar>(), 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

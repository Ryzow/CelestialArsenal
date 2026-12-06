using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Armor
{
    // Texture: DawnstoneBreastplate.png (ikon), DawnstoneBreastplate_Body.png (dipakai di karakter)
    [AutoloadEquip(EquipType.Body)]
    public class DawnstoneBreastplate : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/DawnstoneBreastplate";

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 29;
            Item.value = Item.sellPrice(silver: 30);
            Item.rare = ItemRarityID.White;
            Item.defense = 4;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Generic) += 3;
        }

        // Set lengkap: DawnstoneHelm + DawnstoneBreastplate + DawnstoneGreaves
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return ArmorSetHelper.IsSetHelm(head, "Dawnstone")
                && legs.type == ModContent.ItemType<DawnstoneGreaves>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CelestialArsenal.SetBonus.Dawnstone");
            player.statDefense += 2;
            // Daybreak: siang hari lebih kuat dan pulih lebih cepat (kebalikan set Moonsilver)
            if (Main.dayTime)
            {
                player.GetDamage(DamageClass.Generic) += 0.06f;
                player.lifeRegen += 2;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<DawnstoneBar>(), 14)
                .AddIngredient(ModContent.ItemType<DawnShard>(), 4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

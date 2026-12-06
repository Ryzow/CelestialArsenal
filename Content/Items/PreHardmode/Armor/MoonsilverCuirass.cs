using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Texture: MoonsilverCuirass.png (ikon), MoonsilverCuirass_Body.png (dipakai di badan)
    [AutoloadEquip(EquipType.Body)]
    public class MoonsilverCuirass : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/MoonsilverCuirass";
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 29;
            Item.value = Item.sellPrice(silver: 49, copper: 70);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 5;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Generic) += 4;
        }

        // Set lengkap: MoonsilverHood + MoonsilverCuirass + MoonsilverGreaves
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return ArmorSetHelper.IsSetHelm(head, "Moonsilver")
                && legs.type == ModContent.ItemType<MoonsilverGreaves>();
        }

        public override void UpdateArmorSet(Player player)
        {
            HelmRole role = ArmorSetHelper.BeginSet(player);
            player.setBonus = Language.GetTextValue("Mods.CelestialArsenal.SetBonus.Moonsilver", ArmorSetHelper.RoleName(role));
            player.statDefense += 3;
            // Moonlit: lebih kuat saat malam hari
            if (!Main.dayTime)
                ArmorSetHelper.AddDamage(player, role, 0.10f);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 14)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

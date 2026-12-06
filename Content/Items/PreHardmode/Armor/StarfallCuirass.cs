using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Armor
{
    // Texture: StarfallCuirass.png (ikon), _Body.png dan _Arms.png (dipakai di badan)
    [AutoloadEquip(EquipType.Body)]
    public class StarfallCuirass : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/StarfallCuirass";
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 29;
            Item.value = Item.sellPrice(silver: 120);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 5;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Generic) += 4;
        }

        // Set lengkap: Hood + Cuirass + Greaves
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return ArmorSetHelper.IsSetHelm(head, "Starfall")
                && legs.type == ModContent.ItemType<StarfallGreaves>();
        }

        public override void UpdateArmorSet(Player player)
        {
            HelmRole role = ArmorSetHelper.BeginSet(player);
            player.setBonus = Language.GetTextValue("Mods.CelestialArsenal.SetBonus.Starfall", ArmorSetHelper.RoleName(role));
            player.statDefense += 4;
            player.GetModPlayer<CelestialArsenalPlayer>().StarfallSet = true; // hit ke-5 memanggil bintang jatuh
        }

        public override void AddRecipes()
        {
            foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar })
            {
                CreateRecipe()
                    .AddIngredient(bar, 12)
                    .AddIngredient(ItemID.FallenStar, 10)
                    .AddTile(TileID.Anvils)
                    .Register();
            }
        }
    }
}

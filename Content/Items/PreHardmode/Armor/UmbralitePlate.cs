using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Texture: UmbralitePlate.png (ikon), UmbralitePlate_Body.png (dipakai di badan)
    [AutoloadEquip(EquipType.Body)]
    public class UmbralitePlate : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/UmbralitePlate";
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 31;
            Item.value = Item.sellPrice(gold: 2, silver: 23) * 4;
            Item.rare = ItemRarityID.LightPurple;
            Item.defense = 14;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Generic) += 9;
        }

        // Set lengkap: UmbraliteCowl + UmbralitePlate + UmbraliteGreaves
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return ArmorSetHelper.IsSetHelm(head, "Umbralite")
                && legs.type == ModContent.ItemType<UmbraliteGreaves>();
        }

        public override void UpdateArmorSet(Player player)
        {
            HelmRole role = ArmorSetHelper.BeginSet(player);
            player.setBonus = Language.GetTextValue("Mods.CelestialArsenal.SetBonus.Umbralite", ArmorSetHelper.RoleName(role));
            player.statDefense += 6;
            player.GetModPlayer<CelestialArsenalPlayer>().UmbraliteSet = true;   // Shadowflame saat menyerang
            // Desperate: lebih kuat saat nyawa di bawah 50%
            if (player.statLife < player.statLifeMax2 * 0.5f)
                ArmorSetHelper.AddDamage(player, role, 0.16f);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<UmbraliteBar>(), 16)
                .AddIngredient(ItemID.SoulofFright, 8)
                .AddIngredient(ItemID.SoulofNight, 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Body)]
    public class CometCuirass : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/CometCuirass";
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 31;
            Item.value = Item.sellPrice(silver: 220);
            Item.rare = ItemRarityID.Orange;
            Item.defense = 7;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Generic) += 5;
        }

        // Set lengkap: Comet Hood + Comet Cuirass + Comet Greaves
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return ArmorSetHelper.IsSetHelm(head, "Comet")
                && legs.type == ModContent.ItemType<CometGreaves>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CelestialArsenal.SetBonus.Comet");
            ArmorSetHelper.BeginSet(player);
            player.statDefense += 6;
            player.GetModPlayer<CelestialArsenalPlayer>().CometSet = true; // Meteor Burst saat terkena damage
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<StarfallCuirass>())
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 10)
                .AddIngredient(ItemID.MeteoriteBar, 6)
                .AddTile(TileID.Anvils)
                .AddCondition(Condition.TimeNight)
                .Register();
        }
    }
}

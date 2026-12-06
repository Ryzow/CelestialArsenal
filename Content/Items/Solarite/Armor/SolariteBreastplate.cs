using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Body)]
    public class SolariteBreastplate : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Armor/SolariteBreastplate";

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 31;
            Item.value = Item.sellPrice(silver: 70) * 4;
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 9;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.09f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return ArmorSetHelper.IsSetHelm(head, "Solarite")
                && legs.type == ModContent.ItemType<SolariteLeggings>();
        }

        public override void UpdateArmorSet(Player player)
        {
            HelmRole role = ArmorSetHelper.BeginSet(player);
            player.setBonus = Language.GetTextValue("Mods.CelestialArsenal.SetBonus.Solarite", ArmorSetHelper.RoleName(role));
            player.buffImmune[BuffID.OnFire] = true;
            player.GetModPlayer<CelestialArsenalPlayer>().SolariteSet = true; // Sunburst saat terkena damage
            player.GetAttackSpeed(ArmorSetHelper.SpeedClassOf(role)) += 0.18f;
            ArmorSetHelper.AddDamage(player, role, 0.09f);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<SolariteBar>(), 20)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Armor
{
    // Texture: AuroraciteMail.png (ikon), AuroraciteMail_Body.png (dipakai di karakter)
    [AutoloadEquip(EquipType.Body)]
    public class AuroraciteMail : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/AuroraciteMail";

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 31;
            Item.value = Item.sellPrice(silver: 90) * 4;
            Item.rare = ItemRarityID.Pink;
            Item.defense = 11;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.09f;
        }

        // Set lengkap: AuroraciteHood + AuroraciteMail + AuroraciteBoots
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return ArmorSetHelper.IsSetHelm(head, "Auroracite")
                && legs.type == ModContent.ItemType<AuroraciteBoots>();
        }

        public override void UpdateArmorSet(Player player)
        {
            HelmRole role = ArmorSetHelper.BeginSet(player);
            player.setBonus = Language.GetTextValue("Mods.CelestialArsenal.SetBonus.Auroracite", ArmorSetHelper.RoleName(role))
                + "\n" + Language.GetTextValue("Mods.CelestialArsenal.SetBonus.AuroraciteExtra." + role.ToString());
            player.statDefense += 5;
            ArmorSetHelper.AddDamage(player, role, 0.17f);
            switch (role)
            {
                case HelmRole.Ranger: player.ammoCost80 = true; break;                              // 20% peluang peluru tidak habis
                case HelmRole.Summoner: player.maxTurrets += 1; break;
                case HelmRole.Mage: player.manaCost -= 0.17f; break;
                case HelmRole.Melee: player.GetAttackSpeed(DamageClass.Melee) += 0.17f; break;
                default: player.GetCritChance(ArmorSetHelper.ClassOf(role)) += 8; break;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AuroraciteBar>(), 14)
                .AddIngredient(ModContent.ItemType<AuroraScale>(), 6)
                .AddTile(ModContent.TileType<StarforgeAnvilTile>())
                .Register();
        }
    }
}

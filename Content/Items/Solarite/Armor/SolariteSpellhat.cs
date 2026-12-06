using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Solarite Spellhat (Mage): ikon SolariteSpellhat.png, equip SolariteSpellhat_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class SolariteSpellhat : ModItem, ISetHelm
    {
        public string SetId => "Solarite";
        public HelmRole Role => HelmRole.Mage;

        public override string Texture => "CelestialArsenal/Content/Items/Solarite/Armor/SolariteSpellhat";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 70) * 4;
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 5;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.09f;
            player.GetCritChance(DamageClass.Magic) += 6;
            player.statManaMax2 += 30;
            player.manaCost -= 0.11f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<SolariteBar>(), 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

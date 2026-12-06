using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Armor
{
    // Auroracite Spellhat (Mage): ikon AuroraciteSpellhat.png, equip AuroraciteSpellhat_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class AuroraciteSpellhat : ModItem, ISetHelm
    {
        public string SetId => "Auroracite";
        public HelmRole Role => HelmRole.Mage;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/AuroraciteSpellhat";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 60) * 4;
            Item.rare = ItemRarityID.Pink;
            Item.defense = 6;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.12f;
            player.GetCritChance(DamageClass.Magic) += 8;
            player.statManaMax2 += 64;
            player.manaCost -= 0.14f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AuroraciteBar>(), 8)
                .AddIngredient(ModContent.ItemType<AuroraScale>(), 4)
                .AddTile(ModContent.TileType<StarforgeAnvilTile>())
                .Register();
        }
    }
}

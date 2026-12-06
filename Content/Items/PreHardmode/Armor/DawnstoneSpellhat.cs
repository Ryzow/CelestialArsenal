using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Armor
{
    // Dawnstone Spellhat (Mage): ikon DawnstoneSpellhat.png, equip DawnstoneSpellhat_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class DawnstoneSpellhat : ModItem, ISetHelm
    {
        public string SetId => "Dawnstone";
        public HelmRole Role => HelmRole.Mage;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/DawnstoneSpellhat";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 18);
            Item.rare = ItemRarityID.White;
            Item.defense = 2;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.04f;
            player.GetCritChance(DamageClass.Magic) += 3;
            player.statManaMax2 += 20;
            player.manaCost -= 0.05f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<DawnstoneBar>(), 8)
                .AddIngredient(ModContent.ItemType<DawnShard>(), 2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Umbralite Spellhat (Mage): ikon UmbraliteSpellhat.png, equip UmbraliteSpellhat_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class UmbraliteSpellhat : ModItem, ISetHelm
    {
        public string SetId => "Umbralite";
        public HelmRole Role => HelmRole.Mage;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/UmbraliteSpellhat";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(gold: 1, silver: 40) * 4;
            Item.rare = ItemRarityID.LightPurple;
            Item.defense = 10;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.16f;
            player.GetCritChance(DamageClass.Magic) += 9;
            player.statManaMax2 += 75;
            player.manaCost -= 0.16f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<UmbraliteBar>(), 10)
                .AddIngredient(ItemID.SoulofNight, 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

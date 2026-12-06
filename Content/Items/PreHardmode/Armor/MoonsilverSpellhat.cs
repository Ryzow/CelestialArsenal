using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Moonsilver Spellhat (Mage): ikon MoonsilverSpellhat.png, equip MoonsilverSpellhat_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class MoonsilverSpellhat : ModItem, ISetHelm
    {
        public string SetId => "Moonsilver";
        public HelmRole Role => HelmRole.Mage;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/MoonsilverSpellhat";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 29);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 3;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.06f;
            player.GetCritChance(DamageClass.Magic) += 4;
            player.statManaMax2 += 30;
            player.manaCost -= 0.07f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 8)
                .AddIngredient(ItemID.FallenStar, 2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

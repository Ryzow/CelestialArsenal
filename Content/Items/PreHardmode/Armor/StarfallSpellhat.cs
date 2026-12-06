using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Armor
{
    // Starfall Spellhat (Mage): ikon StarfallSpellhat.png, equip StarfallSpellhat_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class StarfallSpellhat : ModItem, ISetHelm
    {
        public string SetId => "Starfall";
        public HelmRole Role => HelmRole.Mage;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/StarfallSpellhat";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 90);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 3;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.05f;
            player.GetCritChance(DamageClass.Magic) += 4;
            player.statManaMax2 += 30;
            player.manaCost -= 0.07f;
        }

        public override void AddRecipes()
        {
            foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar })
            {
                CreateRecipe()
                    .AddIngredient(bar, 8)
                    .AddIngredient(ItemID.FallenStar, 6)
                    .AddTile(TileID.Anvils)
                    .Register();
            }
        }
    }
}

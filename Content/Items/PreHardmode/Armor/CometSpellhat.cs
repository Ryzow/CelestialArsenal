using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Comet Spellhat (Mage): ikon CometSpellhat.png, equip CometSpellhat_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class CometSpellhat : ModItem, ISetHelm
    {
        public string SetId => "Comet";
        public HelmRole Role => HelmRole.Mage;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/CometSpellhat";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 180);
            Item.rare = ItemRarityID.Orange;
            Item.defense = 4;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.08f;
            player.GetCritChance(DamageClass.Magic) += 5;
            player.statManaMax2 += 40;
            player.manaCost -= 0.09f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<StarfallSpellhat>())
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 6)
                .AddIngredient(ItemID.MeteoriteBar, 4)
                .AddTile(TileID.Anvils)
                .AddCondition(Condition.TimeNight)
                .Register();
        }
    }
}

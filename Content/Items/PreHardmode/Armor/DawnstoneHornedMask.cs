using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Armor
{
    // Dawnstone Horned Mask (Summoner): ikon DawnstoneHornedMask.png, equip DawnstoneHornedMask_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class DawnstoneHornedMask : ModItem, ISetHelm
    {
        public string SetId => "Dawnstone";
        public HelmRole Role => HelmRole.Summoner;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/DawnstoneHornedMask";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(silver: 18);
            Item.rare = ItemRarityID.White;
            Item.defense = 3;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Summon) += 0.04f;
            player.maxMinions += 1;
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

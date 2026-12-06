using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Umbralite Horned Mask (Summoner): ikon UmbraliteHornedMask.png, equip UmbraliteHornedMask_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class UmbraliteHornedMask : ModItem, ISetHelm
    {
        public string SetId => "Umbralite";
        public HelmRole Role => HelmRole.Summoner;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/UmbraliteHornedMask";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(gold: 1, silver: 40) * 4;
            Item.rare = ItemRarityID.LightPurple;
            Item.defense = 11;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Summon) += 0.16f;
            player.maxMinions += 1;
            player.maxTurrets += 1;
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

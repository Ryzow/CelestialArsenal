using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Umbralite Greathelm (Melee): ikon UmbraliteGreathelm.png, equip UmbraliteGreathelm_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class UmbraliteGreathelm : ModItem, ISetHelm
    {
        public string SetId => "Umbralite";
        public HelmRole Role => HelmRole.Melee;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/UmbraliteGreathelm";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(gold: 1, silver: 40) * 4;
            Item.rare = ItemRarityID.LightPurple;
            Item.defense = 13;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.16f;
            player.GetCritChance(DamageClass.Melee) += 9;
            player.GetAttackSpeed(DamageClass.Melee) += 0.11f;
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

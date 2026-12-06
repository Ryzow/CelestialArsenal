using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Armor
{
    // Texture: UmbraliteCowl.png (ikon), UmbraliteCowl_Head.png (dipakai di kepala)
    [AutoloadEquip(EquipType.Head)]
    public class UmbraliteCowl : ModItem, ISetHelm
    {
        public string SetId => "Umbralite";
        public HelmRole Role => HelmRole.Hybrid;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/UmbraliteCowl";
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 27;
            Item.value = Item.sellPrice(gold: 1, silver: 40) * 4;
            Item.rare = ItemRarityID.LightPurple;
            Item.defense = 11;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MeleeMagicDamageClass>() += 0.14f;
            player.statManaMax2 += 60;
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

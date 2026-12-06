using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Armor
{
    // Texture: DawnstoneHelm.png (ikon), DawnstoneHelm_Head.png (dipakai di karakter)
    [AutoloadEquip(EquipType.Head)]
    public class DawnstoneHelm : ModItem, ISetHelm
    {
        public string SetId => "Dawnstone";
        public HelmRole Role => HelmRole.Melee;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/DawnstoneHelm";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 26;
            Item.value = Item.sellPrice(silver: 18);
            Item.rare = ItemRarityID.White;
            Item.defense = 3;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.04f;
            player.GetCritChance(DamageClass.Melee) += 3;
            player.GetAttackSpeed(DamageClass.Melee) += 0.03f;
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

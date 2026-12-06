using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Tiles;

namespace CelestialArsenal.Content.Items.Armor
{
    // Dawnstone Visor (Ranger): ikon DawnstoneVisor.png, equip DawnstoneVisor_Head.png
    [AutoloadEquip(EquipType.Head)]
    public class DawnstoneVisor : ModItem, ISetHelm
    {
        public string SetId => "Dawnstone";
        public HelmRole Role => HelmRole.Ranger;

        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Armor/DawnstoneVisor";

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
            player.GetDamage(DamageClass.Ranged) += 0.04f;
            player.GetCritChance(DamageClass.Ranged) += 3;
            player.ammoCost80 = true;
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

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Aksesoris dari Stellar Golem. Texture: HeartOfTheGolem.png (24x24)
    public class HeartOfTheGolem : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/HeartOfTheGolem";
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.accessory = true;
            Item.defense = 5;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.LightRed;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<MeleeMagicDamageClass>() += 0.08f;
            player.GetCritChance<MeleeMagicDamageClass>() += 4;
            player.statManaMax2 += 40;
        }
    }
}

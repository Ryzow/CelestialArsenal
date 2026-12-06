using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Accessory: +5 defense, faster running and a crystalline particle trail. Texture: AscendantMantle.png (28x28)
    [AutoloadEquip(EquipType.Back)]
    public class AscendantMantle : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/AscendantMantle";
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.defense = 5;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.Pink;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.moveSpeed += 0.12f;
            player.maxRunSpeed += 1.2f;
            player.runAcceleration *= 1.15f;
            player.jumpSpeedBoost += 0.6f;
            player.GetModPlayer<CelestialArsenalPlayer>().AscendantMantle = true;
        }
    }
}

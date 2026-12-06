using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Items.Weapons;
using CelestialArsenal.Content.NPCs.Mobs;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Aksesori drop Duskblade Knight
    public class DuskbladeCrest : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/DuskbladeCrest";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.defense = 6;
            Item.value = Item.sellPrice(gold: 8);
            Item.rare = ItemRarityID.Lime;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 0.08f;
            player.GetCritChance(DamageClass.Generic) += 6;
            if (player.statLife < player.statLifeMax2 * 0.5f)
                player.endurance += 0.10f;
        }
    }
}

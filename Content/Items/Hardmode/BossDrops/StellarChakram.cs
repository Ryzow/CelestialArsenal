using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.BossDrops
{
    // Chakram hybrid. Texture: StellarChakram.png (32x32)
    public class StellarChakram : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/Hardmode/BossDrops/StellarChakram";
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;

            Item.damage = 40;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 5f;
            Item.crit = 6;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.LightRed;

            Item.shoot = ModContent.ProjectileType<StellarChakramProjectile>();
            Item.shootSpeed = 14f;
        }

        // Maksimal 2 chakram di udara
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 2;
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Tiles.Relics;

namespace CelestialArsenal.Content.Items.Relics
{
    // Relic boss: jatuh di Master Mode. Ikon item: <Nama>Relic.png (30x40) di folder yang sama.
    public abstract class BossRelicItem : ModItem
    {
        protected abstract int RelicTileType { get; }

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(RelicTileType, 0);
            Item.width = 30;
            Item.height = 40;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Master;
            Item.master = true;
            Item.value = Item.buyPrice(0, 5);
        }
    }

    public class StellarGolemRelic : BossRelicItem
    {
        protected override int RelicTileType => ModContent.TileType<StellarGolemRelicTile>();
    }

    public class AscendantRelic : BossRelicItem
    {
        protected override int RelicTileType => ModContent.TileType<AscendantRelicTile>();
    }

    public class DawnstoneGuardianRelic : BossRelicItem
    {
        protected override int RelicTileType => ModContent.TileType<DawnstoneGuardianRelicTile>();
    }
}

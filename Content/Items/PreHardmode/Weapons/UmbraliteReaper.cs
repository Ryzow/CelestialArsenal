using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    // Pedang berat dari Umbralite (setelah Skeletron). Texture: UmbraliteReaper.png (48x48)
    public class UmbraliteReaper : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/UmbraliteReaper";
        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 48;

            Item.damage = 96;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 6f;
            Item.crit = 6;

            Item.useTime = 27;
            Item.useAnimation = 27;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(gold: 1, silver: 71) * 4;
            Item.rare = ItemRarityID.LightPurple;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                    DustID.PurpleTorch, 0f, 0f, 100, default, 1.1f);
                d.noGravity = true;
            }
        }

        // Membakar musuh dengan Shadowflame; serangan kritis melepas dua bolt umbral pengejar
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 240);

            if (!hit.Crit || player.whoAmI != Main.myPlayer)
                return;

            int boltDamage = (int)player.GetTotalDamage(Item.DamageType).ApplyTo(Item.damage * 0.5f);
            for (int i = 0; i < 2; i++)
            {
                Vector2 vel = (target.Center - player.Center).SafeNormalize(Vector2.UnitX)
                    .RotatedBy((i == 0 ? -0.5f : 0.5f)) * 10f;
                OreBoltProjectile.Spawn(player.GetSource_OnHit(target), player.Center, vel, boltDamage, 2f,
                    player.whoAmI, 3, true, 1);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<UmbraliteBar>(), 12)
                .AddIngredient(ItemID.Bone, 8)
                .AddIngredient(ItemID.SoulofSight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

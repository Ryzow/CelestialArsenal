using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Common.Hybrid;
using CelestialArsenal.Content.Items.Materials;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.Items.Hybrid
{
    // Hit melepaskan "gema" bulan yang melompat ke musuh terdekat lainnya. Texture: MoonsilverArcSaber.png (42x42)
    public class MoonsilverArcSaber : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 42;

            Item.damage = 21;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 4.5f;
            Item.crit = 4;

            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(silver: 95);
            Item.rare = ItemRarityID.Blue;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            HybridPlayer hp = player.GetModPlayer<HybridPlayer>();
            if (hp.EchoCooldown > 0)
                return;

            NPC next = null;
            float best = 360f;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC n = Main.npc[i];
                if (n.whoAmI == target.whoAmI || !n.CanBeChasedBy())
                    continue;
                float dist = Vector2.Distance(target.Center, n.Center);
                if (dist < best)
                {
                    best = dist;
                    next = n;
                }
            }
            if (next == null)
                return;

            hp.EchoCooldown = 25;
            Vector2 vel = (next.Center - target.Center).SafeNormalize(Vector2.UnitX) * 9f;
            OreBoltProjectile.Spawn(player.GetSource_ItemUse(Item), target.Center, vel,
                System.Math.Max(5, (int)(hit.SourceDamage * 0.6f)), 1f, player.whoAmI, 1, true, 1);
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (!Main.rand.NextBool(4))
                return;
            Dust d = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                DustID.WhiteTorch, 0f, 0f, 100, default, 1f);
            d.noGravity = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<MoonsilverBar>(), 10)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

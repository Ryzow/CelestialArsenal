using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Materials;

namespace CelestialArsenal.Content.Items.Weapons
{
    // FASE 1 (sebelum Hardmode): ayunan pedang + komet kecil dari langit.
    // Upgrade ke fase 2 di Mythril/Orichalcum Anvil.
    public class CometSword : ModItem
    {
        public override string Texture => "CelestialArsenal/Content/Items/PreHardmode/Weapons/CometSword";
        // Texture: CometSword.png, glowmask: CometSword_Glow.png

        public override void SetDefaults()
        {
            Item.width = 64;
            Item.height = 64;

            Item.damage = 31;
            Item.DamageType = ModContent.GetInstance<MeleeMagicDamageClass>();
            Item.knockBack = 5f;
            Item.crit = 4;

            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(gold: 2);
            Item.rare = ItemRarityID.Orange;

            Item.shoot = ModContent.ProjectileType<CometProjectile>();
            Item.shootSpeed = 14f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Ayunan ke-3 = Comet Rain (3 komet), selain itu 1 komet. Tiap komet butuh mana
            int count = CometCalls.NextSwing(player, 1, 3);
            CometCalls.Rain(player, source, count, damage, knockback, Item.shootSpeed);
            return false;
        }

        // Critical hit saat ayunan mengenai musuh memanggil 1 komet tambahan ke musuh itu
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (hit.Crit)
                CometCalls.OnCrit(player, Item, target, 1);
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            CometMana.AddTooltips(Mod, tooltips, hasCharge: false);
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
            {
                int d = Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                    DustID.Torch, 0f, 0f, 100, default, 1.2f);
                Main.dust[d].noGravity = true;
            }
        }

        // ---------- Glowmask saat jatuh di tanah & di inventory ----------
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor,
            float rotation, float scale, int whoAmI)
        {
            CometGlow.DrawInWorld(this, spriteBatch, rotation, scale);
        }

        public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame,
            Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            CometGlow.DrawInInventory(this, spriteBatch, position, frame, origin, scale);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<CelestiteBar>(), 8)
                .AddIngredient(ItemID.MeteoriteBar, 8)
                .AddIngredient(ItemID.FallenStar, 8)
                .AddTile(TileID.Anvils)
                .AddCondition(Condition.TimeNight)
                .Register();
        }
    }
}

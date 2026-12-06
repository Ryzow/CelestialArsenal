using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.MiniBossDrops
{
    // =====================================================================================================
    // Drops of the five Hardmode mini-bosses: one material, one weapon and one accessory each.
    // Early Hardmode (Dawnstone) < Mid (Frostlight, Nova) < Mid-Late (Starfall) < Late (Umbral): stats and rarity follow that order.
    // Icons: Content/Items/MiniBossDrops/<Name>.png (generated from each boss' palette).
    // =====================================================================================================
    public abstract class MBMaterial : ModItem
    {
        protected abstract int Rare { get; }
        protected virtual int Worth => Item.sellPrice(silver: 40);
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Worth;
            Item.rare = Rare;
        }
    }

    public class GuardianSunstone : MBMaterial { protected override int Rare => ItemRarityID.Pink; }
    public class SentinelPrism : MBMaterial { protected override int Rare => ItemRarityID.LightPurple; }
    public class WraithStardust : MBMaterial { protected override int Rare => ItemRarityID.LightPurple; }
    public class MeteorSplinter : MBMaterial { protected override int Rare => ItemRarityID.Lime; }
    public class ShadeEssence : MBMaterial { protected override int Rare => ItemRarityID.Yellow; protected override int Worth => Item.sellPrice(silver: 80); }

    // ------------------------------------------------------------------------------------ weapons
    // Dawnforged Maul (Early Hardmode, melee): heavy hammer, rolls a burning shockwave, sets enemies on fire
    public class DawnforgedMaul : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 44;
            Item.damage = 58;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 38;
            Item.useAnimation = 38;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 8.5f;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<SolarMaulWaveProjectile>();
            Item.shootSpeed = 8f;
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire3, 240);
        public override void AddRecipes()
            => CreateRecipe().AddIngredient(ModContent.ItemType<GuardianSunstone>(), 12).AddIngredient(ItemID.HallowedBar, 10).AddTile(TileID.MythrilAnvil).Register();
    }

    // Frostlight Glaive (Mid Hardmode, melee): every swing throws three chilling shards
    public class FrostlightGlaive : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 48;
            Item.damage = 78;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5.5f;
            Item.value = Item.sellPrice(gold: 9);
            Item.rare = ItemRarityID.LightPurple;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<RimeShardProjectile>();
            Item.shootSpeed = 12f;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = -1; i <= 1; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.16f), type, (int)(damage * 0.7f), knockback, player.whoAmI);
            return false;
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn2, 240);
        public override void AddRecipes()
            => CreateRecipe().AddIngredient(ModContent.ItemType<SentinelPrism>(), 10).AddIngredient(ModContent.ItemType<Content.Items.Materials.AuroraciteBar>(), 12).AddTile(TileID.MythrilAnvil).Register();
    }

    // Nova Seeker Staff (Mid Hardmode, magic): fires homing stars
    public class NovaSeekerStaff : ModItem
    {
        public override void SetStaticDefaults() => Item.staff[Type] = true;
        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 44;
            Item.damage = 72;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 14;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 4f;
            Item.value = Item.sellPrice(gold: 9);
            Item.rare = ItemRarityID.LightPurple;
            Item.UseSound = SoundID.Item9;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<NovaSeekerProjectile>();
            Item.shootSpeed = 10f;
        }
        public override void AddRecipes()
            => CreateRecipe().AddIngredient(ModContent.ItemType<WraithStardust>(), 12).AddIngredient(ItemID.SoulofSight, 8).AddIngredient(ItemID.FallenStar, 10).AddTile(TileID.MythrilAnvil).Register();
    }

    // Starfall Longbow (Mid-Late Hardmode, ranged): arrows call a falling star down on the target
    public class StarfallLongbow : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 50;
            Item.damage = 70;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3.5f;
            Item.value = Item.sellPrice(gold: 12);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item5;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 16f;
            Item.useAmmo = AmmoID.Arrow;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity * 1.1f, ModContent.ProjectileType<StarfallArrowProjectile>(), damage, knockback, player.whoAmI);
            return false;
        }
        public override Vector2? HoldoutOffset() => new Vector2(-4f, 0f);
        public override void AddRecipes()
            => CreateRecipe().AddIngredient(ModContent.ItemType<MeteorSplinter>(), 12).AddIngredient(ItemID.SoulofSight, 10).AddIngredient(ItemID.FallenStar, 12).AddTile(TileID.MythrilAnvil).Register();
    }

    // Umbral Fang (Late Hardmode, melee): fast blade that throws crescents of shadowflame
    public class UmbralFang : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 44;
            Item.damage = 96;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 17;
            Item.useAnimation = 17;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4f;
            Item.value = Item.sellPrice(gold: 18);
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<UmbralSlashProjectile>();
            Item.shootSpeed = 14f;
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.ShadowFlame, 300);
        public override void AddRecipes()
            => CreateRecipe().AddIngredient(ModContent.ItemType<ShadeEssence>(), 12).AddIngredient(ModContent.ItemType<Content.Items.Materials.UmbraliteBar>(), 10).AddTile(TileID.MythrilAnvil).Register();
    }

    // ------------------------------------------------------------------------------------ accessories
    // Solar Aegis Ring: +6 defense, +8% melee damage, melee strikes burn
    public class SolarAegisRing : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.defense = 6;
            Item.value = Item.sellPrice(gold: 4);
            Item.rare = ItemRarityID.Pink;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Melee) += 0.08f;
            player.magmaStone = true;
        }
        public override void AddRecipes()
            => CreateRecipe().AddIngredient(ModContent.ItemType<GuardianSunstone>(), 8).AddIngredient(ItemID.HallowedBar, 6).AddTile(TileID.MythrilAnvil).Register();
    }

    // Rimeguard Charm: +6 defense, +12% movement, immune to Chilled / Frozen / Frostburn
    public class RimeguardCharm : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 30;
            Item.accessory = true;
            Item.defense = 6;
            Item.value = Item.sellPrice(gold: 7);
            Item.rare = ItemRarityID.LightPurple;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.moveSpeed += 0.12f;
            player.buffImmune[BuffID.Chilled] = true;
            player.buffImmune[BuffID.Frozen] = true;
            player.buffImmune[BuffID.Frostburn] = true;
        }
        public override void AddRecipes()
            => CreateRecipe().AddIngredient(ModContent.ItemType<SentinelPrism>(), 8).AddIngredient(ModContent.ItemType<Content.Items.Materials.AuroraciteBar>(), 8).AddTile(TileID.MythrilAnvil).Register();
    }

    // Nova Heart Core: +80 mana, +10% magic damage, +6% magic crit
    public class NovaHeartCore : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.value = Item.sellPrice(gold: 7);
            Item.rare = ItemRarityID.LightPurple;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statManaMax2 += 80;
            player.GetDamage(DamageClass.Magic) += 0.10f;
            player.GetCritChance(DamageClass.Magic) += 6;
        }
        public override void AddRecipes()
            => CreateRecipe().AddIngredient(ModContent.ItemType<WraithStardust>(), 10).AddIngredient(ItemID.SoulofSight, 5).AddTile(TileID.MythrilAnvil).Register();
    }

    // Celestial Quiver: +10% ranged damage, +8% ranged crit, arrows deal +10% extra
    public class CelestialQuiver : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 32;
            Item.accessory = true;
            Item.value = Item.sellPrice(gold: 10);
            Item.rare = ItemRarityID.Lime;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Ranged) += 0.10f;
            player.GetCritChance(DamageClass.Ranged) += 8;
            player.arrowDamage += 0.10f;
        }
        public override void AddRecipes()
            => CreateRecipe().AddIngredient(ModContent.ItemType<MeteorSplinter>(), 10).AddIngredient(ItemID.SoulofSight, 6).AddTile(TileID.MythrilAnvil).Register();
    }

    // Shade Cloak: chance to dodge, +12% movement, +8% critical chance
    public class ShadeCloak : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 32;
            Item.accessory = true;
            Item.value = Item.sellPrice(gold: 14);
            Item.rare = ItemRarityID.Yellow;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.blackBelt = true;
            player.moveSpeed += 0.12f;
            player.GetCritChance(DamageClass.Generic) += 8;
        }
        public override void AddRecipes()
            => CreateRecipe().AddIngredient(ModContent.ItemType<ShadeEssence>(), 10).AddIngredient(ModContent.ItemType<Content.Items.Materials.UmbraliteBar>(), 8).AddTile(TileID.MythrilAnvil).Register();
    }
}

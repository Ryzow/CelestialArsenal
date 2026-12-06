using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CelestialArsenal.Content.Items.Armor
{
    // Peran (class) sebuah helm dalam sistem variasi armor
    public enum HelmRole { Melee, Mage, Ranger, Summoner, Hybrid }

    // Dipasang pada semua helm Celestial Arsenal agar body armor bisa mengenali set + class-nya
    public interface ISetHelm
    {
        string SetId { get; }
        HelmRole Role { get; }
    }

    public static class ArmorSetHelper
    {
        public static bool IsSetHelm(Item head, string setId)
        {
            return head != null && head.ModItem is ISetHelm h && h.SetId == setId;
        }

        public static HelmRole GetRole(Player player)
        {
            Item head = player.armor[0];
            if (head != null && head.ModItem is ISetHelm h)
                return h.Role;
            return HelmRole.Hybrid;
        }

        public static DamageClass ClassOf(HelmRole role)
        {
            switch (role)
            {
                case HelmRole.Melee: return DamageClass.Melee;
                case HelmRole.Mage: return DamageClass.Magic;
                case HelmRole.Ranger: return DamageClass.Ranged;
                case HelmRole.Summoner: return DamageClass.Summon;
                default: return ModContent.GetInstance<MeleeMagicDamageClass>();
            }
        }

        public static DamageClass SpeedClassOf(HelmRole role)
        {
            return role == HelmRole.Summoner ? DamageClass.SummonMeleeSpeed : ClassOf(role);
        }

        public static string RoleName(HelmRole role)
        {
            return Language.GetTextValue("Mods.CelestialArsenal.SetBonus.Role." + role.ToString());
        }

        // Dipanggil oleh body armor: menandai class set agar efek proc ikut berlaku untuk class helm ini
        public static HelmRole BeginSet(Player player)
        {
            HelmRole role = GetRole(player);
            player.GetModPlayer<CelestialArsenalPlayer>().SetBonusClass = ClassOf(role);
            return role;
        }

        public static void AddDamage(Player player, HelmRole role, float amount)
        {
            player.GetDamage(ClassOf(role)) += amount;
        }
    }
}

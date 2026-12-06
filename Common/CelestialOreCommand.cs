using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CelestialArsenal.Common
{
    // Perintah uji: /celestialores [dawnstone|moonsilver|auroracite|umbralite|astralite|all]
    // Membuat ore kapan saja tanpa menunggu boss. Hapus file ini sebelum rilis jika tidak diperlukan.
    public class CelestialOreCommand : ModCommand
    {
        public override string Command => "celestialores";
        public override CommandType Type => CommandType.World;
        public override string Usage => "/celestialores [dawnstone|moonsilver|auroracite|umbralite|astralite|all]";
        public override string Description => "Generate the new Celestial Arsenal ores (for testing)";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            string which = args.Length > 0 ? args[0].ToLowerInvariant() : "all";
            bool all = which == "all";
            bool any = false;

            if (all || which == "dawnstone") { CelestialOreWorldSystem.GenerateDawnstone(); any = true; }
            if (all || which == "moonsilver") { CelestialOreWorldSystem.GenerateMoonsilver(); any = true; }
            if (all || which == "auroracite") { CelestialOreWorldSystem.GenerateAuroracite(); any = true; }
            if (all || which == "umbralite") { CelestialOreWorldSystem.GenerateUmbralite(); any = true; }
            if (all || which == "astralite") { CelestialOreWorldSystem.GenerateAstralite(); any = true; }

            if (!any)
            {
                caller.Reply("Unknown ore. Usage: " + Usage);
                return;
            }

            if (all)
            {
                CelestialOreWorldSystem.EarlyOresGenerated = true;
                CelestialOreWorldSystem.AuroraciteGenerated = true;
                CelestialOreWorldSystem.UmbraliteGenerated = true;
                CelestialOreWorldSystem.AstraliteGenerated = true;
            }

            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);

            caller.Reply("Generated: " + which);
        }
    }
}

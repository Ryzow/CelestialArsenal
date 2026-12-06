using Terraria.ModLoader;

namespace CelestialArsenal.Common
{
    // Perintah chat untuk menguji: /celestite membuat kawah, vena dan lingkaran ore kapan saja,
    // tanpa menunggu boss dan tanpa memedulikan tanda "sudah dibuat". Hapus file ini sebelum rilis jika tidak diperlukan.
    public class CelestiteCommand : ModCommand
    {
        public override string Command => "celestite";
        public override CommandType Type => CommandType.World;
        public override string Description => "Generate Celestite craters, veins and sky rings (for testing)";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            CelestiteWorldSystem.Generate();
            CelestiteWorldSystem.OreGenerated = true;
            caller.Reply("Celestite has been generated in this world.");
        }
    }
}

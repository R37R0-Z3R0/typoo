using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Pelolelo.Gores
{
    public class VoidWatcherMandibleGore : ModGore
    {
        public override string Texture =>
            "Pelolelo/Assets/Gores/VoidWatcherMandibleGore";

        public override void OnSpawn(Gore gore, IEntitySource source)
        {
            // Este gore representa a mandibula separada do VoidWatcher.
            gore.numFrames = 1;
            gore.behindTiles = false;
            gore.timeLeft = 420;
        }
    }
}

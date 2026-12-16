using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Pelolelo.Gores
{
    public class FleshWatcherUpperGore : ModGore
    {
        public override string Texture =>
            "Pelolelo/Assets/Gores/FleshWatcherUpperGore";

        public override void OnSpawn(Gore gore, IEntitySource source)
        {
            // numFrames = 1 significa que este gore usa uma imagem parada, sem animacao.
            gore.numFrames = 1;

            // behindTiles deixa o pedaco cair visualmente atras de blocos quando fizer sentido.
            gore.behindTiles = false;

            // timeLeft controla por quanto tempo o pedaco fica no mundo antes de sumir.
            gore.timeLeft = 420;
        }
    }
}

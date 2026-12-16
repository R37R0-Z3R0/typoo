using Pelolelo.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Common.GlobalTiles
{
    // Avisa o sistema quando uma arvore de verdade cai.
    public class GrovewardenTreeGlobalTile : GlobalTile
    {
        public override void KillTile(
            int i,
            int j,
            int type,
            ref bool fail,
            ref bool effectOnly,
            ref bool noItem)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            if (!TileID.Sets.IsATreeTrunk[type] || fail || effectOnly || noItem)
            {
                return;
            }

            if (!WorldGen.InWorld(i, j + 1))
            {
                return;
            }

            // Galhos e copa ficam nos quadros da direita (frameX 22, 44 ou 66).
            // So o tronco conta.
            Tile tile = Main.tile[i, j];
            bool isTrunk = tile.TileFrameX < 22 || tile.TileFrameY < 198;

            if (!isTrunk)
            {
                return;
            }

            // Conta so a base da arvore (o bloco que fica em cima da terra).
            // Pedacos do tronco no ar nao contam.
            if (!WorldGen.SolidTile(i, j + 1))
            {
                return;
            }

            ModContent.GetInstance<GrovewardenTreeSummonSystem>()
                .OnTreeFelled(i, j);
        }
    }
}

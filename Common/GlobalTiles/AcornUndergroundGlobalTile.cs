using Pelolelo.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Common.GlobalTiles
{
    // Quando o jogador planta uma bolota abaixo da superficie, a muda entra na lista
    // do UndergroundAcornGrowthSystem e cresce mesmo debaixo da terra.
    public class AcornUndergroundGlobalTile : GlobalTile
    {
        public override void PlaceInWorld(int i, int j, int type, Item item)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || item == null || item.type != ItemID.Acorn)
            {
                return;
            }

            if (j <= Main.worldSurface)
            {
                return;
            }

            Tile tile = Framing.GetTileSafely(i, j);

            if (tile.HasTile && tile.TileType == TileID.Saplings)
            {
                UndergroundAcornGrowthSystem.TrackSapling(i, j);
            }
        }
    }
}

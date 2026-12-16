using Pelolelo.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Common.GlobalTiles
{
    // Quando o jogador planta uma bolota abaixo da superficie, ou dentro do domo
    // (parede atras da muda impede a arvore normal), a muda entra na lista
    // do UndergroundAcornGrowthSystem e cresce mesmo assim.
    public class AcornUndergroundGlobalTile : GlobalTile
    {
        public override void PlaceInWorld(int i, int j, int type, Item item)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || item == null || item.type != ItemID.Acorn)
            {
                return;
            }

            bool underground = j > Main.worldSurface;
            bool wallBlocksGrowth = UndergroundAcornGrowthSystem.IsGrowthBlockingWall(Framing.GetTileSafely(i, j).WallType)
                || UndergroundAcornGrowthSystem.IsGrowthBlockingWall(Framing.GetTileSafely(i, j - 1).WallType);

            if (!underground && !wallBlocksGrowth)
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

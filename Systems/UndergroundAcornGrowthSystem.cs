using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Systems
{
    // Faz mudas plantadas por bolota crescerem mesmo abaixo da superficie
    // ou dentro do domo (onde tem parede atras da muda).
    // So usa a arvore normal do Terraria (WorldGen.GrowTree); nao cria arvore de blocos.
    public class UndergroundAcornGrowthSystem : ModSystem
    {
        // Tempo (em ticks) ate a muda crescer. 60 ticks = 1 segundo.
        private const int MinGrowTicks = 1200; // 20 segundos
        private const int MaxGrowTicks = 2700; // 45 segundos

        private static readonly Dictionary<Point, int> TrackedSaplings = new Dictionary<Point, int>();
        private static readonly Dictionary<Point, int> RetryCounts = new Dictionary<Point, int>();

        public static void TrackSapling(int x, int y)
        {
            Point point = new Point(x, y);
            TrackedSaplings[point] = WorldGen.genRand.Next(MinGrowTicks, MaxGrowTicks + 1);
        }

        // Mesmas paredes que o WorldGen.GrowTree do Terraria aceita atras da muda.
        public static bool IsGrowthBlockingWall(int wallType)
        {
            if (wallType == 0)
            {
                return false;
            }

            if (wallType == 106 || wallType == 107 || wallType == 145 || wallType == 150 || wallType == 152)
            {
                return false;
            }

            return wallType < 138 || wallType > 141;
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || TrackedSaplings.Count == 0)
            {
                return;
            }

            List<Point> finished = null;

            foreach (KeyValuePair<Point, int> entry in TrackedSaplings)
            {
                Point point = entry.Key;
                int remaining = entry.Value - 1;

                if (!WorldGen.InWorld(point.X, point.Y, 5))
                {
                    (finished ??= new List<Point>()).Add(point);
                    continue;
                }

                Tile tile = Framing.GetTileSafely(point.X, point.Y);

                if (!tile.HasTile || tile.TileType != TileID.Saplings)
                {
                    // A muda ja cresceu sozinha ou foi removida.
                    (finished ??= new List<Point>()).Add(point);
                    continue;
                }

                if (remaining > 0)
                {
                    TrackedSaplings[point] = remaining;
                    continue;
                }

                if (TryGrowSapling(point.X, point.Y))
                {
                    (finished ??= new List<Point>()).Add(point);
                }
                else
                {
                    int retries = RetryCounts.TryGetValue(point, out int value) ? value : 0;

                    if (retries >= 4)
                    {
                        (finished ??= new List<Point>()).Add(point);
                    }
                    else
                    {
                        RetryCounts[point] = retries + 1;
                        TrackedSaplings[point] = 300; // tenta de novo em 5 segundos
                    }
                }
            }

            if (finished == null)
            {
                return;
            }

            foreach (Point point in finished)
            {
                TrackedSaplings.Remove(point);
                RetryCounts.Remove(point);
            }
        }

        private static bool TryGrowSapling(int x, int y)
        {
            Tile sapling = Framing.GetTileSafely(x, y);

            if (!sapling.HasTile || sapling.TileType != TileID.Saplings)
            {
                return true;
            }

            // Sem espaco livre (5 de largura por 17 de altura) a arvore normal nao cabe.
            if (!HasRoomForTree(x, y))
            {
                return false;
            }

            // Tira a parede que impede o crescimento (ex.: parede de folha do domo).
            ClearTreeBlockingWalls(x, y);

            WorldGen.GrowTree(x, y);
            SyncTreeArea(x, y);

            sapling = Framing.GetTileSafely(x, y);
            return !sapling.HasTile || sapling.TileType != TileID.Saplings;
        }

        private static bool HasRoomForTree(int x, int y)
        {
            if (!WorldGen.InWorld(x - 2, y - 16, 5) || !WorldGen.InWorld(x + 2, y, 5))
            {
                return false;
            }

            // Ignora a propria muda e plantinhas (tipo 20 = Saplings e afins).
            return WorldGen.EmptyTileCheck(x - 2, x + 2, y - 16, y, 20);
        }

        private static void ClearTreeBlockingWalls(int x, int y)
        {
            for (int wallY = y - 3; wallY <= y + 2; wallY++)
            {
                if (!WorldGen.InWorld(x, wallY, 5))
                {
                    continue;
                }

                Tile tile = Framing.GetTileSafely(x, wallY);

                if (IsGrowthBlockingWall(tile.WallType))
                {
                    WorldGen.KillWall(x, wallY);
                }
            }
        }

        private static void SyncTreeArea(int x, int y)
        {
            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendTileSquare(-1, x - 3, y - 12, 7, 16);
            }
        }
    }
}

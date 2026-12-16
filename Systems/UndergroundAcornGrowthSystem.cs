using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Systems
{
    // Faz mudas plantadas por bolota crescerem mesmo abaixo da superficie.
    // O jogo normal cuida das mudas na superficie; aqui cuidamos das subterraneas.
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

            // Primeiro tenta a arvore normal do jogo.
            WorldGen.GrowTree(x, y);
            SyncTreeArea(x, y);

            sapling = Framing.GetTileSafely(x, y);

            if (!sapling.HasTile || sapling.TileType != TileID.Saplings)
            {
                return true;
            }

            // Debaixo da terra a arvore normal pode falhar. Nesse caso, nasce uma arvore pequena propria.
            if (!HasRoomForSmallTree(x, y))
            {
                return false;
            }

            WorldGen.KillTile(x, y, noItem: true);
            WorldGen.KillTile(x, y - 1, noItem: true);
            BuildSmallTree(x, y);
            SyncTreeArea(x, y);
            return true;
        }

        private static bool HasRoomForSmallTree(int x, int y)
        {
            int trunkHeight = 6 + WorldGen.genRand.Next(0, 3);

            for (int offsetY = 1; offsetY <= trunkHeight + 3; offsetY++)
            {
                int checkY = y - offsetY;

                if (!WorldGen.InWorld(x, checkY, 5))
                {
                    return false;
                }

                Tile tile = Framing.GetTileSafely(x, checkY);

                if (tile.HasTile && Main.tileSolid[tile.TileType])
                {
                    return false;
                }
            }

            return true;
        }

        private static void BuildSmallTree(int x, int baseY)
        {
            // baseY e o tile da muda (logo acima da grama).
            int trunkHeight = 6 + WorldGen.genRand.Next(0, 3);
            int lean = WorldGen.genRand.Next(-1, 2);
            int topX = x;
            int topY = baseY;

            for (int i = 0; i < trunkHeight; i++)
            {
                int tx = x + (lean * i) / 5;
                int ty = baseY - i;
                topX = tx;
                topY = ty;

                WorldGen.PlaceTile(tx, ty, TileID.LivingWood, mute: true, forced: true);
                WorldGen.SquareTileFrame(tx, ty);
            }

            int canopyRadiusX = 5 + WorldGen.genRand.Next(0, 3);
            int canopyCenterY = topY - 2;

            for (int offsetX = -canopyRadiusX; offsetX <= canopyRadiusX; offsetX++)
            {
                for (int offsetY = -3; offsetY <= 3; offsetY++)
                {
                    float normalized =
                        (offsetX * offsetX) / (float)(canopyRadiusX * canopyRadiusX)
                        + (offsetY * offsetY) / 9f;

                    if (normalized > 1f || WorldGen.genRand.Next(100) >= 78)
                    {
                        continue;
                    }

                    int tx = topX + offsetX;
                    int ty = canopyCenterY + offsetY;

                    if (!WorldGen.InWorld(tx, ty, 5) || Framing.GetTileSafely(tx, ty).HasTile)
                    {
                        continue;
                    }

                    WorldGen.PlaceTile(tx, ty, TileID.LeafBlock, mute: true, forced: true);
                    WorldGen.SquareTileFrame(tx, ty);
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

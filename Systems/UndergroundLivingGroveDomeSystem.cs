using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Items.Materials;
using Pelolelo.Tiles.Furniture;

namespace Pelolelo.Systems
{
    public class UndergroundLivingGroveDomeSystem : ModSystem
    {
        private const int DomeHalfWidth = 74;
        private const int DomeHeight = 74;
        private const int DungeonAvoidanceTiles = 320;
        private const int NormalChestStyle = 0;

        // Arvore oca central (um pouco maior que a arvore oca vanilla).
        private const int TreeHeight = 40;
        private const int TreeRoomHeight = 10;
        private const int TreeRoomHalfWidth = 10;
        private const int TreeHollowHalfWidth = 4;

        // Mudas plantadas por bolota: no minimo 2.
        private const int MinSaplings = 2;
        private const int MaxSaplings = 4;

        public override void PostWorldGen()
        {
            if (TryPlaceDomeInNewWorld(out Point placedAt))
            {
                Mod.Logger.Info($"Underground Living Grove Dome placed at tile X:{placedAt.X} Y:{placedAt.Y}.");
            }
            else
            {
                Mod.Logger.Warn("Underground Living Grove Dome could not find a normal cave location.");
            }
        }

        public static bool TryPlaceDomeNear(int centerX, int preferredY, int searchRadiusTiles, out Point placedAt)
        {
            placedAt = Point.Zero;

            for (int radius = 0; radius <= searchRadiusTiles; radius += 12)
            {
                if (TryPlaceDomeAtWorldgen(centerX - radius, preferredY, out placedAt))
                {
                    return true;
                }

                if (radius > 0 && TryPlaceDomeAtWorldgen(centerX + radius, preferredY, out placedAt))
                {
                    return true;
                }
            }

            return false;
        }

        // Forca a cupula em qualquer lugar (inclusive na superficie).
        // Usado pelo item de teste: nao exige caverna nem profundidade.
        public static bool TrySummonDomeAt(int centerX, int floorY, out Point placedAt)
        {
            placedAt = Point.Zero;

            centerX = Clamp(centerX, DomeHalfWidth + 24, Main.maxTilesX - DomeHalfWidth - 24);
            floorY = Clamp(floorY, DomeHeight + 48, Main.maxTilesY - 60);

            if (!WorldGen.InWorld(centerX - DomeHalfWidth, floorY - DomeHeight - 8, 30)
                || !WorldGen.InWorld(centerX + DomeHalfWidth, floorY + 2, 30))
            {
                return false;
            }

            PlaceDome(centerX, floorY);
            placedAt = new Point(centerX, floorY);
            return true;
        }

        private static bool TryPlaceDomeInNewWorld(out Point placedAt)
        {
            placedAt = Point.Zero;

            int minY = GetPreferredDomeMinY();
            int maxY = GetPreferredDomeMaxY();

            if (maxY <= minY)
            {
                maxY = minY + 120;
            }

            for (int attempts = 0; attempts < 7000; attempts++)
            {
                int centerX = WorldGen.genRand.Next(300, Main.maxTilesX - 300);
                int floorY = WorldGen.genRand.Next(minY, maxY);

                if (TryPlaceDomeAtWorldgen(centerX, floorY, out placedAt))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool TryPlaceDomeAtWorldgen(int centerX, int floorY, out Point placedAt)
        {
            placedAt = Point.Zero;

            if (!CanPlaceDomeAt(centerX, floorY))
            {
                return false;
            }

            PlaceDome(centerX, floorY);
            placedAt = new Point(centerX, floorY);
            return true;
        }

        private static bool CanPlaceDomeAt(int centerX, int floorY)
        {
            int left = centerX - DomeHalfWidth - 8;
            int right = centerX + DomeHalfWidth + 8;
            int top = floorY - DomeHeight - 8;
            int bottom = floorY + 12;

            if (!WorldGen.InWorld(left, top, 30) || !WorldGen.InWorld(right, bottom, 30))
            {
                return false;
            }

            if (floorY < GetPreferredDomeMinY() || floorY > GetPreferredDomeMaxY())
            {
                return false;
            }

            if (IsTooCloseToDungeon(centerX))
            {
                return false;
            }

            int solidSamples = 0;
            int normalCaveSamples = 0;
            int blockedSamples = 0;
            int liquidSamples = 0;
            int forbiddenWallSamples = 0;

            for (int x = left; x <= right; x += 8)
            {
                for (int y = top; y <= bottom; y += 8)
                {
                    Tile tile = Framing.GetTileSafely(x, y);

                    if (tile.LiquidAmount > 0)
                    {
                        liquidSamples++;

                        if (tile.LiquidType == LiquidID.Shimmer)
                        {
                            blockedSamples++;
                        }
                    }

                    if (tile.WallType > 0 && IsBadPlacementWall(tile.WallType))
                    {
                        forbiddenWallSamples++;
                    }

                    if (!tile.HasTile)
                    {
                        continue;
                    }

                    if (Main.tileSolid[tile.TileType])
                    {
                        solidSamples++;
                    }

                    if (IsNormalCaveTile(tile.TileType))
                    {
                        normalCaveSamples++;
                    }

                    if (IsBadPlacementTile(tile.TileType))
                    {
                        blockedSamples++;
                    }
                }
            }

            // A estrutura deve nascer em caverna comum: bastante pedra/terra, sem jungle, evil, snow, desert ou agua.
            return solidSamples >= 30
                && normalCaveSamples >= 24
                && blockedSamples == 0
                && forbiddenWallSamples == 0
                && liquidSamples <= 2;
        }

        private static bool IsTooCloseToDungeon(int centerX)
        {
            return Main.dungeonX > 0 && System.Math.Abs(centerX - Main.dungeonX) < DungeonAvoidanceTiles;
        }

        private static bool IsNormalCaveTile(ushort tileType)
        {
            return tileType == TileID.Stone
                || tileType == TileID.Dirt
                || tileType == TileID.Grass
                || tileType == TileID.ClayBlock;
        }

        private static bool IsBadPlacementTile(ushort tileType)
        {
            return Main.tileDungeon[tileType]
                || !TileID.Sets.CanBeClearedDuringGeneration[tileType]
                || tileType == TileID.Containers
                || tileType == TileID.Containers2
                || tileType == TileID.Mud
                || tileType == TileID.Ebonstone
                || tileType == TileID.Crimstone
                || tileType == TileID.Pearlstone
                || tileType == TileID.CorruptGrass
                || tileType == TileID.CrimsonGrass
                || tileType == TileID.HallowedGrass
                || tileType == TileID.Sand
                || tileType == TileID.Ebonsand
                || tileType == TileID.Crimsand
                || tileType == TileID.Pearlsand
                || tileType == TileID.ShimmerBlock
                || tileType == TileID.SnowBlock
                || tileType == TileID.IceBlock
                || tileType == TileID.Ash
                || tileType == TileID.Hellstone;
        }

        private static bool IsBadPlacementWall(ushort wallType)
        {
            return wallType == WallID.BlueDungeonUnsafe
                || wallType == WallID.BlueDungeonTileUnsafe
                || wallType == WallID.BlueDungeonSlabUnsafe
                || wallType == WallID.GreenDungeonUnsafe
                || wallType == WallID.GreenDungeonTileUnsafe
                || wallType == WallID.GreenDungeonSlabUnsafe
                || wallType == WallID.PinkDungeonUnsafe
                || wallType == WallID.PinkDungeonTileUnsafe
                || wallType == WallID.PinkDungeonSlabUnsafe
                || wallType == WallID.EbonstoneUnsafe
                || wallType == WallID.CrimstoneUnsafe
                || wallType == WallID.CorruptGrassUnsafe
                || wallType == WallID.CrimsonGrassUnsafe
                || wallType == WallID.HallowedGrassUnsafe
                || wallType == WallID.PearlstoneBrickUnsafe;
        }

        private static int GetPreferredDomeMinY()
        {
            // Fica mais para o "miolo" das cavernas comuns, como a camada marcada no mapa.
            return (int)((Main.worldSurface + Main.rockLayer) * 0.5f);
        }

        private static int GetPreferredDomeMaxY()
        {
            return (int)Main.rockLayer + 140;
        }

        private static void PlaceDome(int centerX, int floorY)
        {
            ClearDomeInterior(centerX, floorY);
            PlaceDomeShell(centerX, floorY);
            PlaceStableForestFloor(centerX, floorY);
            PlaceCentralHollowTree(centerX, floorY);
            PlaceRoots(centerX, floorY);
            PlaceCanopy(centerX, floorY);

            List<int> pondCenters = PlacePonds(centerX, floorY);

            // O banco e o unico elemento fixo: fica sempre ao lado do primeiro lago.
            PlaceBenchBesidePond(centerX, floorY, pondCenters[0]);

            PlaceSunflowers(centerX, floorY, pondCenters);
            PlaceAcornSaplings(centerX, floorY, pondCenters);
            PlaceCobwebsAndVines(centerX, floorY);
            PlaceSmallDecorations(centerX, floorY, pondCenters);
            ClearDomeWires(centerX, floorY);
        }

        private static void ClearDomeInterior(int centerX, int floorY)
        {
            for (int offsetX = -DomeHalfWidth; offsetX <= DomeHalfWidth; offsetX++)
            {
                for (int offsetY = -DomeHeight; offsetY <= 3; offsetY++)
                {
                    if (!IsInsideDome(offsetX, offsetY, 0.04f))
                    {
                        continue;
                    }

                    int worldX = centerX + offsetX;
                    int worldY = floorY + offsetY;

                    WorldGen.KillTile(worldX, worldY, noItem: true);
                    WorldGen.KillWall(worldX, worldY);
                    WorldGen.PlaceWall(worldX, worldY, WallID.LivingLeaf);

                    Tile tile = Framing.GetTileSafely(worldX, worldY);
                    ClearTileMechanics(tile);
                    tile.LiquidAmount = 0;
                    tile.LiquidType = LiquidID.Water;
                }
            }
        }

        private static void PlaceDomeShell(int centerX, int floorY)
        {
            for (int offsetX = -DomeHalfWidth - 3; offsetX <= DomeHalfWidth + 3; offsetX++)
            {
                for (int offsetY = -DomeHeight - 3; offsetY <= 2; offsetY++)
                {
                    float normalized = GetDomeNormalizedValue(offsetX, offsetY);
                    float noise = GetDomeEdgeNoise(offsetX, offsetY);

                    if (normalized < 0.96f + noise || normalized > 1.12f + noise)
                    {
                        continue;
                    }

                    int tileType = offsetY > -8 ? TileID.Grass : TileID.Dirt;
                    PlaceBlock(centerX + offsetX, floorY + offsetY, tileType);
                }
            }
        }

        private static void PlaceStableForestFloor(int centerX, int floorY)
        {
            int previousTopY = floorY;

            for (int offsetX = -DomeHalfWidth + 4; offsetX <= DomeHalfWidth - 4; offsetX++)
            {
                int targetTopY = floorY + GetFloorNoise(offsetX);
                int topY = Clamp(targetTopY, previousTopY - 1, previousTopY + 1);
                int worldX = centerX + offsetX;

                PlaceBlock(worldX, topY, TileID.Grass);

                for (int y = topY + 1; y <= floorY + 10; y++)
                {
                    PlaceBlock(worldX, y, y <= topY + 4 ? TileID.Dirt : TileID.Stone);
                }

                previousTopY = topY;
            }
        }

        // ---------------------------------------------------------------
        // Arvore oca central (templo)
        // ---------------------------------------------------------------

        private static void PlaceCentralHollowTree(int centerX, int floorY)
        {
            int roomFloorY = floorY - TreeHeight;
            int roomTopY = roomFloorY - TreeRoomHeight;
            int ceilingY = roomTopY - 4;

            // 1. Tronco oco: do chao ate a sala.
            for (int y = roomFloorY; y <= floorY; y++)
            {
                float progress = (y - roomFloorY) / (float)System.Math.Max(1, floorY - roomFloorY);
                int rowCenterX = centerX + (int)(System.Math.Sin(progress * 3.2f) * 1.2f);
                int outerHalfWidth = GetTrunkOuterHalfWidth(progress);
                int hollowHalfWidth = GetTrunkHollowHalfWidth(progress);

                for (int offsetX = -outerHalfWidth; offsetX <= outerHalfWidth; offsetX++)
                {
                    int worldX = rowCenterX + offsetX;
                    bool hollow = y <= floorY - 1 && y > roomFloorY && System.Math.Abs(offsetX) <= hollowHalfWidth;

                    if (hollow)
                    {
                        WorldGen.KillTile(worldX, y, noItem: true);
                        WorldGen.KillWall(worldX, y);
                        WorldGen.PlaceWall(worldX, y, WallID.LivingWood);
                        continue;
                    }

                    PlaceBlock(worldX, y, TileID.LivingWood);
                }
            }

            // 2. Entrada na base do tronco.
            CarveTreeEntrance(centerX, floorY);

            // 3. Sala no alto (escritorio): paredes, chao e teto de madeira viva.
            for (int y = roomTopY; y <= roomFloorY; y++)
            {
                for (int offsetX = -TreeRoomHalfWidth; offsetX <= TreeRoomHalfWidth; offsetX++)
                {
                    int worldX = centerX + offsetX;
                    bool isFloor = y == roomFloorY;
                    bool isNearEdge = System.Math.Abs(offsetX) >= TreeRoomHalfWidth - 1;
                    bool isAboveTop = y == roomTopY;

                    if (isFloor || isNearEdge || isAboveTop)
                    {
                        PlaceBlock(worldX, y, TileID.LivingWood);
                        continue;
                    }

                    WorldGen.KillTile(worldX, y, noItem: true);
                    WorldGen.KillWall(worldX, y);
                    WorldGen.PlaceWall(worldX, y, WallID.LivingLeaf);
                    ClearTileMechanics(Framing.GetTileSafely(worldX, y));
                }
            }

            // 4. Ligacao da sala com o tronco oco (vao no chao da sala).
            for (int offsetX = -1; offsetX <= 1; offsetX++)
            {
                WorldGen.KillTile(centerX + offsetX, roomFloorY, noItem: true);
                WorldGen.PlaceWall(centerX + offsetX, roomFloorY, WallID.LivingWood);
            }

            // 5. Moveis do escritorio: mesa, cadeira e vela.
            PlaceOfficeFurniture(centerX, roomFloorY);

            // 6. Bau com suprimentos no canto da sala.
            PlaceCanopyChest(centerX + TreeRoomHalfWidth - 5, roomFloorY);

            // 7. Teto de folhas e galhos acima da sala.
            PlaceBranchBlob(centerX - 4, ceilingY + 2, -1, 16, -2, 3);
            PlaceBranchBlob(centerX + 4, ceilingY + 2, 1, 16, -2, 3);
        }

        private static int GetTrunkOuterHalfWidth(float progress)
        {
            // Mais largo que a arvore oca vanilla: base 8, afinando para 6 no alto.
            int baseWidth = 8 - (int)(progress * 2f);
            int rootFlare = progress > 0.78f ? (int)((progress - 0.78f) * 16f) : 0;
            return baseWidth + rootFlare;
        }

        private static int GetTrunkHollowHalfWidth(float progress)
        {
            int baseWidth = progress < 0.15f ? 2 : TreeHollowHalfWidth - 1;
            return System.Math.Min(baseWidth, 3);
        }

        private static void CarveTreeEntrance(int centerX, int floorY)
        {
            int entranceHeight = 8;

            for (int y = floorY - entranceHeight; y <= floorY; y++)
            {
                float progress = (y - (floorY - entranceHeight)) / (float)entranceHeight;
                int halfWidth = 2 + (int)(System.Math.Sin(progress * System.Math.PI) * 2f);

                for (int x = centerX - halfWidth; x <= centerX + halfWidth; x++)
                {
                    WorldGen.KillTile(x, y, noItem: true);
                    WorldGen.KillWall(x, y);
                    WorldGen.PlaceWall(x, y, WallID.LivingWood);
                    ClearTileMechanics(Framing.GetTileSafely(x, y));
                }
            }

            // Garante chao no vao de entrada.
            for (int x = centerX - 4; x <= centerX + 4; x++)
            {
                PlaceBlock(x, floorY + 1, TileID.Grass);

                for (int y = floorY + 2; y <= floorY + 6; y++)
                {
                    PlaceBlock(x, y, TileID.Dirt);
                }
            }
        }

        private static void PlaceOfficeFurniture(int centerX, int roomFloorY)
        {
            // Mesa a esquerda, cadeira ao centro, vela em cima da mesa.
            PlaceItemTile(centerX - 5, roomFloorY - 1, ItemID.LivingWoodTable);
            PlaceItemTile(centerX - 2, roomFloorY - 1, ItemID.LivingWoodChair);

            // A mesa ocupa duas linhas (roomFloorY-1 e roomFloorY-2),
            // entao a vela fica na linha de cima da mesa (roomFloorY-3).
            PlaceCandleOnTable(centerX - 5, roomFloorY - 3);
        }

        private static void PlaceCandleOnTable(int x, int y)
        {
            WorldGen.PlaceObject(x, y, TileID.Candles, mute: true, style: 0);

            Tile candle = Framing.GetTileSafely(x, y);
            if (!candle.HasTile || candle.TileType != TileID.Candles)
            {
                WorldGen.PlaceTile(x, y, TileID.Candles, mute: true, forced: true);
            }
        }

        private static void PlaceBranchBlob(int startX, int startY, int direction, int length, int rise, int thickness)
        {
            int tipX = startX;
            int tipY = startY;

            for (int i = 0; i <= length; i++)
            {
                float progress = i / (float)length;
                int x = startX + i * direction;
                int y = startY + (int)(rise * progress);
                int blobThickness = System.Math.Max(1, thickness - (int)(progress * thickness));

                PlaceWoodBlob(x, y, blobThickness, System.Math.Max(1, blobThickness / 2));
                tipX = x;
                tipY = y;
            }

            PlaceLeafBlob(tipX + direction * 3, tipY, 7, 4);
        }

        private static void PlaceRoots(int centerX, int floorY)
        {
            PlaceRoot(centerX - 10, floorY + 1, -1, 22);
            PlaceRoot(centerX + 10, floorY + 1, 1, 22);
            PlaceRoot(centerX - 4, floorY + 1, -1, 14);
            PlaceRoot(centerX + 4, floorY + 1, 1, 14);
        }

        private static void PlaceRoot(int startX, int startY, int direction, int length)
        {
            for (int i = 0; i <= length; i++)
            {
                int x = startX + i * direction;
                int y = startY + i / 8;
                PlaceBlock(x, y, TileID.LivingWood);
            }
        }

        private static void PlaceCanopy(int centerX, int floorY)
        {
            int roomTopY = floorY - TreeHeight - TreeRoomHeight;
            int canopyCenterY = roomTopY - 6;

            // Copa grande de folhas ao redor do topo da arvore.
            PlaceTreeCanopy(centerX, canopyCenterY);

            // Folhas garantidas em volta da sala para parecer copa.
            PlaceLeafBlob(centerX - TreeRoomHalfWidth - 4, roomTopY - 3, 8, 6);
            PlaceLeafBlob(centerX + TreeRoomHalfWidth + 4, roomTopY - 3, 8, 6);
            PlaceLeafBlob(centerX, roomTopY - 7, 14, 5);
        }

        private static void PlaceTreeCanopy(int centerX, int centerY)
        {
            for (int offsetY = -14; offsetY <= 16; offsetY++)
            {
                float progress = (offsetY + 14) / 30f;
                float rowWidth = 6f + (float)System.Math.Sin(progress * System.Math.PI) * 26f;

                if (progress < 0.22f)
                {
                    rowWidth *= 0.70f + progress * 1.35f;
                }

                if (progress > 0.70f)
                {
                    rowWidth *= 1f - (progress - 0.70f) * 1.25f;
                }

                int rowCenterX = centerX + (int)(System.Math.Sin(progress * System.Math.PI * 1.15f) * 4f);

                for (int offsetX = -32; offsetX <= 32; offsetX++)
                {
                    float normalized = System.Math.Abs(offsetX - (rowCenterX - centerX)) / rowWidth;
                    float edgeNoise = GetCanopyNoise(offsetX, offsetY) * 0.16f;

                    if (normalized <= 1f + edgeNoise)
                    {
                        int x = centerX + offsetX;
                        int y = centerY + offsetY;

                        // Nao cobre a sala de madeira.
                        Tile existing = Framing.GetTileSafely(x, y);
                        if (existing.HasTile && existing.TileType == TileID.LivingWood)
                        {
                            continue;
                        }

                        PlaceBlock(x, y, TileID.LeafBlock);
                    }
                }
            }
        }

        private static float GetCanopyNoise(int offsetX, int offsetY)
        {
            int hash;
            unchecked
            {
                hash = offsetX * 18731 + offsetY * 7829;
                hash ^= hash >> 11;
                hash *= 1103515245;
            }

            return ((hash & 1023) / 1023f) - 0.5f;
        }

        private static void PlaceLeafBlob(int centerX, int centerY, int radiusX, int radiusY)
        {
            for (int offsetX = -radiusX; offsetX <= radiusX; offsetX++)
            {
                for (int offsetY = -radiusY; offsetY <= radiusY; offsetY++)
                {
                    float normalized =
                        (offsetX * offsetX) / (float)(radiusX * radiusX)
                        + (offsetY * offsetY) / (float)(radiusY * radiusY);

                    if (normalized <= 1f && WorldGen.genRand.Next(100) < 78)
                    {
                        Tile existing = Framing.GetTileSafely(centerX + offsetX, centerY + offsetY);
                        if (existing.HasTile && existing.TileType == TileID.LivingWood)
                        {
                            continue;
                        }

                        PlaceBlock(centerX + offsetX, centerY + offsetY, TileID.LeafBlock);
                    }
                }
            }
        }

        // ---------------------------------------------------------------
        // Lagos, banco, girassois, mudas e decoracao
        // ---------------------------------------------------------------

        private static List<int> PlacePonds(int centerX, int floorY)
        {
            List<int> pondCenters = new List<int>();
            int pondCount = WorldGen.genRand.Next(1, 3); // 1 ou 2 lagos
            int firstSide = WorldGen.genRand.Next(2) == 0 ? -1 : 1;

            for (int i = 0; i < pondCount; i++)
            {
                int side = i == 0 ? firstSide : -firstSide;
                int offset = side * WorldGen.genRand.Next(DomeHalfWidth / 2 - 8, DomeHalfWidth / 2 + 6);
                int pondCenterX = centerX + offset;
                int pondHalfWidth = WorldGen.genRand.Next(7, 11);
                int pondDepth = WorldGen.genRand.Next(3, 6);

                PlacePond(pondCenterX, floorY, pondHalfWidth, pondDepth);
                pondCenters.Add(pondCenterX);
            }

            return pondCenters;
        }

        private static void PlacePond(int pondCenterX, int floorY, int pondHalfWidth, int pondDepth)
        {
            int pondSurfaceY = floorY + 1;

            for (int offsetX = -pondHalfWidth - 2; offsetX <= pondHalfWidth + 2; offsetX++)
            {
                int x = pondCenterX + offsetX;
                int rimY = floorY;

                if (System.Math.Abs(offsetX) > pondHalfWidth)
                {
                    PlaceBlock(x, rimY, TileID.Grass);

                    for (int y = rimY + 1; y <= floorY + pondDepth + 2; y++)
                    {
                        PlaceBlock(x, y, TileID.Dirt);
                    }

                    continue;
                }

                int depthHere = pondDepth - System.Math.Abs(offsetX) / 4;
                int bottomY = pondSurfaceY + depthHere;

                WorldGen.KillTile(x, floorY, noItem: true);

                for (int y = pondSurfaceY; y <= bottomY; y++)
                {
                    WorldGen.KillTile(x, y, noItem: true);
                    WorldGen.KillWall(x, y);
                    WorldGen.PlaceWall(x, y, WallID.LivingLeaf);

                    if (y < bottomY)
                    {
                        SetWater(x, y);
                    }
                    else
                    {
                        PlaceBlock(x, y, TileID.Dirt);
                    }
                }
            }

            Liquid.QuickWater(3);
        }

        private static void PlaceBenchBesidePond(int centerX, int floorY, int pondCenterX)
        {
            // Lado do banco: o lado do lago voltado para o centro da cupula.
            int side = pondCenterX >= centerX ? -1 : 1;
            int benchX = pondCenterX + side * 13;
            int groundY = FindFloorY(centerX, floorY, benchX);

            if (groundY <= 0)
            {
                groundY = floorY;
            }

            ClearObjectSpace(benchX, groundY - 1, 3, 4);
            WorldGen.PlaceObject(benchX, groundY - 1, TileID.Benches, mute: true, style: 0);

            Tile bench = Framing.GetTileSafely(benchX, groundY - 1);
            if (!bench.HasTile || bench.TileType != TileID.Benches)
            {
                WorldGen.PlaceTile(benchX, groundY - 1, TileID.Benches, mute: true, forced: true);
            }
        }

        private static void PlaceSunflowers(int centerX, int floorY, List<int> pondCenters)
        {
            // No minimo 1 girassol, no maximo 2.
            int target = WorldGen.genRand.Next(1, 3);
            int placed = 0;

            for (int attempts = 0; attempts < 120 && placed < target; attempts++)
            {
                int x = centerX + WorldGen.genRand.Next(-DomeHalfWidth + 12, DomeHalfWidth - 12);

                if (!IsSpotFree(centerX, x, pondCenters, 12))
                {
                    continue;
                }

                int groundY = FindFloorY(centerX, floorY, x);

                if (groundY <= 0)
                {
                    continue;
                }

                ClearObjectSpace(x, groundY - 1, 2, 4);
                WorldGen.PlaceObject(x, groundY - 1, TileID.Sunflower, mute: true);

                Tile flower = Framing.GetTileSafely(x, groundY - 1);
                if (flower.HasTile && flower.TileType == TileID.Sunflower)
                {
                    placed++;
                }
            }

            // Se a tentativa aleatoria falhou, forca um girassol perto da arvore.
            if (placed == 0)
            {
                int fallbackX = centerX - 22;
                int groundY = FindFloorY(centerX, floorY, fallbackX);

                if (groundY > 0)
                {
                    ClearObjectSpace(fallbackX, groundY - 1, 2, 4);
                    WorldGen.PlaceObject(fallbackX, groundY - 1, TileID.Sunflower, mute: true);
                }
            }
        }

        private static void PlaceAcornSaplings(int centerX, int floorY, List<int> pondCenters)
        {
            // Pelo menos 2 mudas plantadas a partir de bolotas (viram arvores pequenas).
            int target = WorldGen.genRand.Next(MinSaplings, MaxSaplings + 1);
            int placed = 0;

            for (int attempts = 0; attempts < 200 && placed < target; attempts++)
            {
                int x = centerX + WorldGen.genRand.Next(-DomeHalfWidth + 14, DomeHalfWidth - 14);

                if (!IsSpotFree(centerX, x, pondCenters, 12))
                {
                    continue;
                }

                int groundY = FindFloorY(centerX, floorY, x);

                if (groundY <= 0)
                {
                    continue;
                }

                if (TryPlaceSapling(x, groundY))
                {
                    placed++;
                }
            }

            // Garantia de 2 mudas em posicoes fixas se faltar.
            int[] fallbackOffsets = { -46, 46, -32, 32 };
            for (int i = 0; i < fallbackOffsets.Length && placed < MinSaplings; i++)
            {
                int x = centerX + fallbackOffsets[i];

                if (!IsSpotFree(centerX, x, pondCenters, 8))
                {
                    continue;
                }

                int groundY = FindFloorY(centerX, floorY, x);

                if (groundY > 0 && TryPlaceSapling(x, groundY))
                {
                    placed++;
                }
            }
        }

        private static bool TryPlaceSapling(int x, int groundY)
        {
            int baseY = groundY - 1;

            if (!WorldGen.InWorld(x, baseY - 1, 10))
            {
                return false;
            }

            if (!Main.tile[x, groundY].HasTile || Main.tile[x, groundY].TileType != TileID.Grass)
            {
                return false;
            }

            if (Main.tile[x, baseY].HasTile || Main.tile[x, baseY - 1].HasTile)
            {
                return false;
            }

            WorldGen.PlaceTile(x, baseY, TileID.Saplings, mute: true, forced: true);

            Tile sapling = Framing.GetTileSafely(x, baseY);
            if (!sapling.HasTile || sapling.TileType != TileID.Saplings)
            {
                return false;
            }

            WorldGen.SquareTileFrame(x, baseY);

            // Avisa o sistema de crescimento que esta muda foi plantada por bolota.
            UndergroundAcornGrowthSystem.TrackSapling(x, baseY);
            return true;
        }

        private static bool IsSpotFree(int centerX, int worldX, List<int> pondCenters, int minDistanceToPond)
        {
            // Nao planta em cima do tronco da arvore central.
            if (System.Math.Abs(worldX - centerX) < 11)
            {
                return false;
            }

            for (int i = 0; i < pondCenters.Count; i++)
            {
                if (System.Math.Abs(worldX - pondCenters[i]) < minDistanceToPond)
                {
                    return false;
                }
            }

            return true;
        }

        private static void PlaceCobwebsAndVines(int centerX, int floorY)
        {
            // Teias de aranha: 4 a 8 blocos aleatorios grudados no teto/laterais altas.
            int webClusters = WorldGen.genRand.Next(4, 9);

            for (int i = 0; i < webClusters; i++)
            {
                int x = centerX + WorldGen.genRand.Next(-DomeHalfWidth + 12, DomeHalfWidth - 12);
                int ceilingY = FindDomeCeilingY(centerX, floorY, x);

                if (ceilingY <= 0)
                {
                    continue;
                }

                int radiusX = WorldGen.genRand.Next(2, 5);
                int radiusY = WorldGen.genRand.Next(1, 4);

                for (int offsetX = -radiusX; offsetX <= radiusX; offsetX++)
                {
                    for (int offsetY = 0; offsetY <= radiusY; offsetY++)
                    {
                        int tx = x + offsetX;
                        int ty = ceilingY + 1 + offsetY;

                        if (!IsInsideDome(tx - centerX, ty - floorY, -0.04f))
                        {
                            continue;
                        }

                        if (Framing.GetTileSafely(tx, ty).HasTile)
                        {
                            continue;
                        }

                        if (WorldGen.genRand.Next(100) < 55)
                        {
                            PlaceBlock(tx, ty, TileID.Cobweb);
                        }
                    }
                }
            }

            // Vinhas: 7 a 13 fios descendo do teto em alturas aleatorias.
            int vineCount = WorldGen.genRand.Next(7, 14);

            for (int i = 0; i < vineCount; i++)
            {
                int x = centerX + WorldGen.genRand.Next(-DomeHalfWidth + 16, DomeHalfWidth - 16);
                int ceilingY = FindDomeCeilingY(centerX, floorY, x);

                if (ceilingY <= 0)
                {
                    continue;
                }

                int length = WorldGen.genRand.Next(6, 17);

                // Garante bloco de apoio acima da vinha.
                PlaceBlock(x, ceilingY, TileID.LeafBlock);

                for (int j = 1; j <= length; j++)
                {
                    int ty = ceilingY + j;

                    if (!IsInsideDome(x - centerX, ty - floorY, -0.05f))
                    {
                        break;
                    }

                    if (Framing.GetTileSafely(x, ty).HasTile)
                    {
                        break;
                    }

                    WorldGen.PlaceTile(x, ty, TileID.Vines, mute: true, forced: true);
                }

                WorldGen.SquareTileFrame(x, ceilingY + 1);
            }
        }

        private static void PlaceSmallDecorations(int centerX, int floorY, List<int> pondCenters)
        {
            for (int i = 0; i < 22; i++)
            {
                int x = centerX + WorldGen.genRand.Next(-DomeHalfWidth + 8, DomeHalfWidth - 8);

                if (!IsSpotFree(centerX, x, pondCenters, 10))
                {
                    continue;
                }

                int y = FindFloorY(centerX, floorY, x);

                if (y > 0 && !Framing.GetTileSafely(x, y - 1).HasTile)
                {
                    WorldGen.PlaceTile(x, y - 1, TileID.Plants, mute: true, forced: true);
                }
            }
        }

        private static void PlaceCanopyChest(int chestX, int floorY)
        {
            int chestIndex = WorldGen.PlaceChest(chestX, floorY - 2, (ushort)TileID.Containers, false, NormalChestStyle);

            if (chestIndex < 0)
            {
                return;
            }

            Chest chest = Main.chest[chestIndex];
            AddChestItem(chest, 0, ModContent.ItemType<LivingBark>(), WorldGen.genRand.Next(5, 11));
            AddChestItem(chest, 1, ItemID.Acorn, WorldGen.genRand.Next(4, 9));
            AddChestItem(chest, 2, ItemID.VineRope, WorldGen.genRand.Next(20, 41));
            AddChestItem(chest, 3, ModContent.ItemType<RootFiber>(), WorldGen.genRand.Next(6, 14));
        }

        private static void AddChestItem(Chest chest, int slot, int itemType, int stack)
        {
            chest.item[slot].SetDefaults(itemType);
            chest.item[slot].stack = stack;
        }

        // ---------------------------------------------------------------
        // Auxiliares de terreno e construcao
        // ---------------------------------------------------------------

        private static int FindFloorY(int centerX, int floorY, int worldX)
        {
            for (int y = floorY - 8; y <= floorY + 8; y++)
            {
                Tile tile = Framing.GetTileSafely(worldX, y);

                if (tile.HasTile && (tile.TileType == TileID.Grass || tile.TileType == TileID.Dirt))
                {
                    return y;
                }
            }

            return -1;
        }

        private static int FindDomeCeilingY(int centerX, int floorY, int worldX)
        {
            int offsetX = worldX - centerX;

            for (int offsetY = -DomeHeight - 2; offsetY <= -10; offsetY++)
            {
                int worldY = floorY + offsetY;

                if (!IsInsideDome(offsetX, offsetY, 0.02f))
                {
                    continue;
                }

                if (Framing.GetTileSafely(worldX, worldY).HasTile)
                {
                    return worldY;
                }
            }

            return -1;
        }

        private static void PlaceItemTile(int x, int y, int itemType)
        {
            if (y <= 0)
            {
                return;
            }

            Item furniture = new Item();
            furniture.SetDefaults(itemType);

            if (furniture.createTile < TileID.Dirt)
            {
                return;
            }

            ClearObjectSpace(x, y, 2, 4);
            WorldGen.PlaceObject(x, y, furniture.createTile, mute: true, style: furniture.placeStyle);
        }

        private static void ClearObjectSpace(int centerX, int bottomY, int halfWidth, int height)
        {
            for (int x = centerX - halfWidth; x <= centerX + halfWidth; x++)
            {
                for (int y = bottomY - height + 1; y <= bottomY; y++)
                {
                    WorldGen.KillTile(x, y, noItem: true);
                    ClearTileMechanics(Framing.GetTileSafely(x, y));
                }
            }
        }

        private static void PlaceWoodBlob(int centerX, int centerY, int radiusX, int radiusY)
        {
            for (int offsetX = -radiusX; offsetX <= radiusX; offsetX++)
            {
                for (int offsetY = -radiusY; offsetY <= radiusY; offsetY++)
                {
                    float normalized =
                        (offsetX * offsetX) / (float)(radiusX * radiusX)
                        + (offsetY * offsetY) / (float)(radiusY * radiusY);

                    if (normalized <= 1f)
                    {
                        PlaceBlock(centerX + offsetX, centerY + offsetY, TileID.LivingWood);
                    }
                }
            }
        }

        private static bool IsInsideDome(int offsetX, int offsetY, float extra)
        {
            return GetDomeNormalizedValue(offsetX, offsetY) <= 1f + extra + GetDomeEdgeNoise(offsetX, offsetY);
        }

        private static float GetDomeNormalizedValue(int offsetX, int offsetY)
        {
            return (offsetX * offsetX) / (float)(DomeHalfWidth * DomeHalfWidth)
                + (offsetY * offsetY) / (float)(DomeHeight * DomeHeight);
        }

        private static float GetDomeEdgeNoise(int offsetX, int offsetY)
        {
            int hash;
            unchecked
            {
                hash = offsetX * 73471 + offsetY * 91291;
                hash ^= hash >> 13;
                hash *= 1274126177;
            }

            float noise = ((hash & 1023) / 1023f) - 0.5f;
            float verticalWeight = offsetY < -8 ? 1f : 0.25f;
            return noise * 0.08f * verticalWeight;
        }

        private static int GetFloorNoise(int offsetX)
        {
            int hash;
            unchecked
            {
                hash = offsetX * 92821;
                hash ^= hash >> 11;
            }

            return ((hash & 0x7fffffff) % 5) - 2;
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }

        private static void SetWater(int x, int y)
        {
            Tile tile = Framing.GetTileSafely(x, y);
            ClearTileMechanics(tile);
            tile.LiquidAmount = 255;
            tile.LiquidType = LiquidID.Water;
        }

        private static void PlaceBlock(int x, int y, int tileType)
        {
            if (!WorldGen.InWorld(x, y, 10))
            {
                return;
            }

            WorldGen.KillTile(x, y, noItem: true);
            WorldGen.PlaceTile(x, y, tileType, mute: true, forced: true);
            WorldGen.SquareTileFrame(x, y);

            Tile tile = Framing.GetTileSafely(x, y);
            ClearTileMechanics(tile);
            tile.LiquidAmount = 0;
        }

        private static void ClearDomeWires(int centerX, int floorY)
        {
            for (int offsetX = -DomeHalfWidth - 4; offsetX <= DomeHalfWidth + 4; offsetX++)
            {
                for (int offsetY = -DomeHeight - 4; offsetY <= 12; offsetY++)
                {
                    if (!IsInsideDome(offsetX, offsetY, 0.10f))
                    {
                        continue;
                    }

                    ClearTileMechanics(Framing.GetTileSafely(centerX + offsetX, floorY + offsetY));
                }
            }
        }

        private static void ClearTileMechanics(Tile tile)
        {
            tile.RedWire = false;
            tile.BlueWire = false;
            tile.GreenWire = false;
            tile.YellowWire = false;
            tile.HasActuator = false;
            tile.IsActuated = false;
        }
    }
}

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Pelolelo.Items.Materials;
using Pelolelo.Tiles.Furniture;

namespace Pelolelo.Systems
{
    public class UndergroundLivingGroveDomeSystem : ModSystem
    {
        private const int DomeHalfWidth = 74;
        private const int DomeHeight = 74;
        private const int DungeonAvoidanceTileq = 320;
        private const int NormalChessStyle = 0;

        // Arvore oca central (um pouco maior que a arvore oca vanilla).
        private const int TreeHeight = 40;
        private const int TreeRoomHeight = 10;
        private const int TreeRoomHalfWidth = 10;
        private const int TreeHollowHalfWidth = 4;

        // Mudas plantadas por bolota: no minimo 2.
        private const int MinSaplings = 2;
        private const int MaxSaplings = 4;

        // Area da sala no topo da arvore: folhas nao podem invadir.
        private static bool _protectTreeRoom;
        private static Rectangle _treeRoomRect;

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

        // No mundo novo o bioma nasce no subterraneo, numa caverna comum.
        private static bool TryPlaceDomeInNewWorld(out Point placedAt)
        {
            placedAt = Point.Zero;

            int minY = GetPreferredDomeMinY();
            int maxY = GetPreferredDomeMaxY();

            if (maxY <= minY)
            {
                maxY = minY + 120;
            }

            // Em mapas quequenos o intervalo horizontal pode ser invalido ou estreito,
            // ento limitamos ao espaco disponivel e tentaamos mais vezes.
            int minX = Math.Max(30, DomeHalfWidth + 24);
            int maxX = Main.maxTilesX - DomeHalfWidth - 24;
            if (maxX <= minX)
            {
                maxX = minX + 1;
            }

            for (int attempts = 0; attempts < 7000; attempts++)
            {
                int centerX = WorldGen.genRand.Next(minX, maxX);
                int floorY = WorldGen.genRand.Next(minY, maxY);

                if (TryPlaceDomeAtWorldgen(centerX, floorY, out placedAt))
                {
                    return true;
                }
            }

            // Segunda passada: afrouxa a faixa vertical para mapas quequenos.
            int minY2 = Math.Max(DomeHeight + 48, (int)((Main.worldSurface + Main.rockLayer) * 0.4f));
            int maxY2 = (int)Main.rockLayer + 180;
            if (maxY2 <= minY2)
            {
                maxY2 = minY2 + 120;
            }

            for (int attempts = 0; attempts < 10000; attempts++)
            {
                int centerX = WorldGen.genRand.Next(minX, maxX);
                int floorY = WorldGen.genRand.Next(minY2, maxY2);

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

                    if (Main.tileSolid[(ushort)tile.TileType])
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
            return solidSamples >= 24
                && normalCaveSamples >= 18
                && blockedSamples == 0
                && forbiddenWallSamples == 0
                && liquidSamples <= 3;
        }

        private static bool IsTooCloseToDungeon(int centerX)
        {
            return Main.dungeonX > 0 && System.Math.Abs(centerX - Main.dungeoX) < DungeonAvoidanceTiles;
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
            _protectTreeRoom = false;
            ClearDomeInterior(centerX, floorY);
            PlaceDomeShell(centerX, floorY);
            PlaceStableForestFloor(centerX, floorY);
            PlaceCentralHollowTree(centerX, floorY);
            PlaceRoots(centerX, floorY);
            PlaceCanopy(centerX, floorY);

            List<int> pondCenters = PlacePonds(centerX, floorY);

            // O banco e o unico elemento fixo: fica sempre ao lado do primeiro lago.
            int benchX = GetBenchX(centerX, pondCenters[0]);
            PlaceBenchBesidePond(centerX, floorY, pondCenters[0]);

            PlaceSunflowers(centerX, floorY, pondCenters, benchX);
            PlaceAcornSaplings(centerX, floorY, pondCenters);
            PlaceCobwebsAndVines(centerX, floorY);
            PlaceSmallDecorations(centerX, floorY, pondCenters);
            ClearDomeWires(centerX, floorY);
            _protectTreeRoom = false;

            // Guarda onde o bioma nasceu (usado pelo bioma e pelo save).
            VirelithWorldSystem.SetLivingGroveDome(centerX, floorY);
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
                    tile.LiqUidType = LiquidID.Water;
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

        // Chao liso: todas as colunas do bioma ficam no mesmo nivel (floorY + 1).
        private static void PlaceStableForestFloor(int centerX, int floorY)
        {
            int topY = floorY + 1;
            int halfWidth = DomeHalfWidth + 2;

            for (int offsetX = -halfWidth; offsetX <= halfWidth; offsetX++)
            {
                int worldX = centerX + offsetX;

                PlaceBlock(worldX, topY, TileID.Grass);

                for (int y = topY + 1; y <= floorY + 10; y++)
                {
                    PlaceBlock(worldX, y, y <= topY + 4 ? TileID.Dirt : TileID.Stone);
                }
            }
        }

        // -----------------------------------------------------------------
        // Arvore oca central (templos)
        // -----------------------------------------------------------------

        private static void PlaceCentralHollowTree(int centerX, int floorY)
        {
            int roomFloorY = floorY - TreeHeight;
            int roomTopY = roomFloorY - TreeRoomHeight;
            int ceilingY = roomTopY - 4;

            // Protege a sala inteira para a copa de folhas nao cobrir os moveis.
            _treeRoomRect = new Rectangle(
                centerX - TreeRoomHalfWidth,
                roomTopY,
                TreeRoomHalfWidth * 2 + 1,
                TreeRoomHeight + 1);
            _protectTreeRoom = true;

            // 1. Tronco oco: do chao ate a sala.
            for (int y = roomFloorY; y <= floorY + 4; y++)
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
            int
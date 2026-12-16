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
        private const int DomeHeight = 54;
        private const int DungeonAvoidanceTiles = 320;
        private const int TreeHeight = 40;
        private const int SmallDomeTreeCount = 5;
        private const int NormalChestStyle = 0;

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
            PlaceSlenderHollowTree(centerX, floorY);
            PlaceRoots(centerX, floorY);
            PlaceLeafCrowns(centerX, floorY);
            PlaceCeilingRoots(centerX, floorY);
            PlaceSmallPond(centerX, floorY);
            PlaceSmallDomeTrees(centerX, floorY);
            PlaceVisitorFurniture(centerX, floorY);
            PlaceSmallDecorations(centerX, floorY);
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

        private static void PlaceSlenderHollowTree(int centerX, int floorY)
        {
            int topY = floorY - TreeHeight;
            int bottomY = floorY;

            for (int y = topY; y <= bottomY; y++)
            {
                float progress = (y - topY) / (float)(bottomY - topY);
                int rowCenterX = centerX + GetTreeCenterOffset(y, topY);
                int outerHalfWidth = GetTreeOuterHalfWidth(progress);
                int hollowHalfWidth = GetTreeHollowHalfWidth(progress);

                for (int offsetX = -outerHalfWidth; offsetX <= outerHalfWidth; offsetX++)
                {
                    int worldX = rowCenterX + offsetX;
                    bool hollow = progress > 0.18f && progress < 0.90f && System.Math.Abs(offsetX) <= hollowHalfWidth;

                    if (hollow)
                    {
                        WorldGen.KillTile(worldX, y, noItem: true);
                        WorldGen.PlaceWall(worldX, y, WallID.LivingLeaf);
                        continue;
                    }

                    PlaceBlock(worldX, y, TileID.LivingWood);
                }
            }

            CarveTreeEntrance(centerX, floorY);
            PlaceCurvedBranch(centerX - 1, topY + 11, -1, 24, -8, 3);
            PlaceCurvedBranch(centerX + 1, topY + 14, 1, 24, -7, 3);
            PlaceCurvedBranch(centerX - 2, topY + 24, -1, 18, -3, 2);
            PlaceCurvedBranch(centerX + 2, topY + 27, 1, 18, -3, 2);
        }

        private static int GetTreeOuterHalfWidth(float progress)
        {
            int trunk = 5 + (int)(System.Math.Sin(progress * System.Math.PI) * 3f);
            int rootFlare = progress > 0.72f ? (int)((progress - 0.72f) * 12f) : 0;
            return trunk + rootFlare;
        }

        private static int GetTreeHollowHalfWidth(float progress)
        {
            return 2 + (int)(System.Math.Sin(progress * System.Math.PI) * 2f);
        }

        private static int GetTreeCenterOffset(int y, int topY)
        {
            float wave = (float)System.Math.Sin((y - topY) * 0.22f);
            return (int)(wave * 1.5f);
        }

        private static void CarveTreeEntrance(int centerX, int floorY)
        {
            for (int y = floorY - 8; y <= floorY; y++)
            {
                float progress = (y - (floorY - 8)) / 8f;
                int halfWidth = 2 + (int)(System.Math.Sin(progress * System.Math.PI) * 2f);

                for (int x = centerX - halfWidth; x <= centerX + halfWidth; x++)
                {
                    WorldGen.KillTile(x, y, noItem: true);
                    WorldGen.PlaceWall(x, y, WallID.LivingLeaf);
                }
            }
        }

        private static void PlaceCurvedBranch(int startX, int startY, int direction, int length, int rise, int startThickness)
        {
            int previousX = startX;
            int previousY = startY;
            int tipX = startX;
            int tipY = startY;

            for (int i = 0; i <= length; i++)
            {
                float progress = i / (float)length;
                int x = startX + i * direction;
                int y = startY + (int)(rise * progress) + (int)(System.Math.Sin(progress * System.Math.PI) * -3f);
                int thickness = System.Math.Max(1, startThickness - (int)(progress * startThickness));

                PlaceWoodBlob(x, y, thickness, System.Math.Max(1, thickness / 2));

                if (i > 0)
                {
                    PlaceWoodLine(previousX, previousY, x, y, thickness);
                }

                previousX = x;
                previousY = y;
                tipX = x;
                tipY = y;
            }

            PlaceLeafBlob(tipX + direction * 3, tipY, 9, 5);
        }

        private static void PlaceRoots(int centerX, int floorY)
        {
            PlaceRoot(centerX - 7, floorY, -1, 24);
            PlaceRoot(centerX + 7, floorY, 1, 24);
            PlaceRoot(centerX - 3, floorY + 1, -1, 16);
            PlaceRoot(centerX + 3, floorY + 1, 1, 16);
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

        private static void PlaceSmallPond(int centerX, int floorY)
        {
            int pondCenterX = centerX + DomeHalfWidth / 2 - 10;
            int pondSurfaceY = floorY + 1;
            int pondHalfWidth = 9;
            int pondDepth = 4;

            PlaceTinyWaterfall(pondCenterX, pondSurfaceY);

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

        private static void PlaceSmallDomeTrees(int centerX, int floorY)
        {
            int placed = 0;
            int pondCenterX = centerX + DomeHalfWidth / 2 - 10;
            int[] preferredOffsets = { -58, -42, -25, 48, 62 };

            for (int i = 0; i < preferredOffsets.Length && placed < SmallDomeTreeCount; i++)
            {
                int x = centerX + preferredOffsets[i];
                int groundY = FindFloorY(centerX, floorY, x);

                if (groundY <= 0 || System.Math.Abs(x - pondCenterX) < 18)
                {
                    continue;
                }

                PlaceSmallDomeTree(x, groundY, placed);
                placed++;
            }

            for (int attempts = 0; attempts < 80 && placed < SmallDomeTreeCount; attempts++)
            {
                int x = centerX + WorldGen.genRand.Next(-DomeHalfWidth + 12, DomeHalfWidth - 12);

                if (System.Math.Abs(x - centerX) < 24 || System.Math.Abs(x - pondCenterX) < 18)
                {
                    continue;
                }

                int groundY = FindFloorY(centerX, floorY, x);

                if (groundY <= 0)
                {
                    continue;
                }

                PlaceSmallDomeTree(x, groundY, placed);
                placed++;
            }
        }

        private static void PlaceSmallDomeTree(int centerX, int groundY, int variant)
        {
            int trunkHeight = 6 + variant % 3 + WorldGen.genRand.Next(0, 2);
            int lean = WorldGen.genRand.Next(-1, 2);
            int topX = centerX;

            ClearObjectSpace(centerX, groundY - 1, 6, 13);

            for (int i = 1; i <= trunkHeight; i++)
            {
                int y = groundY - i;
                int x = centerX + (lean * i) / 5;
                topX = x;
                PlaceBlock(x, y, TileID.LivingWood);

                if (i > 2 && i % 3 == 0)
                {
                    PlaceBlock(x + (lean == 0 ? 1 : lean), y, TileID.LivingWood);
                }
            }

            int canopyY = groundY - trunkHeight - 2;
            PlaceLeafBlob(topX, canopyY, 6 + WorldGen.genRand.Next(0, 3), 4);
        }

        private static void PlaceVisitorFurniture(int centerX, int floorY)
        {
            int leftLampGroundY = FindFloorY(centerX, floorY, centerX - DomeHalfWidth + 14);
            int rightLampGroundY = FindFloorY(centerX, floorY, centerX + DomeHalfWidth - 14);

            PlaceFurnitureFromItem(centerX - DomeHalfWidth + 14, leftLampGroundY - 1, ItemID.LivingWoodLamp, 2, 4);
            PlaceFurnitureFromItem(centerX + DomeHalfWidth - 14, rightLampGroundY - 1, ItemID.LivingWoodLamp, 2, 4);

            PlaceBenchIfPossible(centerX - DomeHalfWidth / 2, floorY);
            PlaceBenchIfPossible(centerX + DomeHalfWidth / 3, floorY);
        }

        private static void PlaceBenchIfPossible(int centerX, int floorY)
        {
            int groundY = FindFloorY(centerX, floorY, centerX);

            if (groundY <= 0)
            {
                return;
            }

            ClearObjectSpace(centerX, groundY - 1, 4, 3);
            WorldGen.PlaceObject(centerX, groundY - 1, TileID.Benches, mute: true, style: 0);
            WorldGen.PlaceTile(centerX, groundY - 1, TileID.Benches, mute: true, forced: true);
        }

        private static void PlaceFurnitureFromItem(int x, int y, int itemType, int halfWidth, int height)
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

            ClearObjectSpace(x, y, halfWidth, height);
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

        private static void PlaceTinyWaterfall(int pondCenterX, int pondSurfaceY)
        {
            int topY = pondSurfaceY - 10;

            for (int y = topY; y <= pondSurfaceY - 1; y++)
            {
                for (int offsetX = -1; offsetX <= 1; offsetX++)
                {
                    int x = pondCenterX + offsetX;
                    WorldGen.KillWall(x, y);
                    WorldGen.PlaceWall(x, y, WallID.Waterfall);
                }
            }

            PlaceBlock(pondCenterX - 3, topY, TileID.Dirt);
            PlaceBlock(pondCenterX + 3, topY, TileID.Dirt);
            PlaceBlock(pondCenterX - 2, topY + 1, TileID.Dirt);
            PlaceBlock(pondCenterX + 2, topY + 1, TileID.Dirt);
        }

        private static void PlaceLeafCrowns(int centerX, int floorY)
        {
            int canopyCenterY = floorY - TreeHeight - 2;

            PlaceTreeCanopy(centerX + 2, canopyCenterY);

            // Galhos desenhados depois das folhas para aparecerem dentro da copa.
            PlaceWoodLine(centerX, floorY - TreeHeight + 2, centerX - 17, canopyCenterY + 2, 1);
            PlaceWoodLine(centerX, floorY - TreeHeight + 1, centerX + 19, canopyCenterY - 1, 1);
            PlaceWoodLine(centerX + 1, floorY - TreeHeight - 2, centerX + 11, canopyCenterY - 10, 1);
            PlaceWoodLine(centerX - 1, floorY - TreeHeight - 1, centerX - 9, canopyCenterY - 8, 1);

            PlaceCanopyChamber(centerX + 2, canopyCenterY + 3);
        }

        private static void PlaceCeilingRoots(int centerX, int floorY)
        {
            for (int i = 0; i < 7; i++)
            {
                int x = centerX + WorldGen.genRand.Next(-DomeHalfWidth + 16, DomeHalfWidth - 16);
                int y = FindDomeCeilingY(centerX, floorY, x);

                if (y <= 0)
                {
                    continue;
                }

                int length = WorldGen.genRand.Next(5, 13);

                for (int j = 0; j < length; j++)
                {
                    int sway = (int)(System.Math.Sin(j * 0.55f + i) * 1.5f);
                    PlaceBlock(x + sway, y + j, TileID.LivingWood);
                }
            }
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

                    if (normalized <= 1f && WorldGen.genRand.Next(100) < 76)
                    {
                        PlaceBlock(centerX + offsetX, centerY + offsetY, TileID.LeafBlock);
                    }
                }
            }
        }

        private static void PlaceTreeCanopy(int centerX, int centerY)
        {
            for (int offsetY = -25; offsetY <= 18; offsetY++)
            {
                float progress = (offsetY + 25) / 43f;
                float rowWidth = 7f + (float)System.Math.Sin(progress * System.Math.PI) * 27f;

                if (progress < 0.22f)
                {
                    rowWidth *= 0.70f + progress * 1.35f;
                }

                if (progress > 0.70f)
                {
                    rowWidth *= 1f - (progress - 0.70f) * 1.25f;
                }

                int rowCenterX = centerX + (int)(System.Math.Sin(progress * System.Math.PI * 1.15f) * 5f) - 2;

                for (int offsetX = -34; offsetX <= 34; offsetX++)
                {
                    float normalized = System.Math.Abs(offsetX - (rowCenterX - centerX)) / rowWidth;
                    float edgeNoise = GetCanopyNoise(offsetX, offsetY) * 0.16f;

                    if (normalized <= 1f + edgeNoise)
                    {
                        PlaceBlock(centerX + offsetX, centerY + offsetY, TileID.LeafBlock);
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

        private static void PlaceCanopyChamber(int centerX, int centerY)
        {
            int roomHalfWidth = 15;
            int roomHalfHeight = 6;
            int floorY = centerY + roomHalfHeight;

            for (int offsetX = -roomHalfWidth; offsetX <= roomHalfWidth; offsetX++)
            {
                for (int offsetY = -roomHalfHeight; offsetY <= roomHalfHeight; offsetY++)
                {
                    float normalized =
                        (offsetX * offsetX) / (float)(roomHalfWidth * roomHalfWidth)
                        + (offsetY * offsetY) / (float)(roomHalfHeight * roomHalfHeight);

                    if (normalized > 1.08f)
                    {
                        continue;
                    }

                    int x = centerX + offsetX;
                    int y = centerY + offsetY;

                    WorldGen.KillTile(x, y, noItem: true);
                    WorldGen.KillWall(x, y);
                    WorldGen.PlaceWall(x, y, WallID.LivingLeaf);
                }
            }

            for (int x = centerX - roomHalfWidth + 2; x <= centerX + roomHalfWidth - 2; x++)
            {
                PlaceBlock(x, floorY, TileID.LivingWood);
            }

            PlaceCanopySanctuary(centerX, floorY);
            PlaceCanopyChest(centerX - 10, floorY);
        }

        private static void PlaceCanopySanctuary(int centerX, int floorY)
        {
            // A moldura de madeira transforma a camara em um pequeno santuario,
            // em vez de parecer apenas uma sala vazia dentro da copa.
            for (int x = centerX - 8; x <= centerX + 8; x++)
            {
                PlaceBlock(x, floorY - 10, TileID.LivingWood);
            }

            for (int y = floorY - 5; y <= floorY - 1; y++)
            {
                PlaceBlock(centerX - 7, y, TileID.LivingWood);
                PlaceBlock(centerX + 7, y, TileID.LivingWood);
            }

            PlaceWoodLine(centerX - 7, floorY - 5, centerX - 3, floorY - 8, 1);
            PlaceWoodLine(centerX + 7, floorY - 5, centerX + 3, floorY - 8, 1);
            PlaceLeafBlob(centerX - 8, floorY - 6, 3, 2);
            PlaceLeafBlob(centerX + 8, floorY - 6, 3, 2);
            PlaceLeafBlob(centerX, floorY - 11, 5, 2);

            for (int x = centerX - 5; x <= centerX - 3; x++)
            {
                PlaceBlock(x, floorY - 1, TileID.LivingWood);
            }

            for (int x = centerX + 3; x <= centerX + 5; x++)
            {
                PlaceBlock(x, floorY - 1, TileID.LivingWood);
            }

            PlaceBlock(centerX - 5, floorY - 2, TileID.LivingWood);
            PlaceBlock(centerX + 5, floorY - 2, TileID.LivingWood);
            PlaceBlock(centerX - 4, floorY - 3, TileID.LeafBlock);
            PlaceBlock(centerX + 4, floorY - 3, TileID.LeafBlock);

            for (int x = centerX - 1; x <= centerX; x++)
            {
                for (int y = floorY - 3; y <= floorY - 1; y++)
                {
                    WorldGen.KillTile(x, y, noItem: true);
                }
            }

            WorldGen.PlaceObject(
                centerX - 1,
                floorY - 1,
                ModContent.TileType<ForestGodTotemTile>(),
                mute: true
            );

            // Luzes simples de teste. Quando tivermos sprites proprios,
            // estes objetos podem virar velas runicas ou flores brilhantes.
            WorldGen.PlaceObject(centerX, floorY - 9, TileID.Chandeliers, mute: true);
            WorldGen.PlaceTile(centerX - 6, floorY - 1, TileID.Torches, mute: true, forced: true);
            WorldGen.PlaceTile(centerX + 6, floorY - 1, TileID.Torches, mute: true, forced: true);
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

        private static void PlaceSmallDecorations(int centerX, int floorY)
        {
            int pondCenterX = centerX + DomeHalfWidth / 2 - 10;

            for (int i = 0; i < 24; i++)
            {
                int x = centerX + WorldGen.genRand.Next(-DomeHalfWidth + 8, DomeHalfWidth - 8);

                if (System.Math.Abs(x - pondCenterX) < 15)
                {
                    continue;
                }

                int y = FindFloorY(centerX, floorY, x);

                if (y > 0)
                {
                    WorldGen.PlaceTile(x, y - 1, TileID.Plants, mute: true);
                }
            }

            WorldGen.PlaceTile(centerX - 5, floorY - 1, TileID.Torches, mute: true, forced: true);
            WorldGen.PlaceTile(centerX + 5, floorY - 1, TileID.Torches, mute: true, forced: true);
        }

        private static int FindFloorY(int centerX, int floorY, int worldX)
        {
            for (int y = floorY - 6; y <= floorY + 8; y++)
            {
                Tile tile = Framing.GetTileSafely(worldX, y);

                if (tile.HasTile && tile.TileType == TileID.Grass)
                {
                    return y;
                }
            }

            return -1;
        }

        private static int FindDomeCeilingY(int centerX, int floorY, int worldX)
        {
            int offsetX = worldX - centerX;

            for (int offsetY = -DomeHeight; offsetY <= -10; offsetY++)
            {
                if (IsInsideDome(offsetX, offsetY, 0.02f))
                {
                    return floorY + offsetY;
                }
            }

            return -1;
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

        private static void PlaceWoodLine(int startX, int startY, int endX, int endY, int thickness)
        {
            int steps = System.Math.Max(System.Math.Abs(endX - startX), System.Math.Abs(endY - startY));

            if (steps <= 0)
            {
                return;
            }

            for (int i = 0; i <= steps; i++)
            {
                float progress = i / (float)steps;
                int x = startX + (int)((endX - startX) * progress);
                int y = startY + (int)((endY - startY) * progress);

                PlaceWoodBlob(x, y, thickness, System.Math.Max(1, thickness / 2));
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

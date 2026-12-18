using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Systems
{
    // Constroi o domo da Clareira Viva no subterraneo.
    // Tudo fica neste arquivo para ser simples de ler e de manter.
    public class UndergroundLivingGroveDomeSystem : ModSystem
    {
        private const int DomeHalfWidth = 74;
        private const int DomeHeight = 74;
        private const int TreeHeight = 40;
        private const int TreeRoomHeight = 10;
        private const int TreeRoomHalfWidth = 10;
        private const int StructureAvoidanceTiles = 60;
        private const int DungeonAvoidanceTiles = 180;
        private const int NormalChestStyle = 0;

        public override void PostWorldGen()
        {
            if (TryPlaceDomeInNewWorld(out Point placedAt))
            {
                Mod.Logger.Info(
                    $"Underground Living Grove Dome placed at tile X:{placedAt.X} Y:{placedAt.Y}."
                );
            }
            else
            {
                Mod.Logger.Warn(
                    "Underground Living Grove Dome could not find a free underground place."
                );
            }
        }

        // Usado pelo comando /grovedome.
        public static bool TryPlaceDomeNear(
            int centerX,
            int preferredY,
            int searchRadiusTiles,
            out Point placedAt
        )
        {
            placedAt = Point.Zero;

            for (int radius = 0; radius <= searchRadiusTiles; radius += 12)
            {
                if (radius == 0)
                {
                    if (TryPlaceDomeAtWorldgen(centerX, preferredY, out placedAt))
                    {
                        return true;
                    }

                    continue;
                }

                if (TryPlaceDomeAtWorldgen(centerX - radius, preferredY, out placedAt))
                {
                    return true;
                }

                if (TryPlaceDomeAtWorldgen(centerX + radius, preferredY, out placedAt))
                {
                    return true;
                }
            }

            return false;
        }

        // Usado pelo item de teste: constroi na hora, onde o jogador pediu.
        public static bool TrySummonDomeAt(int centerX, int floorY, out Point placedAt)
        {
            placedAt = Point.Zero;

            centerX = Clamp(
                centerX,
                DomeHalfWidth + 24,
                Main.maxTilesX - DomeHalfWidth - 24
            );
            floorY = Clamp(floorY, DomeHeight + 48, Main.maxTilesY - 90);

            if (!WorldGen.InWorld(centerX - DomeHalfWidth - 8, floorY - DomeHeight - 20, 30)
                || !WorldGen.InWorld(centerX + DomeHalfWidth + 8, floorY + 16, 30))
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

            int minX = DomeHalfWidth + StructureAvoidanceTiles + 20;
            int maxX = Main.maxTilesX - DomeHalfWidth - StructureAvoidanceTiles - 20;

            if (maxX <= minX)
            {
                return false;
            }

            int hardMinY = (int)Main.worldSurface + 70;
            int hardMaxY = Main.maxTilesY - DomeHeight - 90;

            if (hardMaxY <= hardMinY)
            {
                return false;
            }

            // Faixa preferida: meio do subterraneo.
            int preferredMinY = (int)((Main.worldSurface + Main.rockLayer) * 0.5f);
            int preferredMaxY = (int)Main.rockLayer + 140;

            if (preferredMinY < hardMinY)
            {
                preferredMinY = hardMinY;
            }

            if (preferredMaxY > hardMaxY)
            {
                preferredMaxY = hardMaxY;
            }

            if (preferredMaxY <= preferredMinY)
            {
                preferredMinY = hardMinY;
                preferredMaxY = hardMaxY;
            }

            if (TryRandomPlacements(minX, maxX, preferredMinY, preferredMaxY, 1500, out placedAt))
            {
                return true;
            }

            // Se nao achou na faixa preferida, tenta em qualquer ponto do subterraneo.
            return TryRandomPlacements(minX, maxX, hardMinY, hardMaxY, 1500, out placedAt);
        }

        private static bool TryRandomPlacements(
            int minX,
            int maxX,
            int minY,
            int maxY,
            int attempts,
            out Point placedAt
        )
        {
            placedAt = Point.Zero;

            for (int i = 0; i < attempts; i++)
            {
                int centerX = WorldGen.genRand.Next(minX, maxX);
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

        // ---------------------------------------------------------------
        // Escolha do lugar
        // ---------------------------------------------------------------

        private static bool CanPlaceDomeAt(int centerX, int floorY)
        {
            int left = centerX - DomeHalfWidth - 8;
            int right = centerX + DomeHalfWidth + 8;
            int top = floorY - DomeHeight - 18;
            int bottom = floorY + 14;

            if (!WorldGen.InWorld(left, top, 30) || !WorldGen.InWorld(right, bottom, 30))
            {
                return false;
            }

            if (floorY < Main.worldSurface + 50 || floorY > Main.maxTilesY - 100)
            {
                return false;
            }

            if (IsTooCloseToDungeon(centerX))
            {
                return false;
            }

            if (IsNearImportantStructure(centerX, floorY))
            {
                return false;
            }

            // Amostra o miolo do domo: precisa ser terra/pedra de caverna comum.
            int solidSamples = 0;
            int freeSamples = 0;
            int badSamples = 0;

            for (int x = centerX - DomeHalfWidth; x <= centerX + DomeHalfWidth; x += 6)
            {
                for (int y = floorY - DomeHeight; y <= floorY; y += 8)
                {
                    Tile tile = Framing.GetTileSafely(x, y);

                    if (!tile.HasTile)
                    {
                        freeSamples++;
                        continue;
                    }

                    if (IsImportantTile(tile.TileType) || !TileID.Sets.CanBeClearedDuringGeneration[tile.TileType])
                    {
                        badSamples++;
                    }
                    else if (Main.tileSolid[(ushort)tile.TileType])
                    {
                        solidSamples++;
                    }
                }
            }

            return badSamples == 0 && solidSamples >= 20 && freeSamples >= 20;
        }

        private static bool IsTooCloseToDungeon(int centerX)
        {
            return Main.dungeonX > 0
                && System.Math.Abs(centerX - Main.dungeonX) < DomeHalfWidth + DungeonAvoidanceTiles;
        }

        private static bool IsNearImportantStructure(int centerX, int floorY)
        {
            int left = centerX - DomeHalfWidth - StructureAvoidanceTiles;
            int right = centerX + DomeHalfWidth + StructureAvoidanceTiles;
            int top = floorY - DomeHeight - StructureAvoidanceTiles;
            int bottom = floorY + 40;

            if (!WorldGen.InWorld(left, top, 30) || !WorldGen.InWorld(right, bottom, 30))
            {
                return true;
            }

            for (int x = left; x <= right; x += 8)
            {
                for (int y = top; y <= bottom; y += 8)
                {
                    Tile tile = Framing.GetTileSafely(x, y);

                    if (tile.LiquidAmount > 0 && tile.LiquidType == LiquidID.Shimmer)
                    {
                        return true;
                    }

                    if (tile.WallType > 0 && IsImportantWall(tile.WallType))
                    {
                        return true;
                    }

                    if (tile.HasTile && IsImportantTile(tile.TileType))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // Coisas que o domo nao pode cobrir: Shimmer, corrupcao, crimson,
        // dungeon, templo, arvores vivas e baus/estruturas com loot.
        private static bool IsImportantTile(ushort tileType)
        {
            if (Main.tileDungeon[tileType])
            {
                return true;
            }

            return tileType == TileID.ShimmerBlock
                || tileType == TileID.ShimmerBrick
                || tileType == TileID.Ebonstone
                || tileType == TileID.Crimstone
                || tileType == TileID.CorruptGrass
                || tileType == TileID.CorruptThorns
                || tileType == TileID.CorruptVines
                || tileType == TileID.CrimsonGrass
                || tileType == TileID.CrimsonThorns
                || tileType == TileID.CrimsonVines
                || tileType == TileID.CorruptJungleGrass
                || tileType == TileID.CrimsonJungleGrass
                || tileType == TileID.LihzahrdBrick
                || tileType == TileID.Containers
                || tileType == TileID.Containers2
                || tileType == TileID.LivingWood
                || tileType == TileID.LeafBlock
                || tileType == TileID.LivingMahogany;
        }

        private static bool IsImportantWall(ushort wallType)
        {
            if (wallType == WallID.ShimmerBlockWall
                || wallType == WallID.ShimmerBrickWall
                || wallType == WallID.LihzahrdBrick
                || wallType == WallID.LihzahrdBrickUnsafe
                || wallType == WallID.CorruptionUnsafe1
                || wallType == WallID.CorruptionUnsafe2
                || wallType == WallID.CorruptionUnsafe3
                || wallType == WallID.CorruptionUnsafe4
                || wallType == WallID.CrimsonUnsafe1
                || wallType == WallID.CrimsonUnsafe2
                || wallType == WallID.CrimsonUnsafe3
                || wallType == WallID.CrimsonUnsafe4
                || wallType == WallID.CorruptHardenedSand
                || wallType == WallID.CrimsonHardenedSand
                || wallType == WallID.CorruptSandstone
                || wallType == WallID.CrimsonSandstone)
            {
                return true;
            }

            return IsDungeonWall(wallType)
                || wallType == WallID.EbonstoneUnsafe
                || wallType == WallID.CrimstoneUnsafe
                || wallType == WallID.CorruptGrassUnsafe
                || wallType == WallID.CrimsonGrassUnsafe;
        }

        private static bool IsDungeonWall(ushort wallType)
        {
            return wallType == WallID.BlueDungeonUnsafe
                || wallType == WallID.BlueDungeonTileUnsafe
                || wallType == WallID.BlueDungeonSlabUnsafe
                || wallType == WallID.GreenDungeonUnsafe
                || wallType == WallID.GreenDungeonTileUnsafe
                || wallType == WallID.GreenDungeonSlabUnsafe
                || wallType == WallID.PinkDungeonUnsafe
                || wallType == WallID.PinkDungeonTileUnsafe
                || wallType == WallID.PinkDungeonSlabUnsafe;
        }

        // ---------------------------------------------------------------
        // Construcao do domo
        // ---------------------------------------------------------------

        private static void PlaceDome(int centerX, int floorY)
        {
            ClearDomeArea(centerX, floorY);
            PlaceDomeShell(centerX, floorY);
            PlaceInteriorWalls(centerX, floorY);
            PlaceFloor(centerX, floorY);
            PlaceTree(centerX, floorY);

            List<int> pondCenters = PlacePonds(centerX, floorY);

            if (pondCenters.Count > 0)
            {
                PlaceBenchBesidePond(centerX, floorY, pondCenters[0]);
            }

            PlaceSunflowers(centerX, floorY);
            PlaceSaplings(centerX, floorY);
            PlaceVines(centerX, floorY);
            PlaceCobwebs(centerX, floorY);
            PlacePlants(centerX, floorY);

            VirelithWorldSystem.SetLivingGroveDome(centerX, floorY);
        }

        private static void ClearDomeArea(int centerX, int floorY)
        {
            for (int offsetX = -DomeHalfWidth - 4; offsetX <= DomeHalfWidth + 4; offsetX++)
            {
                for (int offsetY = -DomeHeight - 6; offsetY <= 8; offsetY++)
                {
                    if (GetDomeValue(offsetX, offsetY) > 1.06f)
                    {
                        continue;
                    }

                    int worldX = centerX + offsetX;
                    int worldY = floorY + offsetY;

                    if (!WorldGen.InWorld(worldX, worldY, 10))
                    {
                        continue;
                    }

                    WorldGen.KillTile(worldX, worldY, noItem: true);
                    WorldGen.KillWall(worldX, worldY);
                    WorldGen.KillWire(worldX, worldY);

                    Tile tile = Framing.GetTileSafely(worldX, worldY);
                    ClearTileMechanics(tile);
                    tile.LiquidAmount = 0;
                    tile.LiquidType = LiquidID.Water;
                }
            }
        }

        private static void PlaceDomeShell(int centerX, int floorY)
        {
            for (int offsetX = -DomeHalfWidth - 4; offsetX <= DomeHalfWidth + 4; offsetX++)
            {
                for (int offsetY = -DomeHeight - 6; offsetY <= 0; offsetY++)
                {
                    float value = GetDomeValue(offsetX, offsetY);

                    if (value < 0.90f || value > 1.06f)
                    {
                        continue;
                    }

                    int tileType = offsetY >= -12 ? TileID.Grass : TileID.Dirt;
                    SetBlock(centerX + offsetX, floorY + offsetY, tileType);
                }
            }
        }

        private static void PlaceInteriorWalls(int centerX, int floorY)
        {
            for (int offsetX = -DomeHalfWidth - 2; offsetX <= DomeHalfWidth + 2; offsetX++)
            {
                for (int offsetY = -DomeHeight; offsetY <= 0; offsetY++)
                {
                    if (GetDomeValue(offsetX, offsetY) > 0.90f)
                    {
                        continue;
                    }

                    int worldX = centerX + offsetX;
                    int worldY = floorY + offsetY;

                    if (!WorldGen.InWorld(worldX, worldY, 10))
                    {
                        continue;
                    }

                    WorldGen.PlaceWall(worldX, worldY, WallID.LivingLeaf);
                }
            }
        }

        private static void PlaceFloor(int centerX, int floorY)
        {
            int halfWidth = DomeHalfWidth + 2;
            int topY = floorY + 1;

            for (int offsetX = -halfWidth; offsetX <= halfWidth; offsetX++)
            {
                int worldX = centerX + offsetX;

                SetBlock(worldX, topY, TileID.Grass);

                for (int y = topY + 1; y <= floorY + 8; y++)
                {
                    SetBlock(worldX, y, y <= topY + 4 ? TileID.Dirt : TileID.Stone);
                }
            }
        }

        private static void PlaceTree(int centerX, int floorY)
        {
            int roomFloorY = floorY - TreeHeight;
            int roomTopY = roomFloorY - TreeRoomHeight;
            float trunkLength = System.Math.Max(1, floorY - roomFloorY);

            // Tronco oco da base ate a sala.
            for (int y = roomFloorY; y <= floorY + 3; y++)
            {
                float progress = (y - roomFloorY) / trunkLength;

                int outerHalfWidth = 8 - (int)(progress * 2f);

                if (progress > 0.75f)
                {
                    outerHalfWidth += (int)((progress - 0.75f) * 18f);
                }

                int hollowHalfWidth = 4 - (int)(progress * 2f);

                if (hollowHalfWidth < 1)
                {
                    hollowHalfWidth = 1;
                }

                if (progress > 0.78f)
                {
                    hollowHalfWidth += (int)((progress - 0.78f) * 6f);
                }

                for (int offsetX = -outerHalfWidth; offsetX <= outerHalfWidth; offsetX++)
                {
                    int worldX = centerX + offsetX;
                    bool hollow = y <= floorY && System.Math.Abs(offsetX) <= hollowHalfWidth;

                    if (hollow)
                    {
                        WorldGen.KillTile(worldX, y, noItem: true);
                        WorldGen.KillWall(worldX, y);
                        WorldGen.PlaceWall(worldX, y, WallID.LivingWood);
                    }
                    else
                    {
                        SetBlock(worldX, y, TileID.LivingWood);
                    }
                }
            }

            // Sala no alto do tronco.
            for (int y = roomTopY; y <= roomFloorY; y++)
            {
                for (int offsetX = -TreeRoomHalfWidth; offsetX <= TreeRoomHalfWidth; offsetX++)
                {
                    int worldX = centerX + offsetX;
                    bool isBorder = y == roomTopY
                        || y == roomFloorY
                        || System.Math.Abs(offsetX) >= TreeRoomHalfWidth - 1;

                    if (isBorder)
                    {
                        SetBlock(worldX, y, TileID.LivingWood);
                    }
                    else
                    {
                        WorldGen.KillTile(worldX, y, noItem: true);
                        WorldGen.KillWall(worldX, y);
                        WorldGen.PlaceWall(worldX, y, WallID.LivingLeaf);
                    }
                }
            }

            // Moveis da sala: mesa, cadeira, vela e bau.
            int furnitureY = roomFloorY - 1;

            WorldGen.PlaceTile(centerX - 4, furnitureY, TileID.Tables, true, true);
            WorldGen.PlaceTile(centerX - 1, furnitureY, TileID.Candles, true, true);
            WorldGen.PlaceTile(centerX + 2, furnitureY, TileID.Chairs, true, true);

            int chestIndex = WorldGen.PlaceChest(
                centerX + 5,
                furnitureY,
                (ushort)TileID.Containers,
                false,
                NormalChestStyle
            );

            if (chestIndex >= 0 && chestIndex < Main.chest.Length)
            {
                Chest chest = Main.chest[chestIndex];

                if (chest != null)
                {
                    FillChestSlot(chest, 0, ItemID.Torch, 20);
                    FillChestSlot(chest, 1, ItemID.Wood, 50);
                    FillChestSlot(chest, 2, ItemID.Acorn, 5);
                }
            }
        }

        private static void FillChestSlot(Chest chest, int slot, int itemId, int stack)
        {
            chest.item[slot].SetDefaults(itemId);
            chest.item[slot].stack = stack;
        }

        private static List<int> PlacePonds(int centerX, int floorY)
        {
            List<int> pondCenters = new List<int>();
            bool leftPond = Main.rand.NextBool();
            bool twoPonds = Main.rand.Next(3) == 0;

            AddPond(centerX + (leftPond ? -46 : 46), floorY, pondCenters);

            if (twoPonds)
            {
                AddPond(centerX + (leftPond ? 46 : -46), floorY, pondCenters);
            }

            return pondCenters;
        }

        private static void AddPond(int pondCenterX, int floorY, List<int> pondCenters)
        {
            const int halfWidth = 6;
            const int depth = 4;
            int bottomY = floorY + 6;

            for (int offsetX = -halfWidth; offsetX <= halfWidth; offsetX++)
            {
                for (int offsetY = 0; offsetY <= depth; offsetY++)
                {
                    int worldX = pondCenterX + offsetX;
                    int worldY = bottomY - offsetY;

                    if (!WorldGen.InWorld(worldX, worldY, 10))
                    {
                        continue;
                    }

                    WorldGen.KillTile(worldX, worldY, noItem: true);
                    WorldGen.KillWall(worldX, worldY);
                    WorldGen.PlaceWall(worldX, worldY, WallID.LivingLeaf);

                    if (offsetY == 0)
                    {
                        WorldGen.PlaceTile(worldX, worldY, TileID.Grass, true, true);
                    }
                    else
                    {
                        WorldGen.PlaceLiquid(worldX, worldY, (byte)LiquidID.Water, byte.MaxValue);
                    }
                }
            }

            pondCenters.Add(pondCenterX);
        }

        private static void PlaceBenchBesidePond(int centerX, int floorY, int pondCenterX)
        {
            int side = pondCenterX >= centerX ? 1 : -1;
            int benchX = pondCenterX + side * 10;

            WorldGen.PlaceTile(benchX, floorY, TileID.Benches, true, true);
        }

        private static void PlaceSunflowers(int centerX, int floorY)
        {
            WorldGen.PlaceTile(centerX - 22, floorY, TileID.Sunflower, true, true);
            WorldGen.PlaceTile(centerX + 22, floorY, TileID.Sunflower, true, true);
        }

        private static void PlaceSaplings(int centerX, int floorY)
        {
            int[] candidateOffsets = { -36, -32, 32, 36 };
            int targetCount = Main.rand.Next(2, 5);
            int placed = 0;

            for (int i = 0; i < candidateOffsets.Length && placed < targetCount; i++)
            {
                int x = centerX + candidateOffsets[i];

                if (!IsFreeStandingSpot(x, floorY))
                {
                    continue;
                }

                WorldGen.PlaceTile(x, floorY, TileID.Saplings, true, true);

                if (Framing.GetTileSafely(x, floorY).HasTile)
                {
                    placed++;
                }
            }

            // Garante o minimo de 2 mudas.
            if (placed < 2)
            {
                for (int i = 0; i < candidateOffsets.Length && placed < 2; i++)
                {
                    int x = centerX + candidateOffsets[i];

                    if (IsFreeStandingSpot(x, floorY))
                    {
                        WorldGen.PlaceTile(x, floorY, TileID.Saplings, true, true);

                        if (Framing.GetTileSafely(x, floorY).HasTile)
                        {
                            placed++;
                        }
                    }
                }
            }
        }

        private static void PlaceVines(int centerX, int floorY)
        {
            int placed = 0;

            for (int attempt = 0; attempt < 40 && placed < 6; attempt++)
            {
                int offsetX = Main.rand.Next(-DomeHalfWidth + 10, DomeHalfWidth - 9);

                if (System.Math.Abs(offsetX) <= TreeRoomHalfWidth + 2)
                {
                    continue;
                }

                float normalizedX = offsetX / (float)DomeHalfWidth;
                float inside = 1f - normalizedX * normalizedX;

                if (inside <= 0f)
                {
                    continue;
                }

                int topY = floorY - (int)(System.Math.Sqrt(inside) * DomeHeight) + 1;

                if (!IsFreeSpot(centerX + offsetX, topY)
                    || !WorldGen.SolidTile(centerX + offsetX, topY - 1))
                {
                    continue;
                }

                WorldGen.PlaceTile(centerX + offsetX, topY, TileID.Vines, true, true);
                placed++;
            }
        }

        private static void PlaceCobwebs(int centerX, int floorY)
        {
            int placed = 0;

            for (int attempt = 0; attempt < 60 && placed < 8; attempt++)
            {
                int offsetX = Main.rand.Next(-DomeHalfWidth + 10, DomeHalfWidth - 9);
                int offsetY = Main.rand.Next(-DomeHeight + 14, -8);

                if (IsReservedForTree(centerX, floorY, centerX + offsetX, floorY + offsetY))
                {
                    continue;
                }

                if (!IsFreeSpot(centerX + offsetX, floorY + offsetY))
                {
                    continue;
                }

                WorldGen.PlaceTile(centerX + offsetX, floorY + offsetY, TileID.Cobweb, true, true);
                placed++;
            }
        }

        private static void PlacePlants(int centerX, int floorY)
        {
            int placed = 0;

            for (int attempt = 0; attempt < 60 && placed < 14; attempt++)
            {
                int offsetX = Main.rand.Next(-DomeHalfWidth + 4, DomeHalfWidth - 3);

                if (System.Math.Abs(offsetX) <= TreeRoomHalfWidth + 2)
                {
                    continue;
                }

                int worldX = centerX + offsetX;

                if (!IsFreeStandingSpot(worldX, floorY))
                {
                    continue;
                }

                int tileType = Main.rand.NextBool() ? TileID.Plants : TileID.Plants2;
                WorldGen.PlaceTile(worldX, floorY, tileType, true, true);

                if (Framing.GetTileSafely(worldX, floorY).HasTile)
                {
                    placed++;
                }
            }
        }

        // ---------------------------------------------------------------
        // Ajudantes
        // ---------------------------------------------------------------

        private static bool IsReservedForTree(int centerX, int floorY, int worldX, int worldY)
        {
            int minX = centerX - TreeRoomHalfWidth - 3;
            int maxX = centerX + TreeRoomHalfWidth + 3;
            int minY = floorY - TreeHeight - TreeRoomHeight - 3;

            return worldX >= minX && worldX <= maxX && worldY >= minY && worldY <= floorY;
        }

        private static bool IsFreeSpot(int worldX, int worldY)
        {
            if (!WorldGen.InWorld(worldX, worldY, 10))
            {
                return false;
            }

            return !Framing.GetTileSafely(worldX, worldY).HasTile;
        }

        // Precisa de ar no tile e chao de grama logo abaixo.
        private static bool IsFreeStandingSpot(int worldX, int floorY)
        {
            if (!IsFreeSpot(worldX, floorY))
            {
                return false;
            }

            if (!IsFreeSpot(worldX, floorY - 1))
            {
                return false;
            }

            return Framing.GetTileSafely(worldX, floorY + 1).TileType == TileID.Grass;
        }

        private static float GetDomeValue(int offsetX, int offsetY)
        {
            float normalizedX = offsetX / (float)DomeHalfWidth;
            float normalizedY = offsetY / (float)DomeHeight;
            return normalizedX * normalizedX + normalizedY * normalizedY;
        }

        private static void SetBlock(int x, int y, int tileType)
        {
            if (!WorldGen.InWorld(x, y, 10))
            {
                return;
            }

            WorldGen.KillTile(x, y, noItem: true);
            WorldGen.KillWall(x, y);
            WorldGen.PlaceTile(x, y, (ushort)tileType, true, true);
        }

        private static void ClearTileMechanics(Tile tile)
        {
            if (tile == null)
            {
                return;
            }

            tile.RedWire = false;
            tile.BlueWire = false;
            tile.GreenWire = false;
            tile.YellowWire = false;
            tile.HasActuator = false;
            tile.IsActuated = false;
            tile.LiquidAmount = 0;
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
    }
}

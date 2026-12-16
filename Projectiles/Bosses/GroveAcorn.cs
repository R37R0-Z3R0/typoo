using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Systems;

namespace Pelolelo.Projectiles.Bosses
{
    public class GroveAcorn : ModProjectile
    {
        // Chance de a bolota virar muda quando bate no chao.
        private const int PlantingChancePercent = 20;

        public override string Texture =>
            "Terraria/Images/Item_" + ItemID.Acorn;

        public override void SetDefaults()
        {
            // Hitbox e escala maiores para a bolota ser bem visivel.
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.scale = 1.3f;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = false;
        }

        public override void AI()
        {
            Projectile.rotation += Projectile.velocity.X * 0.06f;
            Projectile.velocity.Y = MathHelper.Clamp(Projectile.velocity.Y + 0.18f, -16f, 12f);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            TryPlantAcorn();

            // true = o projetil some ao bater no chao.
            return true;
        }

        private void TryPlantAcorn()
        {
            // So o servidor (ou single player) mexe no mundo.
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            if (Main.rand.Next(100) >= PlantingChancePercent)
            {
                return;
            }

            int tileX = (int)(Projectile.Center.X / 16f);
            int startTileY = (int)(Projectile.Center.Y / 16f);

            for (int offset = 0; offset <= 4; offset++)
            {
                int groundY = startTileY + offset;

                if (!WorldGen.InWorld(tileX, groundY) || !WorldGen.SolidTile(tileX, groundY))
                {
                    continue;
                }

                int saplingBaseY = groundY - 1;

                if (!WorldGen.InWorld(tileX, saplingBaseY - 1))
                {
                    return;
                }

                // A muda ocupa dois tiles: base e topo.
                if (Main.tile[tileX, saplingBaseY].HasTile
                    || Main.tile[tileX, saplingBaseY - 1].HasTile)
                {
                    return;
                }

                // PlaceTile so aceita terra de plantio (grama, terra, etc.).
                WorldGen.PlaceTile(
                    tileX,
                    saplingBaseY,
                    TileID.Saplings,
                    mute: false,
                    forced: true
                );

                if (Main.tile[tileX, saplingBaseY].HasTile
                    && Main.tile[tileX, saplingBaseY].TileType == TileID.Saplings)
                {
                    // Se caiu abaixo da superficie, a muda cresce pelo nosso sistema.
                    if (saplingBaseY > Main.worldSurface)
                    {
                        UndergroundAcornGrowthSystem.TrackSapling(tileX, saplingBaseY);
                    }

                    // No multiplayer, avisa os clientes que a muda nasceu.
                    if (Main.netMode == NetmodeID.Server)
                    {
                        NetMessage.SendTileSquare(
                            -1,
                            tileX,
                            saplingBaseY - 1,
                            1,
                            3
                        );
                    }

                    Dust.NewDust(
                        new Vector2(tileX * 16f, groundY * 16f - 8f),
                        16,
                        8,
                        DustID.Grass
                    );
                }

                return;
            }
        }
    }
}

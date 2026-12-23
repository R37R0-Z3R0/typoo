using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Geometria Instavel do Dunewarden. Controla os 3 pontos no chao e no ar
    // e a descarga que atravessa as linhas do triangulo depois do aviso.
    // ai[0] = indice do boss (dono do dano).
    public class GeoTriangle : ModProjectile
    {
        private const int WarnTicks = 46;
        private const int ShockTicks = 16;
        private const float Radius = 190f;

        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.DD2OgreStomp;

        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = WarnTicks + ShockTicks + 8;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            Projectile.damage = 0;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }

        public override void AI()
        {
            Projectile.localAI[0] += 1f;
            int tick = (int)Projectile.localAI[0];

            Vector2 a = GroundNode(-Radius);
            Vector2 b = GroundNode(Radius);
            Vector2 c = new Vector2(Projectile.Center.X, Projectile.Center.Y - Radius * 1.05f);

            if (tick == 1)
            {
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Vector2[] nodes = new[] { a, b, c };

                    for (int i = 0; i < nodes.Length; i++)
                    {
                        Projectile.NewProjectile(
                            Projectile.GetSource_FromAI(),
                            nodes[i],
                            Vector2.Zero,
                            ModContent.ProjectileType<GeoNode>(),
                            0,
                            0f);
                    }
                }
            }

            if (tick <= WarnTicks)
            {
                if (tick % 4 == 0)
                {
                    SpawnLineDust(a, b, false);
                    SpawnLineDust(b, c, false);
                    SpawnLineDust(c, a, false);
                }

                return;
            }

            if (tick <= WarnTicks + ShockTicks)
            {
                SpawnLineDust(a, b, true);
                SpawnLineDust(b, c, true);
                SpawnLineDust(c, a, true);

                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    return;
                }

                for (int p = 0; p < Main.maxPlayers; p++)
                {
                    Player player = Main.player[p];

                    if (!player.active || player.dead || player.immune)
                    {
                        continue;
                    }

                    float dist = Math.Min(
                        SegmentDistance(player.Center, a, b),
                        Math.Min(SegmentDistance(player.Center, b, c), SegmentDistance(player.Center, c, a)));

                    if (dist < 22f)
                    {
                        int dir = player.Center.X >= Projectile.Center.X ? 1 : -1;
                        player.Hurt(PlayerDeathReason.ByNPC((int)Projectile.ai[0]), 22, dir);
                    }
                }
            }
        }

        private Vector2 GroundNode(float offsetX)
        {
            float x = Projectile.Center.X + offsetX;
            float groundY = FindGroundY(x, Projectile.Center.Y);
            return new Vector2(x, groundY > 0f ? groundY - 12f : Projectile.Center.Y);
        }

        private float FindGroundY(float x, float nearY)
        {
            int tileX = (int)(x / 16f);

            if (tileX < 20 || tileX > Main.maxTilesX - 21)
            {
                return -1f;
            }

            int centerTileY = (int)(nearY / 16f);

            for (int dy = -6; dy <= 18; dy++)
            {
                int tileY = centerTileY + dy;

                if (tileY < 20 || tileY > Main.maxTilesY - 30)
                {
                    continue;
                }

                if (WorldGen.SolidTile(tileX, tileY)
                    && !WorldGen.SolidTile(tileX, tileY - 1)
                    && !WorldGen.SolidTile(tileX, tileY - 2)
                    && !WorldGen.SolidTile(tileX, tileY - 3))
                {
                    return tileY * 16f;
                }
            }

            return -1f;
        }

        private void SpawnLineDust(Vector2 from, Vector2 to, bool strong)
        {
            int count = strong ? 3 : 1;

            for (int i = 0; i < count; i++)
            {
                float t = (float)Main.rand.NextDouble();
                Vector2 pos = Vector2.Lerp(from, to, t);
                Dust dust = Dust.NewDustDirect(pos, 4, 4, DustID.Torch, 0f, 0f, 110, default, strong ? 1.5f : 0.9f);
                dust.velocity *= 0.2f;
                dust.noGravity = true;
            }
        }

        private static float SegmentDistance(Vector2 point, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float lengthSq = ab.LengthSquared();

            if (lengthSq < 0.01f)
            {
                return Vector2.Distance(point, a);
            }

            float t = MathHelper.Clamp(Vector2.Dot(point - a, ab) / lengthSq, 0f, 1f);
            return Vector2.Distance(point, a + ab * t);
        }
    }
}

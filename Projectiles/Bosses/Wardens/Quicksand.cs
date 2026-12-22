using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Areia movedica do Dunewarden. Fica no chao, deixa o jogador lento e o
    // puxa para baixo. Nao causa dano: so atrapalha a movimentacao.
    public class Quicksand : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.SporeCloud;

        public override void SetDefaults()
        {
            Projectile.width = 108;
            Projectile.height = 34;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 200;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.ai[0] += 1f;
            Projectile.alpha = (int)MathHelper.Lerp(170f, 255f, MathHelper.Clamp(Projectile.timeLeft / 40f, 0f, 1f));
            Projectile.rotation = 0f;

            if (Main.rand.NextBool(2))
            {
                Vector2 pos = new Vector2(
                    Projectile.Center.X + Main.rand.NextFloat(-Projectile.width * 0.5f, Projectile.width * 0.5f),
                    Projectile.Center.Y + Main.rand.NextFloat(-10f, 10f)
                );
                Dust dust = Dust.NewDustDirect(pos, 4, 4, DustID.Sand, 0f, -1.2f, 100, default, 1.2f);
                dust.noGravity = true;
            }

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];

                if (!player.active || player.dead)
                {
                    continue;
                }

                bool inX = Math.Abs(player.Center.X - Projectile.Center.X) < Projectile.width * 0.5f;
                bool inY = Math.Abs(player.Bottom.Y - 8f - Projectile.Center.Y) < 70f;

                if (inX && inY)
                {
                    player.AddBuff(BuffID.Slow, 20);

                    if (player.velocity.Y < 2.6f)
                    {
                        player.velocity.Y += 0.28f;
                    }
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 12; i++)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Sand,
                    Main.rand.NextFloat(-2f, 2f),
                    Main.rand.NextFloat(-2f, 0f)
                );
            }
        }
    }
}

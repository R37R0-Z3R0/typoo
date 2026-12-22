using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Pilar de pedra do Stonewarden. Avisa com poeira, sobe e machuca.
    public class RockPillar : ModProjectile
    {
        private const int WarnTicks = 20;
        private const int StayTicks = 45;

        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.SpikyBall;

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 52;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Projectile.localAI[1] = Projectile.damage;
            }

            if (Projectile.ai[0] > 0f)
            {
                Projectile.ai[0] -= 1f;
                Projectile.damage = 0;
                Projectile.alpha = 255;
                return;
            }

            Projectile.ai[1] += 1f;

            if (Projectile.ai[1] <= WarnTicks)
            {
                Projectile.damage = 0;
                Projectile.alpha = 255;

                if (Projectile.ai[1] % 4f == 0f)
                {
                    Dust dust = Dust.NewDustDirect(
                        new Vector2(Projectile.Center.X - 10f, Projectile.position.Y + Projectile.height - 8f),
                        20,
                        8,
                        DustID.Dirt,
                        0f,
                        -1.2f,
                        100,
                        default,
                        1.3f
                    );
                    dust.noGravity = true;
                }

                return;
            }

            Projectile.damage = (int)Projectile.localAI[1];
            Projectile.alpha = 0;
            Projectile.localAI[2] += 1f;

            if (Projectile.localAI[2] >= StayTicks)
            {
                Projectile.Kill();
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Dirt,
                    Main.rand.NextFloat(-2.5f, 2.5f),
                    Main.rand.NextFloat(-3f, 0f)
                );
            }
        }
    }
}

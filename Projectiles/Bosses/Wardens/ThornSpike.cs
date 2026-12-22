using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Espinho do Thornwarden. Primeiro avisa (poeira), depois sobe e machuca.
    public class ThornSpike : ModProjectile
    {
        private const int WarnTicks = 24;
        private const int RiseTicks = 100;

        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.JungleSpike;

        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 44;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = WarnTicks + RiseTicks + 10;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Projectile.ai[1] = Projectile.damage; // guarda o dano real
            }

            Projectile.ai[0] += 1f;

            if (Projectile.ai[0] <= WarnTicks)
            {
                Projectile.damage = 0;
                Projectile.alpha = 255;

                if (Projectile.ai[0] % 4f == 0f)
                {
                    Dust dust = Dust.NewDustDirect(
                        Projectile.position,
                        Projectile.width,
                        Projectile.height,
                        DustID.Grass,
                        0f,
                        -1.5f,
                        100,
                        default,
                        1.3f
                    );
                    dust.noGravity = true;
                }

                return;
            }

            Projectile.damage = (int)Projectile.ai[1];
            Projectile.alpha = 0;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 6; i++)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Grass,
                    Main.rand.NextFloat(-2f, 2f),
                    Main.rand.NextFloat(-2f, 0f)
                );
            }
        }
    }
}

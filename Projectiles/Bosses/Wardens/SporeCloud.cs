using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Nuvem de esporos do Thornwarden. Avisa, aparece e deixa o jogador lento.
    public class SporeCloud : ModProjectile
    {
        private const int WarnTicks = 20;

        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.SporeCloud;

        public override void SetDefaults()
        {
            Projectile.width = 84;
            Projectile.height = 64;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 220;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.ai[0] += 1f;
            Projectile.rotation = 0f;

            if (Projectile.ai[0] <= WarnTicks)
            {
                Projectile.hostile = false;
                Projectile.alpha = 220;

                if (Projectile.ai[0] % 3f == 0f)
                {
                    Dust dust = Dust.NewDustDirect(
                        Projectile.position,
                        Projectile.width,
                        Projectile.height,
                        DustID.Grass,
                        0f,
                        -1f,
                        120,
                        default,
                        1.3f
                    );
                    dust.noGravity = true;
                }

                return;
            }

            Projectile.hostile = true;
            Projectile.alpha = 90;

            if (Projectile.timeLeft % 4 == 0)
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Grass,
                    Main.rand.NextFloat(-0.8f, 0.8f),
                    Main.rand.NextFloat(-1.5f, 0f),
                    120,
                    default,
                    1.2f
                );
                dust.noGravity = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Slow, 150);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 14; i++)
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

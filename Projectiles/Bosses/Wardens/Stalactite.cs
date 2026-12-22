using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Estalactite do Stonewarden. Espera (ai[0]), avisa com poeira e cai.
    public class Stalactite : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.BoulderStaffOfEarth;

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 32;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            if (Projectile.ai[0] > 0f)
            {
                Projectile.ai[0] -= 1f;
                Projectile.velocity = Vector2.Zero;

                if (Projectile.ai[0] % 5f == 0f)
                {
                    Dust dust = Dust.NewDustDirect(
                        new Vector2(Projectile.Center.X - 6f, Projectile.position.Y + Projectile.height),
                        12,
                        6,
                        DustID.Dirt,
                        0f,
                        -0.5f,
                        100,
                        default,
                        1.2f
                    );
                    dust.noGravity = true;
                }

                return;
            }

            Projectile.velocity.Y += 0.35f;

            if (Projectile.velocity.Y > 16f)
            {
                Projectile.velocity.Y = 16f;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            return true;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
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

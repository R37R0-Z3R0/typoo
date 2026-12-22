using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Bola de areia do Dunewarden. Voa em arco e quica no chao e nas paredes.
    // Some depois de 5 quiques.
    public class SandBoulder : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.SandBallFalling;

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 360;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.32f;

            if (Projectile.velocity.Y > 14f)
            {
                Projectile.velocity.Y = 14f;
            }

            Projectile.rotation += Projectile.velocity.X * 0.06f;

            if (Main.rand.NextBool(4))
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Sand,
                    0f,
                    0f,
                    120,
                    default,
                    1.1f
                );
                dust.noGravity = true;
                dust.velocity *= 0.4f;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.ai[0] += 1f;

            if (Projectile.ai[0] >= 5f)
            {
                return true;
            }

            if (Projectile.velocity.X != oldVelocity.X)
            {
                Projectile.velocity.X = -oldVelocity.X * 0.85f;
            }

            if (Projectile.velocity.Y != oldVelocity.Y)
            {
                Projectile.velocity.Y = -oldVelocity.Y * 0.72f;

                // Quique minimo para a bola nunca parar no chao.
                if (Projectile.velocity.Y > -4f)
                {
                    Projectile.velocity.Y = -4f;
                }
            }

            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);

            for (int i = 0; i < 8; i++)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Sand,
                    Main.rand.NextFloat(-2.5f, 2.5f),
                    Main.rand.NextFloat(-2.5f, 0.5f)
                );
            }

            return false;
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
                    Main.rand.NextFloat(-2.5f, 2.5f),
                    Main.rand.NextFloat(-3f, 0.5f)
                );
            }
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Onda de choque do Stonewarden. Corre rente ao chao, passa por paredes e
    // derruba quem esta no caminho.
    public class GroundShockwave : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.DD2OgreStomp;

        public override void SetDefaults()
        {
            Projectile.width = 44;
            Projectile.height = 40;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 95;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 6f;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.velocity.Y = 0f;

            if (Main.rand.NextBool(2))
            {
                Vector2 pos = Projectile.Center + new Vector2(
                    Main.rand.NextFloat(-Projectile.width * 0.5f, Projectile.width * 0.5f),
                    Main.rand.NextFloat(-6f, 14f)
                );
                Dust dust = Dust.NewDustDirect(pos, 4, 4, DustID.Smoke, 0f, -1.5f, 100, default, 1.3f);
                dust.noGravity = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.velocity.Y -= 4.5f;
            target.velocity.X += System.Math.Sign(Projectile.velocity.X) * 5f;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Smoke,
                    Main.rand.NextFloat(-2f, 2f),
                    Main.rand.NextFloat(-2f, 0f)
                );
            }
        }
    }
}

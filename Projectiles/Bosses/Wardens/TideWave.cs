using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Mini tsunami do Tidewarden. Corre rente ao chao, passa por paredes e
    // empurra o jogador para longe.
    public class TideWave : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.WaterStream;

        public override void SetDefaults()
        {
            Projectile.width = 56;
            Projectile.height = 60;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 110;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 10f;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.velocity.Y = 0f;

            if (Projectile.timeLeft % 3 == 0)
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Smoke,
                    Main.rand.NextFloat(-1f, 1f),
                    Main.rand.NextFloat(-2.5f, 0f),
                    100,
                    default,
                    1.4f
                );
                dust.noGravity = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            // Empurra o jogador na direcao da onda.
            target.velocity.X = Math.Sign(Projectile.velocity.X) * 11f;
            target.velocity.Y = -4.5f;
        }
    }
}

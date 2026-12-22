using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Onda do Tidewarden. Corre rente ao chao e empurra o jogador.
    public class TideWave : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.WaterStream;

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 150;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 8f;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.velocity.Y = 0f;

            if (Projectile.timeLeft % 4 == 0)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Smoke,
                    Main.rand.NextFloat(-1f, 1f),
                    Main.rand.NextFloat(-2f, 0f)
                );
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            // Empurra o jogador na direcao da onda.
            target.velocity.X += Math.Sign(Projectile.velocity.X) * 7f;
            target.velocity.Y -= 2f;
        }
    }
}

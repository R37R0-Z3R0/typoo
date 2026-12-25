using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Enemies
{
    // Rastro de gosma do Moss Slug. Fica no chao e some devagar.
    // Se o jogador pisar, deixa ele lento por um tempo e a gosma some mais rapido.
    public class MossTrail : ModProjectile
    {
        public override string Texture => "Pelolelo/Assets/Projectiles/Enemies/MossTrail";

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 8;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 300;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.alpha = 90;
        }

        private const int SlowTicks = 75;

        public override void AI()
        {
            Projectile.velocity = Vector2.Zero;

            // Pisou na gosma: aplica lentidao e a gosma some logo em seguida.
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];

                if (!player.active || player.dead)
                {
                    continue;
                }

                if (Projectile.Hitbox.Intersects(player.Hitbox))
                {
                    player.AddBuff(BuffID.Slow, SlowTicks);

                    if (Projectile.timeLeft > 20)
                    {
                        Projectile.timeLeft = 20;
                    }
                }
            }

            if (Projectile.timeLeft < 60)
            {
                Projectile.alpha = 90 + (int)((60 - Projectile.timeLeft) / 60f * 165f);
            }
        }
    }
}

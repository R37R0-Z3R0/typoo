using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Enemies
{
    // Rastro de gosma do Moss Slug. So visual: fica no chao e some devagar.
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

        public override void AI()
        {
            Projectile.velocity = Vector2.Zero;

            if (Projectile.timeLeft < 60)
            {
                Projectile.alpha = 90 + (int)((60 - Projectile.timeLeft) / 60f * 165f);
            }
        }
    }
}

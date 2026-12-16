using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses
{
    public class GroveAcorn : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Item_" + ItemID.Acorn;

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = false;
        }

        public override void AI()
        {
            Projectile.rotation += Projectile.velocity.X * 0.04f;
            Projectile.velocity.Y = MathHelper.Clamp(Projectile.velocity.Y + 0.18f, -16f, 12f);
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Descarga da Abertura Abissal do Tidewarden. Jato de agua reto e rapido.
    public class AbyssalBeam : ModProjectile
    {
        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Bosses/Wardens/AbyssalBeam";

        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 80;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 8f;
            Projectile.aiStyle = -1;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.localAI[0] += 1f;

            for (int i = 0; i < 2; i++)
            {
                Vector2 pos = Projectile.Center + Main.rand.NextVector2Circular(10f, 10f);
                Dust dust = Dust.NewDustDirect(pos, 4, 4, DustID.Water, -Projectile.velocity.X * 0.12f, -Projectile.velocity.Y * 0.12f, 100, default, 1.4f);
                dust.noGravity = true;
            }
        }
    }
}

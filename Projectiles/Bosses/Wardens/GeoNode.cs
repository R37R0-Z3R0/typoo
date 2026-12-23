using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Ponto de energia do Dunewarden (Geometria Instavel). So aparece e
    // pulsa; quem machuca e o controlador GeoTriangle.
    public class GeoNode : ModProjectile
    {
        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Bosses/Wardens/GeoNode";

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 74;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            Projectile.damage = 0;
        }

        public override void AI()
        {
            Projectile.localAI[0] += 1f;
            Projectile.rotation += 0.035f;
            Projectile.scale = 0.9f + 0.14f * (float)Math.Sin(Projectile.localAI[0] * 0.3f);

            if (Projectile.timeLeft < 12)
            {
                Projectile.alpha = (int)MathHelper.Lerp(0f, 200f, 1f - Projectile.timeLeft / 12f);
            }

            if (Main.rand.NextBool(4))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, Main.rand.NextFloat(-0.6f, 0.6f), Main.rand.NextFloat(-1.2f, -0.2f), 120, default, 1.1f);
                dust.noGravity = true;
            }
        }
    }
}

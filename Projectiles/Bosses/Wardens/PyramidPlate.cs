using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Placa que orbita o Dunewarden durante a Reorganizacao. Bloqueia a
    // aproximacao e depois volta para o corpo do boss.
    // ai[0] = indice do boss; ai[1] = indice da placa na roda.
    public class PyramidPlate : ModProjectile
    {
        private const int Total = 5;

        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Bosses/Wardens/PyramidPlate";

        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 168;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 4f;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            int bossIndex = (int)Projectile.ai[0];

            if (bossIndex < 0 || bossIndex >= Main.maxNPCs || !Main.npc[bossIndex].active)
            {
                Projectile.Kill();
                return;
            }

            Projectile.localAI[0] += 1f;
            Vector2 center = Main.npc[bossIndex].Center;

            if (Projectile.timeLeft < 24)
            {
                // Volta para dentro do boss.
                Projectile.damage = 0;
                Projectile.Center = Vector2.Lerp(Projectile.Center, center, 0.18f);
                Projectile.scale = MathHelper.Lerp(Projectile.scale, 0.3f, 0.15f);
                Projectile.rotation += 0.2f;
                return;
            }

            float angle = (int)Projectile.ai[1] * (MathHelper.TwoPi / Total) + Projectile.localAI[0] * 0.055f;
            Projectile.Center = center + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 122f;
            Projectile.rotation = angle + MathHelper.PiOver2;

            if (Main.rand.NextBool(5))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Sand, 0f, 0f, 120, default, 1.1f);
                dust.velocity *= 0.3f;
                dust.noGravity = true;
            }
        }
    }
}

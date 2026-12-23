using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Rochedo arremessado pelo Stonewarden (Arremesso de Rochas). Sobe bem
    // alto e cai em cima do jogador, esteja ele no chao ou no ar.
    // A gravidade e a mesma usada para calcular o arco no boss.
    public class HeavedRock : ModProjectile
    {
        public const float Gravity = 0.44f;

        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Bosses/Wardens/HeavedRock";

        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 36;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 260;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 5f;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.velocity.Y += Gravity;
            Projectile.rotation += Projectile.velocity.X >= 0f ? 0.12f : -0.12f;

            if (Main.rand.NextBool(2))
            {
                Vector2 pos = Projectile.Center + Main.rand.NextVector2Circular(12f, 12f);
                Dust dust = Dust.NewDustDirect(pos, 4, 4, DustID.Stone, 0f, 0f, 120, default, 1.3f);
                dust.velocity *= 0.2f;
                dust.noGravity = true;
            }

            // Na descida, quebra ao bater no chao ou em qualquer bloco.
            if (Projectile.velocity.Y > 0f)
            {
                int tileX = (int)(Projectile.Center.X / 16f);
                int tileY = (int)(Projectile.Center.Y / 16f);

                if (tileX >= 0 && tileX < Main.maxTilesX && tileY >= 0 && tileY < Main.maxTilesY
                    && WorldGen.SolidTile(tileX, tileY))
                {
                    SpawnBurst(12);
                    Projectile.Kill();
                }
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            // Peso da pedra: empurra para baixo.
            target.velocity.Y += 3f;
        }

        public override void OnKill(int timeLeft)
        {
            SpawnBurst(8);
        }

        private void SpawnBurst(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Stone,
                    Main.rand.NextFloat(-2.6f, 2.6f),
                    Main.rand.NextFloat(-3.0f, 0.4f),
                    100,
                    default,
                    1.4f);
                dust.noGravity = true;
            }
        }
    }
}

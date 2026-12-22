using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Bolha de salmoura do Tidewarden. Passa por paredes e persegue o jogador
    // devagar. Deixa lento quem encosta.
    public class BrineBubble : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.WaterBolt;

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 2f;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.localAI[0] += 1f;

            if (Projectile.localAI[0] > 24f)
            {
                Player target = null;
                float best = float.MaxValue;

                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    Player player = Main.player[i];

                    if (!player.active || player.dead)
                    {
                        continue;
                    }

                    float distance = Vector2.DistanceSquared(player.Center, Projectile.Center);

                    if (distance < best)
                    {
                        best = distance;
                        target = player;
                    }
                }

                if (target != null)
                {
                    Vector2 desired = (target.Center - Projectile.Center)
                        .SafeNormalize(Projectile.velocity) * 5.2f;

                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.04f);
                }
            }

            Projectile.rotation += 0.08f;

            if (Main.rand.NextBool(4))
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Smoke,
                    0f,
                    0f,
                    120,
                    default,
                    1.1f
                );
                dust.velocity *= 0.3f;
                dust.noGravity = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Slow, 120);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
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

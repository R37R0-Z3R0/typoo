using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Fragmento de gelo do Frostwarden (Ruptura dos Chifres). Voa pelo ar,
    // atravessa paredes e deixa lento quem acerta. Com ai[0] = 1 nao persegue:
    // segue a direcao fixa do disparo.
    public class FrostShard : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.SnowBallHostile;

        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 4f;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.localAI[0] += 1f;

            if (Projectile.ai[0] < 0.5f && Projectile.localAI[0] > 14f)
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
                        .SafeNormalize(Projectile.velocity) * 7.2f;

                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.03f);
                }
            }

            Projectile.rotation += 0.25f * (Projectile.velocity.X >= 0f ? 1f : -1f);

            if (Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Snow,
                    0f,
                    0f,
                    110,
                    default,
                    1.2f
                );
                dust.velocity *= 0.3f;
                dust.noGravity = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Slow, 100);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Snow,
                    Main.rand.NextFloat(-2f, 2f),
                    Main.rand.NextFloat(-2f, 0f)
                );
            }
        }
    }
}

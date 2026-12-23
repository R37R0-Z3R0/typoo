using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Bolha de salmoura do Tidewarden. Passa por paredes, persegue o jogador
    // devagar e sobe e desce feito bolha na agua. Deixa lento quem encosta.
    public class BrineBubble : ModProjectile
    {
        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Bosses/Wardens/BrineBubble";

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 260;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 2f;
            Projectile.aiStyle = -1;
            Projectile.alpha = 30;
        }

        public override void AI()
        {
            Projectile.localAI[0] += 1f;

            if (Projectile.localAI[0] > 20f)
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
                        .SafeNormalize(Projectile.velocity) * 3.6f;

                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.035f);
                }
            }

            // Flutua: sobe e desce devagar feito bolha.
            Projectile.velocity.Y += (float)Math.Sin(Projectile.localAI[0] * 0.16f) * 0.14f;

            float maxSpeed = 4.4f;

            if (Projectile.velocity.Length() > maxSpeed)
            {
                Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX) * maxSpeed;
            }

            Projectile.rotation = 0f;

            if (Main.rand.NextBool(6))
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Water,
                    Main.rand.NextFloat(-0.6f, 0.6f),
                    Main.rand.NextFloat(-1.4f, -0.4f),
                    120,
                    default,
                    1f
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
                    DustID.Water,
                    Main.rand.NextFloat(-2f, 2f),
                    Main.rand.NextFloat(-2f, 0f)
                );
            }
        }
    }
}

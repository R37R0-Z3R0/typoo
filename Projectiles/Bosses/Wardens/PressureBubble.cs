using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Bolha de Pressao do Tidewarden. Grande, lenta, acompanha o jogador e
    // estoura em 3 bolhas pequenas quando entra em contato ou expira.
    public class PressureBubble : ModProjectile
    {
        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Bosses/Wardens/BrineBubble";

        public override void SetDefaults()
        {
            Projectile.width = 54;
            Projectile.height = 54;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 210;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 5f;
            Projectile.aiStyle = -1;
            Projectile.alpha = 20;
        }

        public override void AI()
        {
            Projectile.localAI[0] += 1f;

            if (Projectile.localAI[0] > 10f)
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
                        .SafeNormalize(Projectile.velocity) * 2.5f;

                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.03f);
                }
            }

            // Flutua devagar.
            Projectile.velocity.Y += (float)Math.Sin(Projectile.localAI[0] * 0.11f) * 0.10f;
            float maxSpeed = 3.3f;

            if (Projectile.velocity.Length() > maxSpeed)
            {
                Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX) * maxSpeed;
            }

            Projectile.rotation = 0f;

            if (Main.rand.NextBool(4))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Water, Main.rand.NextFloat(-0.6f, 0.6f), Main.rand.NextFloat(-1.4f, -0.4f), 120, default, 1.2f);
                dust.velocity *= 0.3f;
                dust.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            float pulse = 2f + 0.1f * (float)Math.Sin(Projectile.localAI[0] * 0.18f);

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                lightColor,
                0f,
                texture.Size() / 2f,
                pulse,
                SpriteEffects.None,
                0);

            return false;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Slow, 100);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 14; i++)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Water,
                    Main.rand.NextFloat(-3f, 3f),
                    Main.rand.NextFloat(-3f, 0f));
            }

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            int type = ModContent.ProjectileType<BrineBubble>();
            Vector2[] velocities =
            {
                new Vector2(-2.2f, -1.8f),
                new Vector2(0f, -2.8f),
                new Vector2(2.2f, -1.8f)
            };

            for (int i = 0; i < velocities.Length; i++)
            {
                Projectile.NewProjectile(
                    Projectile.GetSource_FromAI(),
                    Projectile.Center,
                    velocities[i],
                    type,
                    13,
                    1f);
            }
        }
    }
}

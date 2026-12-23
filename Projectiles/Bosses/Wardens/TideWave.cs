using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Mini tsunami do Tidewarden. Corre rente ao chao (segue o relevo),
    // atravessa paredes e empurra o jogador para longe.
    public class TideWave : ModProjectile
    {
        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Bosses/Wardens/TideWave";

        public override void SetDefaults()
        {
            Projectile.width = 64;
            Projectile.height = 66;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 140;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 10f;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            float dir = Projectile.velocity.X >= 0f ? 1f : -1f;
            Projectile.velocity.X = dir * 7.5f;

            // Segue o chao: desce ou sobe ate o bloco solido mais proximo.
            float groundY = FindGroundY(Projectile.Center);

            if (groundY > 0f)
            {
                float targetY = groundY - Projectile.height / 2f + 10f;
                Projectile.velocity.Y = MathHelper.Clamp(
                    (targetY - Projectile.Center.Y) * 0.22f, -14f, 14f);
            }
            else
            {
                Projectile.velocity.Y = 0f;
            }

            Projectile.rotation = 0f;

            if (Projectile.timeLeft % 2 == 0)
            {
                Vector2 pos = Projectile.position + new Vector2(
                    Main.rand.NextFloat(0f, Projectile.width),
                    Main.rand.NextFloat(Projectile.height * 0.2f, Projectile.height));

                Dust dust = Dust.NewDustDirect(
                    pos,
                    4,
                    4,
                    DustID.Water,
                    dir * Main.rand.NextFloat(1f, 3f),
                    Main.rand.NextFloat(-3f, -1f),
                    100,
                    default,
                    1.5f
                );
                dust.noGravity = true;
            }
        }

        private float FindGroundY(Vector2 center)
        {
            int tileX = (int)(center.X / 16f);
            int startY = (int)(center.Y / 16f);

            for (int dy = -2; dy <= 24; dy++)
            {
                int tileY = startY + dy;

                if (tileY < 20 || tileY > Main.maxTilesY - 30)
                {
                    continue;
                }

                if (WorldGen.SolidTile(tileX, tileY))
                {
                    return tileY * 16f;
                }
            }

            return -1f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // O sprite olha para a direita; vira quando a onda anda para a esquerda.
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            SpriteEffects effects = Projectile.velocity.X >= 0f
                ? SpriteEffects.None
                : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                lightColor,
                0f,
                texture.Size() / 2f,
                1f,
                effects,
                0
            );

            return false;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            // Empurra o jogador na direcao da onda.
            target.velocity.X = Math.Sign(Projectile.velocity.X) * 11f;
            target.velocity.Y = -4.5f;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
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

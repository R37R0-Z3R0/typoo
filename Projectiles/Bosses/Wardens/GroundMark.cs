using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Marca no chao para onde o boss vai saltar. So avisa; nao machuca.
    public class GroundMark : ModProjectile
    {
        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Bosses/Wardens/LandingMark";

        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 34;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 45;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            Projectile.damage = 0;
        }

        public override void AI()
        {
            Projectile.localAI[0] += 1f;
            Projectile.rotation = 0f;

            if (Projectile.timeLeft < 12)
            {
                Projectile.alpha = (int)MathHelper.Lerp(0f, 200f, 1f - Projectile.timeLeft / 12f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            float pulse = 0.85f + 0.15f * (float)Math.Sin(Projectile.localAI[0] * 0.35f);
            Color color = new Color(255, 190, 160) * (1f - Projectile.alpha / 255f);

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                color,
                0f,
                texture.Size() / 2f,
                pulse,
                SpriteEffects.None,
                0);

            return false;
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;

namespace Pelolelo.Projectiles
{
    public class CosmicBolt : ModProjectile
    {
        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Magic/CosmicBolt";

        public override void SetStaticDefaults()
        {
            // Guarda posicoes antigas para desenhar um rastro brilhante parecido com estrela cadente.
            ProjectileID.Sets.TrailCacheLength[Type] = 12;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.DamageType = DamageClass.Magic;

            Projectile.penetrate = 1000;
            Projectile.timeLeft = 600;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 15;
        }

        public override void AI()
        {
            // Faz o sprite girar para parecer energia instavel em movimento.
            Projectile.rotation += 0.3f;
            Projectile.scale = 1f;

            // Luz dourada forte, mais perto de Fallen Star/Star Wrath do que de uma magia roxa comum.
            Lighting.AddLight(
                Projectile.Center,
                1f,
                0.82f,
                0.35f
            );

            // Poeira dourada: este e o tipo de brilho mais proximo de estrela/fallen star.
            Dust starDust = Dust.NewDustDirect(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                DustID.Enchanted_Gold,
                -Projectile.velocity.X * 0.2f,
                -Projectile.velocity.Y * 0.2f,
                80,
                default,
                1.25f
            );

            starDust.noGravity = true;

            // Um toque roxo mantem a identidade cosmica sem matar o brilho de estrela.
            if (Main.rand.NextBool(2))
            {
                Dust purpleDust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Enchanted_Pink,
                    -Projectile.velocity.X * 0.12f,
                    -Projectile.velocity.Y * 0.12f,
                    110,
                    default,
                    0.95f
                );

                purpleDust.noGravity = true;
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 origin = texture.Size() / 2f;

            for (int i = Projectile.oldPos.Length - 1; i >= 0; i--)
            {
                Vector2 drawPosition = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float trailPower = (Projectile.oldPos.Length - i) / (float)Projectile.oldPos.Length;
                Color trailColor = Color.Lerp(new Color(255, 225, 120, 0), new Color(170, 90, 255, 0), trailPower);
                float trailScale = Projectile.scale * (0.35f + trailPower * 0.85f);

                Main.EntitySpriteDraw(
                    texture,
                    drawPosition,
                    null,
                    trailColor * 0.65f,
                    Projectile.rotation,
                    origin,
                    trailScale,
                    SpriteEffects.None
                );
            }

            return true;
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Gomo de areia do Dunewarden. Voa em arco e vira areia movedica onde cai.
    public class SandGlob : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.SandBallFalling;

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.3f;

            if (Projectile.velocity.Y > 13f)
            {
                Projectile.velocity.Y = 13f;
            }

            Projectile.rotation += Projectile.velocity.X * 0.08f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                Projectile.NewProjectile(
                    Projectile.GetSource_FromThis(),
                    new Vector2(Projectile.Center.X, Projectile.Center.Y + 6f),
                    Vector2.Zero,
                    ModContent.ProjectileType<Quicksand>(),
                    0,
                    0f
                );
            }

            return true;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Sand,
                    Main.rand.NextFloat(-2.5f, 2.5f),
                    Main.rand.NextFloat(-3f, 0f)
                );
            }
        }
    }
}

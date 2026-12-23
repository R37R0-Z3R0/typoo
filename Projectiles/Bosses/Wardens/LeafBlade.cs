using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Fragmento de folha do Thornwarden (Laminas Dispersas). Voa em linha
    // reta e gira; o leque deixa espacos seguros para o jogador.
    public class LeafBlade : ModProjectile
    {
        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Bosses/Wardens/LeafBlade";

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 3f;
            Projectile.aiStyle = -1;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Projectile.localAI[0] += 1f;
            Projectile.rotation = Projectile.velocity.ToRotation() + 0.6f;

            if (Projectile.localAI[0] > 90f)
            {
                Projectile.alpha += 12;

                if (Projectile.alpha > 255)
                {
                    Projectile.alpha = 255;
                }
            }

            if (Main.rand.NextBool(4))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Grass, 0f, 0f, 120, default, 1f);
                dust.velocity *= 0.3f;
                dust.noGravity = true;
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 6; i++)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Grass,
                    Main.rand.NextFloat(-2f, 2f),
                    Main.rand.NextFloat(-2f, 0f));
            }
        }
    }
}

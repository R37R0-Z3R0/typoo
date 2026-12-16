using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles
{
    public class InkOrb : ModProjectile
    {
        // O Texture aponta para a imagem dentro de Assets.
        // O tModLoader nao precisa que a textura fique ao lado do .cs quando o caminho esta correto.
        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Summon/InkOrb";

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.DamageType = DamageClass.Summon;

            Projectile.penetrate = 1;

            Projectile.timeLeft = 300;

            Projectile.tileCollide = false;

            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            NPC alvo = null;

            float distanciaMaxima = 500f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.active &&
                    !npc.friendly &&
                    npc.CanBeChasedBy())
                {
                    float distancia =
                        Vector2.Distance(
                            Projectile.Center,
                            npc.Center
                        );

                    if (distancia < distanciaMaxima)
                    {
                        distanciaMaxima = distancia;
                        alvo = npc;
                    }
                }
            }

            // homing
            if (alvo != null)
            {
                Vector2 direction =
                    alvo.Center - Projectile.Center;

                direction.Normalize();

                direction *= 0.4f;

                Projectile.velocity += direction;

                if (Projectile.velocity.Length() > 10f)
                {
                    Projectile.velocity.Normalize();

                    Projectile.velocity *= 10f;
                }
            }

            Projectile.rotation += 0.2f;

            Dust.NewDust(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                DustID.Shadowflame
            );
        }
    }
}

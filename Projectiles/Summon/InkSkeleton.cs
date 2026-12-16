using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles
{
    public class InkSkeleton : ModProjectile
    {
        // Caminho da textura dentro de Assets.
        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Summon/InkSkeleton";

        private int attackTimer = 0;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 56;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.DamageType = DamageClass.Summon;

            Projectile.penetrate = -1;

            Projectile.timeLeft = 1800;

            Projectile.tileCollide = true;

            Projectile.ignoreWater = false;

            Projectile.aiStyle = -1;

            Projectile.usesLocalNPCImmunity = true;

            Projectile.localNPCHitCooldown = 30;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Player player = Main.player[Projectile.owner];

            Projectile.direction = player.direction;

            Projectile.spriteDirection = -Projectile.direction;

            Projectile.position.Y -= 16f;
        }

        public override void AI()
        {
            // morrer na agua
            if (Projectile.wet)
            {
                Projectile.Kill();
                return;
            }

            // gravidade
            Projectile.velocity.Y += 0.35f;

            if (Projectile.velocity.Y > 10f)
                Projectile.velocity.Y = 10f;

            // animacao
            Projectile.frameCounter++;

            if (Projectile.frameCounter >= 10)
            {
                Projectile.frameCounter = 0;

                Projectile.frame++;

                if (Projectile.frame >= 3)
                    Projectile.frame = 0;
            }

            // procurar inimigo
            NPC alvo = null;

            float distanciaMaxima = 600f;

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

            // parar completamente
            Projectile.velocity.X = 0f;

            // atacar
            if (alvo != null)
            {
                if (alvo.Center.X > Projectile.Center.X)
                    Projectile.direction = 1;
                else
                    Projectile.direction = -1;

                Projectile.spriteDirection =
                    -Projectile.direction;

                attackTimer++;

                if (attackTimer >= 90)
                {
                    attackTimer = 0;

                    Vector2 direction =
                        alvo.Center - Projectile.Center;

                    direction.Normalize();

                    direction *= 8f;

                    Projectile.NewProjectile(
                        Projectile.GetSource_FromThis(),

                        Projectile.Center,

                        direction,

                        ModContent.ProjectileType<InkOrb>(),

                        Projectile.damage,

                        1f,

                        Projectile.owner
                    );
                }
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return false;
        }
    }
}

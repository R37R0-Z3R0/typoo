using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Summon
{
    // Invocacao do Thornling Staff. Voa atras do inimigo mais perto e morde.
    public class ThornlingMinion : ModProjectile
    {
        public override string Texture => "Pelolelo/Assets/Projectiles/Summon/ThornlingMinion";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 3600;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            Projectile.minion = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 24;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            NPC target = FindTarget();
            Vector2 facing;

            if (target != null)
            {
                Vector2 to = target.Center - Projectile.Center;
                Vector2 desired = to.SafeNormalize(Vector2.UnitX) * 9.5f;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.11f);
                facing = to;
            }
            else
            {
                Vector2 home = player.Center + new Vector2(-player.direction * 46f, -34f);
                Vector2 to = home - Projectile.Center;
                float dist = to.Length();

                if (dist > 420f)
                {
                    Projectile.Center = home;
                    Projectile.velocity = Vector2.Zero;
                }
                else if (dist > 36f)
                {
                    float speed = MathHelper.Clamp(dist * 0.04f, 1.5f, 8f);
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, to / dist * speed, 0.08f);
                }
                else
                {
                    Projectile.velocity *= 0.85f;
                }

                facing = player.Center - Projectile.Center;
            }

            // Sprite olha para a esquerda: direcao 1 vira spriteDirection -1.
            Projectile.spriteDirection = facing.X >= 0f ? -1 : 1;

            if (Main.rand.NextBool(10))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Grass, 0f, 0f, 120, default, 0.7f);
                dust.noGravity = true;
                dust.velocity *= 0.2f;
            }
        }

        private NPC FindTarget()
        {
            NPC best = null;
            float bestDist = 460f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || !npc.CanBeChasedBy())
                {
                    continue;
                }

                float dist = Vector2.Distance(Projectile.Center, npc.Center);

                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = npc;
                }
            }

            return best;
        }
    }
}

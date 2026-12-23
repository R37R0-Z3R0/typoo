using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Melee
{
    // Bumerangue do Dunewarden. Vai, curva um pouco e volta para a mao.
    public class DuneBoomerangProj : ModProjectile
    {
        private const int OutTicks = 24;

        public override string Texture => "Pelolelo/Assets/Items/Weapons/Melee/DuneBoomerang";

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 12;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            Projectile.ai[0] += 1f;
            Projectile.rotation += 0.42f * Projectile.direction;

            if (Projectile.ai[1] == 0f && Projectile.ai[0] >= OutTicks)
            {
                StartReturn();
            }

            if (Projectile.ai[1] == 1f)
            {
                GoBack(player);
            }
            else
            {
                Projectile.velocity = Projectile.velocity.RotatedBy(0.012f * Projectile.direction);
            }

            if (Main.rand.NextBool(4))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Sand, 0f, 0f, 120, default, 0.9f);
                dust.noGravity = true;
                dust.velocity *= 0.3f;
            }
        }

        private void StartReturn()
        {
            Projectile.ai[1] = 1f;
            Projectile.tileCollide = false;
            Projectile.velocity = Vector2.Zero;
        }

        private void GoBack(Player player)
        {
            Vector2 to = player.MountedCenter - Projectile.Center;
            float dist = to.Length();

            if (dist < 30f)
            {
                Projectile.Kill();
                return;
            }

            const float speed = 15f;
            Vector2 desired = to / dist * speed;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.25f);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[1] == 0f)
            {
                StartReturn();
            }

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(2))
            {
                target.AddBuff(BuffID.Slow, 120);
            }
        }
    }
}

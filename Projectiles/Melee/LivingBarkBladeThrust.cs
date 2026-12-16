using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Systems;

namespace Pelolelo.Projectiles.Melee
{
    public class LivingBarkBladeThrust : ModProjectile
    {
        public override string Texture =>
            "Pelolelo/Assets/Items/Weapons/Melee/LivingBarkBlade";

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;

            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;

            // ownerHitCheck impede acertar inimigos atraves de parede.
            Projectile.ownerHitCheck = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.hide = false;
            Projectile.scale = 0.9f;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 18;
        }

        public override bool ShouldUpdatePosition()
        {
            // A posicao e controlada manualmente para parecer uma estocada presa na mao do player.
            return false;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            Vector2 direction = Projectile.velocity;

            if (direction.LengthSquared() < 0.001f)
            {
                direction = new Vector2(player.direction, 0f);
            }

            direction.Normalize();

            // heldProj diz para o Terraria que este projetil e a arma segurada pelo jogador.
            player.heldProj = Projectile.whoAmI;
            player.ChangeDir(direction.X >= 0f ? 1 : -1);
            player.itemTime = 2;
            player.itemAnimation = 2;

            // ai[0] funciona como contador de frames do ataque.
            Projectile.ai[0]++;

            float attackLength = 30f;
            float progress = Projectile.ai[0] / attackLength;

            if (progress >= 1f)
            {
                Projectile.Kill();
                return;
            }

            // A estocada vai para frente na primeira metade e volta na segunda.
            float thrustProgress = progress < 0.5f
                ? progress / 0.5f
                : 1f - ((progress - 0.5f) / 0.5f);

            float distanceFromPlayer = MathHelper.Lerp(16f, 54f, thrustProgress);
            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter);

            Projectile.Center = playerCenter + direction * distanceFromPlayer;
            // O sprite foi desenhado na diagonal. Subtrair 45 graus alinha a ponta com a direcao do ataque.
            Projectile.rotation = direction.ToRotation() - MathHelper.PiOver4;
            Projectile.spriteDirection = player.direction;
            Projectile.timeLeft = 2;

            if (Main.rand.NextBool(6))
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Grass,
                    0f,
                    0f,
                    150,
                    default,
                    0.8f
                );

                dust.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            LivingBarkCombatHelper.MarkTarget(Main.player[Projectile.owner], target);
        }
    }
}

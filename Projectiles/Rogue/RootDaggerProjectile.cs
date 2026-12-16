using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common;
using Pelolelo.Common.DamageClasses;
using Pelolelo.Systems;

namespace Pelolelo.Projectiles.Rogue
{
    public class RootDaggerProjectile : ModProjectile
    {
        private const float ReturningState = 1f;
        private const float MaxTravelDistance = 280f;
        private const float ReturnSpeed = 11f;
        private const float ReturnTurnStrength = 0.22f;
        private const int MaxHitsBeforeReturn = 4;

        public override string Texture =>
            "Pelolelo/Assets/Items/Weapons/Rogue/RootDagger";

        public override void SetDefaults()
        {
            Projectile.width = VirelithBalance.RootDaggerProjectileSize;
            Projectile.height = VirelithBalance.RootDaggerProjectileSize;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.DamageType = ModContent.GetInstance<VirelithRogueDamageClass>();

            // penetrate -1 significa que o Terraria nao vai destruir sozinho.
            // Assim podemos decidir quando a adaga deve voltar para o jogador.
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            Projectile.timeLeft = VirelithBalance.RootDaggerProjectileTimeLeft;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = false;
            Projectile.extraUpdates = 0;
            Projectile.scale = VirelithBalance.RootDaggerProjectileScale;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.ai[0] == ReturningState)
            {
                ReturnToPlayer(player);
            }
            else
            {
                FlyForward();
            }

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;

            if (Projectile.ai[0] == ReturningState)
            {
                // Na volta, a adaga se move para tras, igual um harpoon ou gancho puxado de volta.
                // Por isso giramos mais 180 graus: o movimento aponta para o jogador,
                // mas a lamina continua virada para a direcao original do arremesso.
                Projectile.rotation += MathHelper.Pi;
            }

            CreateLeafDust();
        }

        public override bool? CanDamage()
        {
            // Na volta ela serve para recuperar o item, nao para acertar tudo de novo.
            return Projectile.ai[0] == ReturningState ? false : null;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            StartReturn(oldVelocity);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            LivingBarkCombatHelper.MarkTarget(Main.player[Projectile.owner], target);

            // 1 chance em 10 de envenenar. Bosses recebem menos tempo de veneno.
            if (Main.rand.NextBool(10))
            {
                int poisonTime = target.boss ? 90 : 300;
                target.AddBuff(BuffID.Poisoned, poisonTime);
            }

            Projectile.localAI[1]++;

            if (Projectile.localAI[1] >= MaxHitsBeforeReturn)
            {
                StartReturn(Projectile.velocity);
            }
        }

        private void FlyForward()
        {
            Projectile.friendly = true;
            Projectile.tileCollide = true;

            // localAI[0] guarda a distancia acumulada desde o arremesso.
            Projectile.localAI[0] += Projectile.velocity.Length();

            if (Projectile.localAI[0] >= MaxTravelDistance)
            {
                StartReturn(Projectile.velocity);
            }
        }

        private void ReturnToPlayer(Player player)
        {
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;

            // Na volta, a adaga recalcula a direcao ate o jogador todo tick.
            // Isso deixa o retorno parecido com um bumerangue: se o player se mexer,
            // ela curva e continua tentando voltar para a mao dele.
            Vector2 toPlayer = player.MountedCenter - Projectile.Center;

            if (toPlayer.LengthSquared() > 0.001f)
            {
                Vector2 desiredVelocity = Vector2.Normalize(toPlayer) * ReturnSpeed;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, ReturnTurnStrength);
            }

            if (Vector2.Distance(player.MountedCenter, Projectile.Center) < 24f)
            {
                Projectile.Kill();
            }
        }

        private void StartReturn(Vector2 outboundVelocity)
        {
            if (Projectile.ai[0] == ReturningState)
            {
                return;
            }

            Projectile.ai[0] = ReturningState;
            Projectile.ai[1] = 0f;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.netUpdate = true;
            Projectile.timeLeft = System.Math.Max(Projectile.timeLeft, 60);

            Player player = Main.player[Projectile.owner];
            Vector2 toPlayer = player.MountedCenter - Projectile.Center;

            if (toPlayer.LengthSquared() > 0.001f)
            {
                // A primeira velocidade da volta ja aponta para o player.
                // Depois ReturnToPlayer continua corrigindo o caminho a cada tick.
                Projectile.velocity = Vector2.Normalize(toPlayer) * ReturnSpeed;
            }
            else if (outboundVelocity.LengthSquared() > 0f)
            {
                Projectile.velocity = -Vector2.Normalize(outboundVelocity) * ReturnSpeed;
            }
        }

        private void CreateLeafDust()
        {
            if (!Main.rand.NextBool(4))
            {
                return;
            }

            Dust dust = Dust.NewDustDirect(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                DustID.Grass,
                -Projectile.velocity.X * 0.1f,
                -Projectile.velocity.Y * 0.1f,
                150,
                default,
                0.7f
            );

            dust.noGravity = true;
        }
    }
}

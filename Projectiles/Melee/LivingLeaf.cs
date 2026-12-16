using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Systems;

namespace Pelolelo.Projectiles.Melee
{
    public class LivingLeaf : ModProjectile
    {
        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Melee/LivingLeaf";

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;

            // Tempo alto o bastante para a folha seguir em linha ate bater.
            // Ainda deixamos um limite de seguranca para nao existir para sempre se errar tudo.
            Projectile.timeLeft = 300;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = false;
        }

        public override void AI()
        {
            // A folha nao recebe gravidade: ela vai reta ate colidir com bloco ou inimigo.
            Projectile.rotation += 0.28f * Projectile.direction;

            if (Main.rand.NextBool(4))
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Grass,
                    -Projectile.velocity.X * 0.08f,
                    -Projectile.velocity.Y * 0.08f,
                    150,
                    default,
                    0.65f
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

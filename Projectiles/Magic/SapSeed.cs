using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Pelolelo.Systems;

namespace Pelolelo.Projectiles.Magic
{
    public class SapSeed : ModProjectile
    {
        private const int SapGlobChance = 6;

        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.Seed;

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Seed);
            Projectile.DamageType = DamageClass.Magic;

            AIType = ProjectileID.Seed;
        }

        public override void AI()
        {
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
                    0.8f
                );

                dust.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            LivingBarkCombatHelper.MarkTarget(Main.player[Projectile.owner], target);

            // Chance baixa: a seiva gruda no alvo e explode logo depois.
            if (!Main.rand.NextBool(SapGlobChance) || Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            int explosionDamage = target.boss
                ? (int)(Projectile.damage * 0.7f)
                : Projectile.damage;

            Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                target.Center,
                Vector2.Zero,
                ModContent.ProjectileType<SapGlob>(),
                explosionDamage,
                0f,
                Projectile.owner,
                target.whoAmI
            );
        }
    }
}

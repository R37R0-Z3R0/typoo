using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Magic
{
    public class SapGlob : ModProjectile
    {
        private const int ExplosionDelay = 45;
        private const int ExplosionSize = 64;

        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.Seed;

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 90;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 999;
        }

        public override bool? CanDamage()
        {
            return Projectile.ai[1] >= ExplosionDelay ? null : false;
        }

        public override void AI()
        {
            int npcIndex = (int)Projectile.ai[0];

            if (npcIndex < 0 || npcIndex >= Main.maxNPCs)
            {
                Projectile.Kill();
                return;
            }

            NPC target = Main.npc[npcIndex];

            if (!target.active || target.friendly || target.dontTakeDamage)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = target.Center;
            Projectile.velocity = Vector2.Zero;
            Projectile.ai[1]++;

            if (Projectile.ai[1] < ExplosionDelay)
            {
                if (Main.rand.NextBool(3))
                {
                    Dust dust = Dust.NewDustDirect(
                        Projectile.position,
                        Projectile.width,
                        Projectile.height,
                        DustID.t_Slime,
                        0f,
                        0f,
                        120,
                        new Color(150, 210, 70),
                        0.8f
                    );

                    dust.noGravity = true;
                }

                return;
            }

            if (Projectile.ai[2] == 0f)
            {
                Projectile.ai[2] = 1f;
                Vector2 center = Projectile.Center;
                Projectile.width = ExplosionSize;
                Projectile.height = ExplosionSize;
                Projectile.Center = center;
                Projectile.timeLeft = 3;

                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);

                for (int i = 0; i < 18; i++)
                {
                    Dust dust = Dust.NewDustDirect(
                        Projectile.position,
                        Projectile.width,
                        Projectile.height,
                        DustID.t_Slime,
                        Main.rand.NextFloat(-2f, 2f),
                        Main.rand.NextFloat(-2f, 2f),
                        100,
                        new Color(170, 230, 80),
                        1.1f
                    );

                    dust.noGravity = true;
                }
            }
        }
    }
}

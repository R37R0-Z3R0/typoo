using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Melee
{
    // Lanca do Stonewarden. Fica presa na mao do jogador e estica na direcao da mira.
    public class StoneSpearProj : ModProjectile
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Melee/StoneSpear";

        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 40;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 13;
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

            if (Projectile.ai[0] == 1f)
            {
                Projectile.ai[1] = Projectile.velocity.ToRotation();
                Projectile.velocity = Vector2.Zero;
            }

            float t = Projectile.ai[0];
            float extend;

            if (t <= 9f)
            {
                extend = t / 9f;
            }
            else if (t <= 18f)
            {
                extend = 1f;
            }
            else
            {
                extend = 1f - (t - 18f) / 8f;
            }

            extend = MathHelper.Clamp(extend, 0f, 1f);

            float angle = Projectile.ai[1];
            Vector2 dir = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
            float len = 20f + extend * 54f;

            Projectile.Center = player.MountedCenter + dir * len;
            Projectile.rotation = angle;

            if (t <= 18f && Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Stone, 0f, 0f, 120, default, 0.9f);
                dust.noGravity = true;
                dust.velocity *= 0.3f;
            }

            if (Projectile.ai[0] >= 28f)
            {
                Projectile.Kill();
            }
        }
    }
}

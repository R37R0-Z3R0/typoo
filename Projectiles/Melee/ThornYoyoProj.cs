using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Melee
{
    // Ioio de espinhos. Usa o comportamento vanilla de ioio e adiciona veneno.
    public class ThornYoyoProj : ModProjectile
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Melee/ThornYoyo";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = 5.5f;
            ProjectileID.Sets.YoyosMaximumRange[Type] = 260f;
            ProjectileID.Sets.YoyosTopSpeed[Type] = 9.5f;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.WoodYoyo);
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 180);
            Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;

            if (Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustDirect(target.position, target.width, target.height, DustID.Grass, 0f, -1f, 120, default, 0.9f);
                dust.noGravity = true;
            }
        }
    }
}

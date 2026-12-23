using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Summon
{
    // Projetil do Thorn Whip. Usa o chicote vanilla e envenena o alvo.
    public class ThornWhipProj : ModProjectile
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Summon/ThornWhip";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.IsAWhip[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();
            Projectile.WhipSettings.Segments = 14;
            Projectile.WhipSettings.RangeMultiplier = 1.05f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 240);
            Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;
        }
    }
}

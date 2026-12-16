using Pelolelo.Systems;
using Terraria;
using Terraria.ModLoader;

namespace Pelolelo.Common.GlobalProjectiles
{
    public class LivingBarkProjectileTracker : GlobalProjectile
    {
        // Cada projetil precisa da propria copia deste bool.
        // Sem InstancePerEntity, todos os projeteis compartilhariam o mesmo estado.
        public override bool InstancePerEntity => true;

        public bool FromLivingBarkWeapon { get; set; }

        public override void OnHitNPC(
            Projectile projectile,
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            if (!FromLivingBarkWeapon)
            {
                return;
            }

            if (projectile.owner < 0 || projectile.owner >= Main.maxPlayers)
            {
                return;
            }

            Player player = Main.player[projectile.owner];

            // A flecha mantem o tipo da municao, mas ganha a marca Living Bark.
            LivingBarkCombatHelper.MarkTarget(player, target);

            // So o arco chama a chance de vinha. As outras armas Living Bark nao herdam isso.
            LivingBarkCombatHelper.TryCreateBowVineSnare(player, target);
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Buffs.Debuffs;
using Pelolelo.Common.Players;

namespace Pelolelo.Systems
{
    public static class LivingBarkCombatHelper
    {
        private const int BowVineChance = 5;
        private const int BowVineDuration = 150;
        private const int BowBossVineDuration = 45;

        public static void MarkTarget(Player player, NPC target, int buffTime = 300)
        {
            if (player == null || !target.active || target.friendly || target.dontTakeDamage)
            {
                return;
            }

            // Rooted Echo e a marca basica das armas Living Bark.
            // Ela nao cria vinhas por conta propria; cada arma escolhe seu efeito especial.
            target.AddBuff(ModContent.BuffType<RootedEcho>(), buffTime);

            // A armadura completa usa os acertos Living Bark para carregar Living Growth.
            player.GetModPlayer<LivingBarkPlayer>().RecordLivingBarkHit(target);
        }

        public static void TryCreateBowVineSnare(Player player, NPC target)
        {
            if (!Main.rand.NextBool(BowVineChance))
            {
                return;
            }

            int duration = target.boss ? BowBossVineDuration : BowVineDuration;
            CreateVineSnare(player, target, duration, 0);
        }

        public static void CreateVineSnare(Player player, NPC target, int duration, int damage)
        {
            if (player == null || !target.active || target.friendly || target.dontTakeDamage)
            {
                return;
            }

            // O servidor/singleplayer cria o projetil. Em multiplayer, o cliente espera o servidor.
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            int existingSnare = FindExistingSnare(target);

            if (existingSnare != -1)
            {
                Projectile existingProjectile = Main.projectile[existingSnare];
                existingProjectile.timeLeft = duration;

                // Se o set bonus criar raizes em um alvo que ja tinha vinha do arco,
                // damos a essa vinha o dano pequeno do set em vez de perder o efeito.
                if (damage > existingProjectile.damage)
                {
                    existingProjectile.damage = damage;
                    existingProjectile.ai[2] = 0f;
                }

                target.AddBuff(ModContent.BuffType<LivingVineSnare>(), duration);
                return;
            }

            Vector2 spawnPosition = target.Bottom - new Vector2(0f, 24f);

            Projectile.NewProjectile(
                target.GetSource_FromThis(),
                spawnPosition,
                Vector2.Zero,
                ModContent.ProjectileType<global::Pelolelo.Projectiles.Melee.LivingVineSnare>(),
                damage,
                0f,
                player.whoAmI,
                target.whoAmI
            );
        }

        private static int FindExistingSnare(NPC target)
        {
            int snareType =
                ModContent.ProjectileType<global::Pelolelo.Projectiles.Melee.LivingVineSnare>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (projectile.active &&
                    projectile.type == snareType &&
                    (int)projectile.ai[0] == target.whoAmI)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}

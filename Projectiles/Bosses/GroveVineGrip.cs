using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.NPCs.Bosses;

namespace Pelolelo.Projectiles.Bosses
{
    public class GroveVineGrip : ModProjectile
    {
        private const int FrameCount = 5;
        private const int TicksPerFrame = 5;
        private const float PullSpeed = 2.4f;
        private const float FrontDistance = 150f;
        private const int PullDuration = 90;

        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Melee/LivingVineSnare";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = FrameCount;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 48;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.timeLeft = 110;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
        }

        public override void DrawBehind(
            int index,
            List<int> behindNPCsAndTiles,
            List<int> behindNPCs,
            List<int> behindProjectiles,
            List<int> overPlayers,
            List<int> overWiresUI)
        {
            // A vinha prende o jogador visualmente, entao ela precisa aparecer
            // por cima do player, nao escondida atras do corpo dele.
            overPlayers.Add(index);
        }

        public override void AI()
        {
            int playerIndex = (int)Projectile.ai[0];

            if (playerIndex < 0 || playerIndex >= Main.maxPlayers)
            {
                Projectile.Kill();
                return;
            }

            Player player = Main.player[playerIndex];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = player.Bottom - new Vector2(0f, Projectile.height / 2f - 6f);
            Projectile.velocity = Vector2.Zero;
            TryPullPlayer(player, (int)Projectile.ai[1]);
            AnimateUntilFinalFrame();
        }

        private void TryPullPlayer(Player player, int npcIndex)
        {
            // So puxa uma vez, por um tempo curto.
            if (Projectile.localAI[0] >= PullDuration)
            {
                return;
            }

            if (npcIndex < 0 || npcIndex >= Main.maxNPCs)
            {
                return;
            }

            NPC boss = Main.npc[npcIndex];

            if (!boss.active || boss.life <= 0
                || boss.type != ModContent.NPCType<Grovewarden>())
            {
                return;
            }

            Projectile.localAI[0] += 1f;

            // O ponto de puxada fica alguns blocos a frente do boss,
            // do lado do jogador. Assim ele nao e arrastado para dentro do boss.
            float side = player.Center.X >= boss.Center.X ? 1f : -1f;
            float distanceX = Math.Abs(player.Center.X - boss.Center.X);

            // Se o jogador ja esta na frente do boss, para de puxar.
            if (distanceX <= FrontDistance)
            {
                return;
            }

            float targetX = boss.Center.X + side * FrontDistance;
            float pullDirection = targetX >= player.Center.X ? 1f : -1f;

            // Puxa devagar e sem travar o controle.
            // O jogador ainda consegue correr para o lado oposto.
            player.velocity.X = MathHelper.Lerp(
                player.velocity.X,
                pullDirection * PullSpeed,
                0.12f
            );

            if (Main.rand.NextBool(2))
            {
                Dust dust = Dust.NewDustDirect(
                    player.Center,
                    4,
                    4,
                    DustID.Grass,
                    0f,
                    0f,
                    140,
                    default,
                    1.1f
                );
                dust.noGravity = true;
            }
        }

        private void AnimateUntilFinalFrame()
        {
            if (Projectile.frame >= FrameCount - 1)
            {
                Projectile.frame = FrameCount - 1;
                return;
            }

            Projectile.frameCounter++;

            if (Projectile.frameCounter >= TicksPerFrame)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
            }
        }
    }
}

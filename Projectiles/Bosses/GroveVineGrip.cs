using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses
{
    public class GroveVineGrip : ModProjectile
    {
        private const int FrameCount = 5;
        private const int TicksPerFrame = 5;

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
            Projectile.timeLeft = 90;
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
            AnimateUntilFinalFrame();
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

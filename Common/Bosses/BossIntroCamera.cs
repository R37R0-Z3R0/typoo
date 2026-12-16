using Pelolelo.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Common.Bosses
{
    // Camera de cutscene para a entrada de qualquer boss do mod.
    // O boss chama FocusOnBoss a cada tick enquanto estiver no estado de spawn.
    // Quando elapsedTicks passa de totalTicks, a camera volta para o jogador.
    public static class BossIntroCamera
    {
        public static void FocusOnBoss(
            NPC npc,
            int elapsedTicks,
            int totalTicks,
            float screenShake = 0f,
            bool lockCamera = true)
        {
            if (Main.netMode == NetmodeID.Server || totalTicks <= 0)
            {
                return;
            }

            int remainingTicks = totalTicks - elapsedTicks;

            if (remainingTicks <= 0)
            {
                return;
            }

            Main.player[Main.myPlayer]
                .GetModPlayer<VirelithCameraPlayer>()
                .FocusOn(
                    npc.Center,
                    remainingTicks,
                    totalTicks,
                    screenShake,
                    lockCamera
                );
        }
    }
}

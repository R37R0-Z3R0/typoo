using System;
using Microsoft.Xna.Framework;
using Pelolelo.NPCs.Bosses;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Systems
{
    // Conta as arvores que o jogador derruba.
    // A cada 200 arvores, existe 30% de chance do Grovewarden acordar.
    public class GrovewardenTreeSummonSystem : ModSystem
    {
        public const int TreesPerRoll = 200;
        public const int SpawnChancePercent = 30;

        // Evita contar a mesma arvore duas vezes (o jogo mata a base mais de uma vez).
        private const int DuplicateWindowTicks = 30;

        private int lastTreeX = -1;
        private int lastTreeY = -1;
        private uint lastTreeTick;

        public int TreesBroken { get; private set; }

        public override void ClearWorld()
        {
            // Evita que a contagem de um mundo passe para outro.
            TreesBroken = 0;
            lastTreeX = -1;
            lastTreeY = -1;
            lastTreeTick = 0;
        }

        public void OnTreeFelled(int tileX, int tileY)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            uint now = Main.GameUpdateCount;

            if (tileX == lastTreeX
                && tileY == lastTreeY
                && now - lastTreeTick <= DuplicateWindowTicks)
            {
                return;
            }

            lastTreeX = tileX;
            lastTreeY = tileY;
            lastTreeTick = now;

            TreesBroken++;

            if (TreesBroken < TreesPerRoll)
            {
                return;
            }

            // Chegou em 200: zera a contagem e faz a rolagem de 30%.
            TreesBroken = 0;

            if (Main.rand.Next(100) >= SpawnChancePercent)
            {
                return;
            }

            Vector2 treePosition = new Vector2(tileX * 16f + 8f, tileY * 16f);
            TrySpawnGrovewarden(treePosition);
        }

        private static void TrySpawnGrovewarden(Vector2 treePosition)
        {
            // O boss foge de dia e dorme de noite, entao so nasce durante o dia.
            if (!Main.dayTime)
            {
                return;
            }

            // So existe um Grovewarden por vez.
            if (NPC.AnyNPCs(ModContent.NPCType<Grovewarden>()))
            {
                return;
            }

            Player player = FindClosestPlayer(treePosition);

            if (player == null
                || !player.active
                || player.dead
                || !player.ZoneOverworldHeight)
            {
                return;
            }

            // Nasce perto do jogador. O primeiro estado da IA (StateSpawn)
            // move o boss para o chao ao lado dele e faz a cutscene de entrada.
            NPC.NewNPC(
                player.GetSource_FromThis(),
                (int)player.Center.X,
                (int)player.Bottom.Y,
                ModContent.NPCType<Grovewarden>(),
                Target: player.whoAmI
            );
        }

        private static Player FindClosestPlayer(Vector2 position)
        {
            Player closestPlayer = null;
            float closestDistance = float.MaxValue;

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];

                if (player == null || !player.active || player.dead)
                {
                    continue;
                }

                float distance = Vector2.Distance(position, player.Center);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestPlayer = player;
                }
            }

            return closestPlayer;
        }
    }
}

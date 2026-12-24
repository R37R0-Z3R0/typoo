using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Escorpiao de areia. Fica enterrado na areia e ataca quando o jogador chega perto.
    public class SandScorpion : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(30, 22, 16, 4, 65, 0.3f, 160f);
            DustType = DustID.Sand;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneDesert && player.ZoneOverworldHeight)
            {
                return 0.12f;
            }

            return 0f;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (!player.active || player.dead)
            {
                NPC.velocity.X *= 0.9f;
                return;
            }

            float dx = player.Center.X - NPC.Center.X;

            if (NPC.ai[1] > 0f)
            {
                NPC.ai[1] -= 1f;
            }

            // Enterrado: so espera o jogador chegar perto.
            if (Math.Abs(dx) > 170f && NPC.ai[1] <= 0f)
            {
                NPC.velocity.X *= 0.8f;
                return;
            }

            NPC.ai[0] += 1f;

            if (NPC.velocity.Y == 0f)
            {
                if (NPC.ai[1] <= 0f && Math.Abs(dx) < 170f)
                {
                    // Bote: sai da areia na direcao do jogador.
                    NPC.ai[1] = 40f;
                    FacePlayer(player);
                    NPC.velocity = new Vector2(NPC.direction * 3.6f, -4.4f);
                }
                else if (NPC.ai[0] % 90f == 0f)
                {
                    FacePlayer(player);
                    NPC.velocity.Y = -4.2f;
                }
                else
                {
                    WalkGround(player, 1.8f, 0.1f);
                }
            }
        }
    }
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Caranguejo de caverna. Fica parado perto de pocas ate o jogador se aproximar.
    public class CaveCrab : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(28, 20, 18, 8, 90, 0.4f, 170f);
            DustType = DustID.Water;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (NormalCave(spawnInfo.Player) && spawnInfo.Water)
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

            if (Math.Abs(dx) > 150f && NPC.ai[1] <= 0f)
            {
                NPC.velocity.X *= 0.8f;
                return;
            }

            NPC.ai[0] += 1f;

            if (NPC.ai[1] > 0f)
            {
                NPC.ai[1] -= 1f;
            }

            if (NPC.velocity.Y == 0f)
            {
                if (NPC.ai[1] <= 0f && Math.Abs(dx) < 150f)
                {
                    NPC.ai[1] = 40f;
                    FacePlayer(player);
                    NPC.velocity = new Vector2(NPC.direction * 4.8f, -3.6f);
                }
                else if (NPC.ai[0] % 80f == 0f)
                {
                    FacePlayer(player);
                    NPC.velocity.Y = -3.6f;
                }
                else
                {
                    WalkGround(player, 1.8f, 0.1f);
                }
            }
        }
    }
}

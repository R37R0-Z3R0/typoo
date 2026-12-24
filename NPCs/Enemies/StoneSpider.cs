using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Aranha de pedra. Fica quieta ate o jogador chegar perto (10 blocos).
    public class StoneSpider : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(32, 22, 22, 8, 100, 0.3f, 160f);
            DustType = DustID.Stone;
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath6;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (NormalCave(spawnInfo.Player))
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

            // 10 blocos = 160 pixels. Mais longe que isso, ela fica parada.
            if (Math.Abs(player.Center.X - NPC.Center.X) > 160f)
            {
                NPC.velocity.X *= 0.8f;
                return;
            }

            WalkGround(player, 3.6f, 0.16f);

            if (NPC.velocity.Y == 0f && (NPC.collideX || (NPC.ai[0] += 1f) % 70f == 0f))
            {
                NPC.velocity.Y = -5.4f;
            }
        }
    }
}

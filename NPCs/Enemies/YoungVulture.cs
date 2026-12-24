using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Abutre jovem. Circula o jogador no ar antes de mergulhar.
    public class YoungVulture : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(30, 24, 20, 4, 85, 0.4f, 180f);
            DustType = DustID.Sand;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneDesert && player.ZoneOverworldHeight && Main.dayTime)
            {
                return 0.08f;
            }

            return 0f;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (!player.active || player.dead)
            {
                NPC.velocity.Y -= 0.08f;
                NPC.timeLeft = 10;
                return;
            }

            FacePlayer(player);
            NPC.ai[0] += 1f;
            NPC.ai[1] += 1f;

            if (NPC.ai[1] < 120f)
            {
                // Circula em volta do jogador.
                float angle = NPC.ai[0] * 0.05f + NPC.whoAmI;
                Vector2 target = player.Center + new Vector2((float)Math.Cos(angle) * 200f, -190f + (float)Math.Sin(angle) * 40f);
                Vector2 desired = (target - NPC.Center).SafeNormalize(Vector2.UnitX) * 4.2f;
                NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.06f);
            }
            else if (NPC.ai[1] < 170f)
            {
                // Mergulha contra o jogador.
                Vector2 desired = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 8.5f;
                NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.1f);
            }
            else
            {
                NPC.ai[1] = 0f;
            }
        }
    }
}

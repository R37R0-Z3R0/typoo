using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Coruja da neve. Voa em silencio e ataca com mergulhos.
    public class SnowOwl : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(28, 26, 22, 4, 90, 0.4f, 220f);
            DustType = DustID.Snow;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneSnow && player.ZoneOverworldHeight && !Main.dayTime)
            {
                return 0.03f;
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

            if (NPC.ai[1] < 90f)
            {
                // Espera planando acima do jogador.
                Vector2 target = player.Center + new Vector2(-NPC.direction * 60f, -210f);
                Vector2 desired = (target - NPC.Center).SafeNormalize(Vector2.UnitX) * 4f;
                NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.06f);
            }
            else if (NPC.ai[1] < 135f)
            {
                // Mergulha.
                Vector2 desired = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 9f;
                NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.1f);
            }
            else
            {
                NPC.ai[1] = 0f;
            }
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Peixe predador. Nada atras do jogador no oceano e faz investidas rapidas.
    public class PredatorFish : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(30, 16, 16, 2, 60, 0.4f, 160f);
            DustType = DustID.Water;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.noGravity = true;
            NPC.waterMovementSpeed = 1f;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (spawnInfo.Player.ZoneBeach && spawnInfo.Water)
            {
                return 0.22f;
            }

            return 0f;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            NPC.ai[0] += 1f;

            if (NPC.ai[1] > 0f)
            {
                NPC.ai[1] -= 1f;
            }

            if (!player.active || player.dead)
            {
                NPC.velocity *= 0.96f;
                return;
            }

            // Fora da agua, so cai e se debate.
            if (!NPC.wet)
            {
                NPC.velocity.X *= 0.95f;
                NPC.velocity.Y += 0.3f;
                return;
            }

            if (NPC.ai[1] <= 0f && NPC.ai[0] % 80f == 0f)
            {
                // Investida curta.
                NPC.ai[1] = 26f;
            }

            float speed = NPC.ai[1] > 0f ? 4.2f : 2.4f;
            Vector2 desired = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * speed;
            NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.12f);
            NPC.spriteDirection = NPC.velocity.X > 0f ? 1 : -1;
        }
    }
}

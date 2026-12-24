using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Enguia costeira. Nada rapido na agua do oceano e morde em investidas curtas.
    public class CoastalEel : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(34, 12, 16, 2, 65, 0.4f, 200f);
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
                return 0.08f;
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

            if (NPC.ai[1] <= 0f && NPC.ai[0] % 70f == 0f)
            {
                NPC.ai[1] = 22f;
            }

            float speed = NPC.ai[1] > 0f ? 4.8f : 3.0f;
            Vector2 desired = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * speed;
            NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.14f);
            NPC.spriteDirection = NPC.velocity.X > 0f ? 1 : -1;
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Cobra de raiz. Vive no subterraneo de floresta; e rapida, mas bate fraco.
    public class RootSnake : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(32, 16, 10, 2, 50, 0.4f, 130f);
            DustType = DustID.Grass;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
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

            WalkGround(player, 2.7f, 0.14f);

            if (NPC.velocity.Y == 0f && (NPC.collideX || (NPC.ai[0] += 1f) % 45f == 0f))
            {
                NPC.velocity.Y = -4.2f;
            }
        }
    }
}

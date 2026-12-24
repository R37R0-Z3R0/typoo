using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Cavalo de folhas. Raro, aparece de dia na floresta e tem bastante vida.
    public class LeafHorse : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(40, 36, 24, 6, 250, 0.25f, 400f);
            DustType = DustID.Grass;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneForest && player.ZoneOverworldHeight && Main.dayTime)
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
                NPC.velocity.X *= 0.9f;
                return;
            }

            WalkGround(player, 2.6f, 0.08f);
            NPC.ai[0] += 1f;

            if (NPC.velocity.Y == 0f && (NPC.collideX || NPC.ai[0] % 110f == 0f))
            {
                NPC.velocity.Y = -5.6f;
            }

            if (Main.rand.NextBool(18))
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Grass, 0f, -0.6f, 140, default, 0.8f);
                dust.noGravity = true;
            }
        }
    }
}

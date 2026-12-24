using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Zumbi do deserto. Aparece de noite no deserto e no oasis.
    public class DesertZombie : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(26, 42, 14, 2, 55, 0.5f, 100f);
            DustType = DustID.Sand;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneDesert && player.ZoneOverworldHeight && !Main.dayTime)
            {
                return 0.22f;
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

            ZombieWalk(player, 1.9f);
        }
    }
}

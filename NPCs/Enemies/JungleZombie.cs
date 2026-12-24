using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Zumbi da selva. Aparece de noite na selva.
    public class JungleZombie : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(26, 42, 24, 6, 140, 0.4f, 200f);
            DustType = DustID.Grass;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.lavaImmune = false;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneJungle && player.ZoneOverworldHeight && !Main.dayTime)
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
                NPC.velocity.X *= 0.9f;
                return;
            }

            ZombieWalk(player, 2.2f);
        }
    }
}

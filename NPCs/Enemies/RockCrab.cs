using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Caranguejo de rocha. Aparece nas praias de dia; defesa alta e pinchadas fortes.
    public class RockCrab : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(32, 22, 18, 16, 110, 0.3f, 180f);
            DustType = DustID.Stone;
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath6;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneBeach && player.ZoneOverworldHeight && Main.dayTime)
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

            NPC.ai[0] += 1f;

            if (NPC.velocity.Y == 0f)
            {
                WalkGround(player, 1.8f, 0.1f);

                if (NPC.ai[0] % 100f == 0f && System.Math.Abs(player.Center.X - NPC.Center.X) < 130f)
                {
                    // Pinchada.
                    NPC.velocity = new Microsoft.Xna.Framework.Vector2(NPC.direction * 4.6f, -3.4f);
                }
                else if (NPC.collideX || NPC.ai[0] % 80f == 0f)
                {
                    NPC.velocity.Y = -3.6f;
                }
            }
        }
    }
}

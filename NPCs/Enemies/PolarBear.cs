using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Urso polar. Forte, porem lento, e causa sangramento.
    public class PolarBear : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(40, 36, 32, 12, 320, 0.15f, 450f);
            DustType = DustID.Snow;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneSnow && player.ZoneOverworldHeight)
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

            WalkGround(player, 1.6f, 0.05f);

            if (NPC.velocity.Y == 0f && (NPC.collideX || (NPC.ai[0] += 1f) % 110f == 0f))
            {
                NPC.velocity.Y = -5.2f;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Bleeding, 180);
        }
    }
}

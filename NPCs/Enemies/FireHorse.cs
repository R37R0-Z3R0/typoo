using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Cavalo de fogo. Aparece no Submundo e anda por cima da lava.
    public class FireHorse : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(44, 40, 34, 10, 400, 0.2f, 500f);
            DustType = DustID.Torch;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.lavaImmune = true;
            NPC.waterMovementSpeed = 1f;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (spawnInfo.Player.ZoneUnderworldHeight)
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

            WalkGround(player, 2.4f, 0.08f);
            NPC.ai[0] += 1f;

            if (NPC.velocity.Y == 0f && (NPC.collideX || NPC.ai[0] % 90f == 0f))
            {
                NPC.velocity.Y = -5.4f;
            }

            // Segura o cavalo na superficie da lava em vez de afundar.
            if (NPC.lavaWet && NPC.velocity.Y > 0f)
            {
                NPC.velocity.Y = -0.8f;
            }

            if (Main.rand.NextBool(10))
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Torch, Main.rand.NextFloat(-0.6f, 0.6f), -1.2f, 120, default, 1f);
                dust.noGravity = true;
            }
        }
    }
}

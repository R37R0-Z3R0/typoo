using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Lagarto de areia. Corre rapido pelo chao e foge mais rapido quando leva dano.
    public class SandLizard : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(28, 16, 14, 4, 90, 0.4f, 200f);
            DustType = DustID.Sand;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneDesert && player.ZoneOverworldHeight && Main.dayTime)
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

            NPC.ai[0] += 1f;

            if (NPC.ai[1] > 0f)
            {
                NPC.ai[1] -= 1f;
            }

            float dx = player.Center.X - NPC.Center.X;
            int away = dx > 0f ? -1 : 1;

            NPC.direction = away;
            NPC.spriteDirection = NPC.direction;

            float speed = Math.Abs(dx) > 500f ? 1.6f : (NPC.ai[1] > 0f ? 8.2f : 5.0f);
            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, away * speed, 0.2f);

            if (NPC.velocity.Y == 0f && (NPC.collideX || NPC.ai[0] % 50f == 0f))
            {
                NPC.velocity.Y = -5.2f;
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            base.HitEffect(hit);

            if (NPC.life > 0)
            {
                // Assustou: corre ainda mais rapido por alguns segundos.
                NPC.ai[1] = 240f;
            }
        }
    }
}

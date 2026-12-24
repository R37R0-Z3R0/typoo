using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Escorpiao vulcanico. Ataques lentos, mas bate muito forte.
    public class VolcanicScorpion : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(32, 24, 40, 12, 220, 0.3f, 320f);
            DustType = DustID.Torch;
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.lavaImmune = true;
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

            float dx = player.Center.X - NPC.Center.X;
            NPC.ai[0] += 1f;

            if (NPC.velocity.Y == 0f)
            {
                if (NPC.ai[0] % 120f == 0f && Math.Abs(dx) < 200f)
                {
                    // Bote lento e pesado.
                    FacePlayer(player);
                    NPC.velocity = new Vector2(NPC.direction * 6.4f, -4.4f);
                }
                else
                {
                    WalkGround(player, 1.4f, 0.07f);

                    if (NPC.collideX)
                    {
                        NPC.velocity.Y = -4.6f;
                    }
                }
            }
        }
    }
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Mimico de minerio. Fica parado como um deposito de minerio e ataca quem chega perto.
    public class OreMimic : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(32, 24, 30, 10, 180, 0.2f, 400f);
            DustType = DustID.Stone;
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.ShowNameOnHover = false;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (NormalCave(spawnInfo.Player))
            {
                return 0.03f;
            }

            return 0f;
        }

        public override void AI()
        {
            // ai[0]: 0 = disfarcado, 1 = acordou.
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (NPC.ai[0] == 0f)
            {
                NPC.damage = 0;
                NPC.velocity.X = 0f;
                NPC.ShowNameOnHover = false;

                bool near = player.active
                    && !player.dead
                    && Math.Abs(player.Center.X - NPC.Center.X) < 110f
                    && Math.Abs(player.Center.Y - NPC.Center.Y) < 100f;

                if (near || NPC.life < NPC.lifeMax)
                {
                    NPC.ai[0] = 1f;
                    NPC.ShowNameOnHover = true;
                    NPC.damage = 30;
                    NPC.ai[1] = 0f;
                    NPC.netUpdate = true;
                }

                return;
            }

            if (!player.active || player.dead)
            {
                NPC.velocity.X *= 0.9f;
                return;
            }

            FacePlayer(player);
            NPC.ai[1] += 1f;

            if (NPC.velocity.Y == 0f && (NPC.collideX || NPC.ai[1] % 45f == 0f))
            {
                NPC.velocity = new Vector2(NPC.direction * 5.6f, -6.2f);
            }
        }
    }
}

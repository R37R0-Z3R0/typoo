using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Lebre congelada. Foge do jogador, mas ataca quando fica encurralada.
    public class FrozenHare : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(22, 22, 14, 3, 60, 0.5f, 150f);
            DustType = DustID.Snow;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneSnow && player.ZoneOverworldHeight && Main.dayTime)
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

            if (NPC.velocity.Y != 0f)
            {
                return;
            }

            float dx = player.Center.X - NPC.Center.X;

            if (Math.Abs(dx) > 380f)
            {
                // Longe do jogador: fica calma.
                NPC.velocity.X *= 0.85f;
                return;
            }

            int away = dx > 0f ? -1 : 1;
            NPC.direction = away;
            NPC.spriteDirection = NPC.direction;

            if (NPC.collideX)
            {
                // Encurralada: pula na direcao do jogador para morder.
                NPC.velocity = new Vector2(-away * 4.2f, -6.2f);
                return;
            }

            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, away * 5.2f, 0.2f);
            NPC.ai[0] += 1f;

            if (NPC.ai[0] % 45f == 0f)
            {
                NPC.velocity.Y = -4.6f;
            }
        }
    }
}

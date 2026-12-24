using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Sapo venenoso. Salta longe e envenena quem encosta.
    public class PoisonFrog : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(26, 20, 18, 4, 80, 0.5f, 150f);
            DustType = DustID.Grass;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneJungle && player.ZoneOverworldHeight)
            {
                return 0.12f;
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

            NPC.ai[0] += 1f;

            if (NPC.ai[0] % 60f == 0f)
            {
                FacePlayer(player);
                NPC.velocity = new Vector2(NPC.direction * 4.4f, -6.8f);
            }
            else if (NPC.collideX)
            {
                NPC.velocity.Y = -5.4f;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Poisoned, 180);
        }
    }
}

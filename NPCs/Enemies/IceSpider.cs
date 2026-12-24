using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Aranha de gelo. Vive nas cavernas congeladas e deixa o jogador mais lento.
    public class IceSpider : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(32, 22, 18, 4, 80, 0.3f, 180f);
            DustType = DustID.Snow;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath7;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;
            bool cavern = player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight;

            if (player.ZoneSnow && cavern)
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

            WalkGround(player, 2.5f, 0.12f);
            NPC.ai[0] += 1f;

            if (NPC.velocity.Y == 0f && (NPC.collideX || NPC.ai[0] % 70f == 0f))
            {
                NPC.velocity.Y = -4.8f;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Slow, 150);
        }
    }
}

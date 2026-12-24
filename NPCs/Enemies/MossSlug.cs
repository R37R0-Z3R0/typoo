using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;
using Pelolelo.Projectiles.Enemies;

namespace Pelolelo.NPCs.Enemies
{
    // Lesma de musgo. Lenta, dura e deixa um rastro de gosma que some depois.
    public class MossSlug : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(36, 20, 16, 8, 180, 0.7f, 130f);
            DustType = DustID.Grass;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;
            bool surfaceForest = player.ZoneOverworldHeight && player.ZoneForest;

            if (surfaceForest || NormalCave(player))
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

            WalkGround(player, 0.8f, 0.05f);

            NPC.ai[0] += 1f;

            if (NPC.velocity.Y == 0f && NPC.ai[0] % 14f == 0f)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        new Microsoft.Xna.Framework.Vector2(NPC.Center.X, NPC.Bottom.Y - 4f),
                        Microsoft.Xna.Framework.Vector2.Zero,
                        ModContent.ProjectileType<MossTrail>(),
                        0,
                        0f
                    );
                }
            }

            if (NPC.velocity.Y == 0f && NPC.collideX)
            {
                NPC.velocity.Y = -3.4f;
            }
        }
    }
}

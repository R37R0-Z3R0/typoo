using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Mariposa faminta. Voa atras do jogador e da pequenos avancos.
    public class HungryMoth : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(24, 20, 14, 2, 55, 0.4f, 150f);
            DustType = DustID.Smoke;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath4;
            NPC.noGravity = true;
            NPC.noTileCollide = false;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (!Main.dayTime && player.ZoneOverworldHeight)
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
                NPC.velocity.Y -= 0.08f;
                NPC.timeLeft = 10;
                return;
            }

            Lighting.AddLight(NPC.Center, 0.18f, 0.14f, 0.22f);
            FacePlayer(player);

            NPC.ai[0] += 1f;

            Vector2 to = player.Center - NPC.Center;
            float speed = 2.4f;

            // Avanco curto: acelera por um instante se houver caminho livre.
            if (NPC.ai[0] % 130f < 20f && to.Length() < 320f && Collision.CanHitLine(NPC.Center, 1, 1, player.Center, 1, 1))
            {
                speed = 4.2f;
            }

            Vector2 desired = to.SafeNormalize(Vector2.UnitX) * speed;
            desired.Y += (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 3f + NPC.whoAmI) * 0.8f;

            FlyMove(desired, 0.06f);
        }
    }
}

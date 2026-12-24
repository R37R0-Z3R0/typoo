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
            SetStats(24, 20, 16, 2, 70, 0.4f, 150f);
            DustType = DustID.Smoke;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath4;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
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
            Vector2 desired = to.SafeNormalize(Vector2.UnitX) * 2.8f;
            desired.Y += (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 3f + NPC.whoAmI) * 0.8f;

            NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.05f);

            // Avanco curto na direcao do jogador.
            if (NPC.ai[0] % 110f == 0f && to.Length() < 420f)
            {
                NPC.velocity = to.SafeNormalize(Vector2.UnitX) * 8f;
            }
        }
    }
}

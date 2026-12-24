using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Morcego cego. Pouca vida e voo imprevisivel: nao enxerga o jogador.
    public class BlindBat : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(20, 16, 12, 1, 30, 0.6f, 90f);
            DustType = DustID.Smoke;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath4;
            NPC.noGravity = true;
            NPC.noTileCollide = false;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (NormalCave(spawnInfo.Player))
            {
                return 0.22f;
            }

            return 0f;
        }

        public override void AI()
        {
            NPC.TargetClosest(false);
            Player player = Main.player[NPC.target];

            // So um empurrao leve na direcao do jogador; o resto e aleatorio.
            if (player.active && !player.dead && Main.rand.NextBool(45))
            {
                Vector2 to = player.Center - NPC.Center;
                NPC.velocity += to.SafeNormalize(Vector2.Zero) * 0.8f;
            }

            if (Main.rand.NextBool(10))
            {
                NPC.velocity += new Vector2(Main.rand.NextFloat(-0.7f, 0.7f), Main.rand.NextFloat(-0.7f, 0.7f));
            }

            if (NPC.velocity.Length() > 3.2f)
            {
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * 3.2f;
            }

            // Nao atravessa chao nem parede: quica quando bate.
            if (NPC.collideX)
            {
                NPC.velocity.X = -NPC.oldVelocity.X * 0.7f;
            }

            if (NPC.collideY)
            {
                NPC.velocity.Y = -System.Math.Max(1.2f, System.Math.Abs(NPC.oldVelocity.Y) * 0.7f);
            }

            NPC.spriteDirection = NPC.velocity.X > 0f ? 1 : -1;
        }
    }
}

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Abutre jovem. Circula o jogador no ar antes de mergulhar.
    public class YoungVulture : VirelithEnemy
    {
        // Folha de animacao: 6 quadros de 54x38.
        // Ordem: asa dobrada, asa subindo, planando, asa dobrada, asa descendo, asa alta.
        private const int FrameCount = 6;
        private const int TicksPerFrame = 6;

        private int frameIndex;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = FrameCount;
        }

        public override void SetDefaults()
        {
            SetStats(30, 28, 16, 2, 60, 0.4f, 180f);
            DustType = DustID.Sand;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.noGravity = true;
            NPC.noTileCollide = false;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneDesert && player.ZoneOverworldHeight && Main.dayTime)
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

            FacePlayer(player);
            NPC.ai[0] += 1f;
            NPC.ai[1] += 1f;

            if (NPC.ai[1] < 120f)
            {
                // Circula em volta do jogador.
                float angle = NPC.ai[0] * 0.05f + NPC.whoAmI;
                Vector2 target = player.Center + new Vector2((float)Math.Cos(angle) * 200f, -190f + (float)Math.Sin(angle) * 40f);
                Vector2 desired = (target - NPC.Center).SafeNormalize(Vector2.UnitX) * 3.2f;
                FlyMove(desired, 0.06f);
            }
            else if (NPC.ai[1] < 170f)
            {
                // Mergulha contra o jogador.
                Vector2 desired = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 4.6f;
                FlyMove(desired, 0.1f);
            }
            else
            {
                NPC.ai[1] = 0f;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;

            if (NPC.frameCounter >= TicksPerFrame)
            {
                NPC.frameCounter = 0;
                frameIndex = (frameIndex + 1) % FrameCount;
            }

            NPC.frame = new Rectangle(0, frameIndex * frameHeight, NPC.frame.Width, frameHeight);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            Rectangle frame = NPC.frame;
            // O desenho olha para a esquerda; o jogo desenha NPCs olhando para a direita.
            // Por isso inverte o flip: spriteDirection -1 (esquerda) desenha normal.
            SpriteEffects effects = NPC.spriteDirection == -1
                ? SpriteEffects.None
                : SpriteEffects.FlipHorizontally;

            Vector2 origin = new Vector2(frame.Width / 2f, frame.Height / 2f);
            Vector2 position = NPC.Center - screenPos;

            spriteBatch.Draw(texture, position, frame, drawColor, NPC.rotation, origin, NPC.scale, effects, 0f);

            return false;
        }
    }
}

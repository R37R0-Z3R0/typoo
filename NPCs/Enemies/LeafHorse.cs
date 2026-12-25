using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Cavalo de folhas. Raro, aparece de dia na floresta e tem bastante vida.
    public class LeafHorse : VirelithEnemy
    {
        // Folha de animacao: 9 quadros de 76x64.
        // Aceita a folha em coluna (76x576) ou em linha (684x64).
        private const int FrameCount = 9;
        private const int FrameWidth = 76;
        private const int FrameHeight = 64;
        private const int TicksPerFrame = 6;

        // Hitbox do corpo do cavalo (menor que o quadro, que tem espaco para pernas e crina).
        private const int HitboxWidth = 56;
        private const int HitboxHeight = 44;

        private int frameIndex;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = FrameCount;
        }

        public override void SetDefaults()
        {
            SetStats(HitboxWidth, HitboxHeight, 20, 4, 150, 0.25f, 400f);
            DustType = DustID.Grass;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneForest && player.ZoneOverworldHeight && Main.dayTime)
            {
                return 0.03f;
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

            WalkGround(player, 2.2f, 0.07f);
            NPC.ai[0] += 1f;

            if (NPC.velocity.Y == 0f && (NPC.collideX || NPC.ai[0] % 110f == 0f))
            {
                NPC.velocity.Y = -5f;
            }

            if (Main.rand.NextBool(18))
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Grass, 0f, -0.6f, 140, default, 0.8f);
                dust.noGravity = true;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            bool horizontal = texture.Width >= FrameWidth * FrameCount && texture.Height <= FrameHeight;

            NPC.frameCounter++;

            if (NPC.frameCounter >= TicksPerFrame)
            {
                NPC.frameCounter = 0;
                frameIndex = (frameIndex + 1) % FrameCount;
            }

            NPC.frame = horizontal
                ? new Rectangle(frameIndex * FrameWidth, 0, FrameWidth, FrameHeight)
                : new Rectangle(0, frameIndex * FrameHeight, FrameWidth, FrameHeight);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            Rectangle frame = NPC.frame;
            // O desenho do cavalo olha para a direita; o jogo desenha NPCs olhando para a esquerda.
            // Por isso inverte o flip: spriteDirection 1 (direita) desenha normal.
            SpriteEffects effects = NPC.spriteDirection == 1
                ? SpriteEffects.None
                : SpriteEffects.FlipHorizontally;

            // A base do quadro fica na base da hitbox, entao os pes do cavalo encostam no chao.
            Vector2 origin = new Vector2(frame.Width / 2f, frame.Height);
            Vector2 position = new Vector2(NPC.Center.X, NPC.Bottom.Y) - screenPos;

            spriteBatch.Draw(texture, position, frame, drawColor, NPC.rotation, origin, NPC.scale, effects, 0f);

            return false;
        }
    }
}

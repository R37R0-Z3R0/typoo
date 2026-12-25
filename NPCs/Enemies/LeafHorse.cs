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
    // Comeca pacifico (nao persegue e nao machuca). Quando o jogador bate nele,
    // ele fica agressivo: passa a perseguir, ganha dano de contato e fica mais rapido.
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

        // Vida alta, mas ainda balanceada para o inicio do jogo.
        private const int MaxLife = 200;

        // Gore da folha da arvore normal (o mesmo das folhas que caem em dia de vento).
        private const int LeafGore = 910;

        // Dano de contato so quando esta agressivo.
        private const int AggroDamage = 25;

        // Velocidade normal (passeio) e a de quando fica agressivo.
        // O jogador anda a 3.0 por padrao; agressivo fica um pouquinho mais rapido que isso.
        private const float PeacefulSpeed = 2.2f;
        private const float AggroSpeed = 3.15f;

        // Pulo do cavalo: chega a uns 3 a 4 blocos de altura.
        private const float JumpSpeed = 6.2f;

        // Porcentagens (0 a 100).
        // Ao terminar a pausa, chance de virar pro outro lado antes de andar.
        private const int TurnChancePercent = 40;
        // Chance de a pausa ter olhadas pros lados (nas outras ele so olha pra frente).
        private const int LookAroundPercent = 30;

        private int frameIndex;
        private bool aggressive;

        // Fases do modo pacifico: anda um pouco, para, olha pros lados (ou nao), anda de novo.
        // Os tempos sao sorteados sempre, entao o ritmo nunca fica igual.
        private int peaceTimer;
        private bool resting;

        // Olhar durante a pausa: as vezes fica so olhando pra frente, as vezes olha pros lados.
        private bool lookAround;
        private int lookTimer;
        private int lookSide;

        // Parede: pula uma vez para tentar passar; se nao passar, vira pro outro lado.
        // O cooldown evita ficar virando de um lado pro outro muito rapido.
        private bool wallJumped;
        private int wallCooldown;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = FrameCount;
        }

        public override void SetDefaults()
        {
            SetStats(HitboxWidth, HitboxHeight, 0, 4, MaxLife, 0.25f, 400f);
            DustType = DustID.Grass;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;

            peaceTimer = Main.rand.Next(40, 260);
            resting = false;
            lookAround = false;
            lookTimer = 0;
            lookSide = 1;
            wallJumped = false;
            wallCooldown = 0;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneForest && player.ZoneOverworldHeight && Main.dayTime)
            {
                return 0.06f;
            }

            return 0f;
        }

        public override void AI()
        {
            // Leva dano de qualquer ataque: vira agressivo de vez.
            if (!aggressive && NPC.life < NPC.lifeMax)
            {
                BecomeAggressive();
            }

            // De vez em quando solta uma folha que cai ate o chao.
            if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(55))
            {
                DropLeaf();
            }

            if (!aggressive)
            {
                PeacefulWalk();
                return;
            }

            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (!player.active || player.dead)
            {
                NPC.velocity.X *= 0.9f;
                return;
            }

            WalkGround(player, AggroSpeed, 0.09f);
            NPC.ai[0] += 1f;

            if (wallCooldown > 0)
            {
                wallCooldown--;
            }

            // Agressivo: pula parede e obstaculos com o pulo grande do cavalo.
            if (NPC.velocity.Y == 0f && wallCooldown == 0 && (NPC.collideX || NPC.ai[0] % 110f == 0f))
            {
                NPC.velocity.Y = -JumpSpeed;
                wallCooldown = 20;
            }

            if (Main.rand.NextBool(18))
            {
                GrassDust();
            }
        }

        // Acertou o jogador: zera a velocidade e recomeca a acelerar do zero.
        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (!aggressive)
            {
                return;
            }

            NPC.velocity.X = 0f;
        }

        private void BecomeAggressive()
        {
            aggressive = true;
            resting = false;
            lookSide = 1;
            wallJumped = false;
            wallCooldown = 0;
            NPC.damage = AggroDamage;

            if (Main.netMode != NetmodeID.Server)
            {
                for (int i = 0; i < 10; i++)
                {
                    GrassDust();
                }
            }
        }

        // Pacifico: passeia devagar, para, olha pros lados e anda de novo. Nao liga para o jogador.
        private void PeacefulWalk()
        {
            if (NPC.direction == 0)
            {
                NPC.direction = Main.rand.NextBool() ? 1 : -1;
            }

            if (wallCooldown > 0)
            {
                wallCooldown--;
            }

            if (peaceTimer <= 0)
            {
                resting = !resting;

                if (resting)
                {
                    // Pausa de tamanho variavel: de 1 s ate 1 min.
                    peaceTimer = RollRestTime();
                    // Na maioria das pausas ele so fica olhando pra frente.
                    lookAround = Main.rand.Next(100) < LookAroundPercent;
                    lookSide = 1;
                    lookTimer = Main.rand.Next(40, 140);
                }
                else
                {
                    // Caminhada de tamanho variavel: de 0,5 s a 10 s.
                    peaceTimer = RollWalkTime();

                    // Ao terminar a pausa, as vezes vira pro outro lado antes de seguir.
                    if (Main.rand.Next(100) < TurnChancePercent)
                    {
                        NPC.direction *= -1;
                    }

                    wallJumped = false;
                }
            }

            peaceTimer--;

            if (resting)
            {
                // Para devagar e fica parado.
                NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, 0f, 0.2f);

                if (lookAround)
                {
                    lookTimer--;

                    if (lookTimer <= 0)
                    {
                        if (lookSide == -1)
                        {
                            // Volta a olhar pra frente.
                            lookSide = 1;
                            lookTimer = Main.rand.Next(50, 200);
                        }
                        else if (Main.rand.Next(100) < 70)
                        {
                            // Da uma olhada pro outro lado.
                            lookSide = -1;
                            lookTimer = Main.rand.Next(30, 120);
                        }
                        else
                        {
                            // Continua olhando pra frente.
                            lookTimer = Main.rand.Next(50, 200);
                        }
                    }
                }

                NPC.spriteDirection = NPC.direction * lookSide;

                if (Main.rand.NextBool(45))
                {
                    GrassDust();
                }

                return;
            }

            NPC.spriteDirection = NPC.direction;
            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, NPC.direction * PeacefulSpeed, 0.05f);
            NPC.ai[0] += 1f;

            // Bateu numa parede andando pra frente.
            bool hitWall = NPC.collideX && NPC.oldVelocity.X * NPC.direction > 0f;

            if (hitWall && wallCooldown == 0 && NPC.velocity.Y == 0f)
            {
                if (!wallJumped)
                {
                    // Primeiro tenta pular por cima da parede.
                    NPC.velocity.Y = -JumpSpeed;
                    NPC.velocity.X = NPC.direction * PeacefulSpeed;
                    wallJumped = true;
                    wallCooldown = 20;
                }
                else
                {
                    // A parede e alta demais: vira pro outro lado e segue o caminho.
                    NPC.direction *= -1;
                    NPC.velocity.X = NPC.direction * PeacefulSpeed;
                    wallJumped = false;
                    wallCooldown = 40;
                }
            }
            else if (!hitWall && NPC.velocity.Y == 0f && wallCooldown == 0)
            {
                wallJumped = false;
            }

            if (Main.rand.NextBool(45))
            {
                GrassDust();
            }
        }

        // Tempo de pausa: mistura pausas curtas (2 s) com pausas longas (ate 1 min).
        private int RollRestTime()
        {
            int roll = Main.rand.Next(100);

            if (roll < 50)
            {
                return Main.rand.Next(40, 240);     // 0,7 s a 4 s
            }

            if (roll < 80)
            {
                return Main.rand.Next(240, 600);    // 4 s a 10 s
            }

            if (roll < 94)
            {
                return Main.rand.Next(600, 1800);   // 10 s a 30 s
            }

            return Main.rand.Next(1800, 3600);      // 30 s a 60 s
        }

        // Tempo andando: de 0,5 s a 10 s.
        private int RollWalkTime()
        {
            return Main.rand.Next(30, 600);
        }

        // Solta uma folha de arvore do corpo do cavalo. Ela flutua ate o chao e some sozinha.
        private void DropLeaf()
        {
            Vector2 position = new Vector2(
                NPC.position.X + Main.rand.NextFloat(NPC.width),
                NPC.position.Y + Main.rand.NextFloat(NPC.height * 0.4f));
            Vector2 velocity = new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), Main.rand.NextFloat(-0.6f, 0f));

            Gore.NewGore(NPC.GetSource_FromAI(), position, velocity, LeafGore, Main.rand.NextFloat(0.7f, 1.05f));
        }

        private void GrassDust()
        {
            Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Grass, 0f, -0.6f, 140, default, 0.8f);
            dust.noGravity = true;
        }

        public override void FindFrame(int frameHeight)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            bool horizontal = texture.Width >= FrameWidth * FrameCount && texture.Height <= FrameHeight;

            if (!aggressive && resting)
            {
                // Parado: trava no primeiro quadro, sem animacao.
                frameIndex = 0;
                NPC.frameCounter = 0;
            }
            else
            {
                NPC.frameCounter++;

                if (NPC.frameCounter >= TicksPerFrame)
                {
                    NPC.frameCounter = 0;
                    frameIndex = (frameIndex + 1) % FrameCount;
                }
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

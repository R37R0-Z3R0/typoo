using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.GlobalNPCs;
using Pelolelo.Items.Materials;

namespace Pelolelo.NPCs.Enemies
{
    public class FleshWatcher : ModNPC
    {
        private const int FrameCount = 6;
        private const int FrameWidth = 36;
        private const int FrameHeight = 50;
        private const int DashCooldown = 135;
        private const int DashInterval = 22;
        private const int DashRecovery = 32;

        private const float ChaseSpeed = 5.5f;
        private const float ChaseInertia = 28f;
        private const float DashSpeed = 17f;

        private const float StateChase = 0f;
        private const float StateDash = 1f;

        public override string Texture =>
            "Pelolelo/Assets/NPCs/Enemies/FleshWatcher";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = FrameCount;
            NPCID.Sets.TrailCacheLength[NPC.type] = 8;
            NPCID.Sets.TrailingMode[NPC.type] = 0;
        }

        public override void SetDefaults()
        {
            NPC.width = FrameWidth;
            NPC.height = FrameHeight;
            NPC.scale = 1.1f;

            NPC.damage = 40;
            NPC.defense = 12;
            NPC.lifeMax = 260;

            NPC.knockBackResist = 0.2f;
            NPC.value = 600f;

            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;

            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            // Main.hardMode fica true so depois que o Wall of Flesh morre.
            // Como o FleshWatcher e um inimigo de Hardmode, ele nao deve aparecer antes disso.
            bool isHardmode = Main.hardMode;

            // ZoneCrimson verifica se o jogador esta dentro de uma area de Crimson.
            bool isCrimson = player.ZoneCrimson;

            // ZoneDirtLayerHeight = camada Underground.
            // ZoneRockLayerHeight = camada Cavern.
            // Juntas, essas duas condicoes deixam o spawn fora da superficie.
            bool isUndergroundOrCavern =
                player.ZoneDirtLayerHeight ||
                player.ZoneRockLayerHeight;

            if (isHardmode && isCrimson && isUndergroundOrCavern)
            {
                // Spawn mais contido para ele aparecer como parte do Crimson Hollow
                // sem dominar todos os encontros do subterraneo.
                return 0.09f;
            }

            // Qualquer outro lugar retorna 0f, ou seja: o inimigo nao spawna.
            return 0f;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (!player.active || player.dead)
            {
                NPC.velocity.Y -= 0.12f;
                NPC.timeLeft = 10;
                return;
            }

            // Luz vermelha fraca ao redor do inimigo.
            // Isso nao muda o dano nem a IA; so ajuda o jogador a enxergar o monstro em cavernas escuras.
            Lighting.AddLight(NPC.Center, 0.45f, 0.06f, 0.08f);

            NPC.spriteDirection = player.Center.X > NPC.Center.X ? 1 : -1;

            if (NPC.ai[0] == StateDash)
                DashAI(player);
            else
                ChaseAI(player);
        }

        private void ChaseAI(Player player)
        {
            // Direcao do inimigo ate o jogador.
            Vector2 direction = SafeDirection(player.Center - NPC.Center);

            // Velocidade desejada: para onde ele quer ir se estivesse virando instantaneamente.
            Vector2 desiredVelocity = direction * ChaseSpeed;

            // Inercia suaviza o movimento, deixando parecido com uma Crimera em vez de teleguiado duro.
            NPC.velocity =
                (NPC.velocity * (ChaseInertia - 1f) + desiredVelocity) /
                ChaseInertia;

            NPC.rotation = NPC.velocity.X * 0.05f;

            NPC.ai[1]++;

            // Depois de um tempo perseguindo, comeca a sequencia de 2 ou 3 dashes.
            if (NPC.ai[1] >= DashCooldown)
            {
                StartDashSequence();
            }
        }

        private void StartDashSequence()
        {
            NPC.ai[0] = StateDash;
            NPC.ai[1] = DashInterval;
            NPC.ai[2] = 0f;

            // So o servidor/singleplayer escolhe a quantidade de dashes.
            // Isso evita que cada cliente escolha um numero diferente no multiplayer.
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.ai[3] = Main.rand.Next(2, 4);
                NPC.netUpdate = true;
            }

            if (NPC.ai[3] < 2f)
            {
                NPC.ai[3] = 2f;
            }
        }

        private void DashAI(Player player)
        {
            NPC.ai[1]++;

            if (NPC.ai[1] >= DashInterval && NPC.ai[2] < NPC.ai[3])
            {
                NPC.ai[1] = 0f;
                NPC.ai[2]++;

                Vector2 dashDirection = SafeDirection(player.Center - NPC.Center);
                NPC.velocity = dashDirection * DashSpeed;
                NPC.rotation = NPC.velocity.ToRotation();

                // Poeira de sangue na arrancada do dash.
                for (int i = 0; i < 12; i++)
                {
                    Dust dust = Dust.NewDustDirect(
                        NPC.position,
                        NPC.width,
                        NPC.height,
                        DustID.Blood,
                        -NPC.velocity.X * 0.2f,
                        -NPC.velocity.Y * 0.2f,
                        120,
                        default,
                        1.2f
                    );

                    dust.noGravity = true;
                }

                NPC.netUpdate = true;
            }

            NPC.velocity *= 0.985f;

            if (NPC.velocity.Length() > 1f)
            {
                NPC.rotation = NPC.velocity.ToRotation();
            }

            // Quando termina a quantidade escolhida de dashes, volta a perseguir normalmente.
            if (NPC.ai[2] >= NPC.ai[3] && NPC.ai[1] >= DashRecovery)
            {
                NPC.ai[0] = StateChase;
                NPC.ai[1] = 0f;
                NPC.ai[2] = 0f;
                NPC.ai[3] = 0f;
                NPC.rotation = 0f;
                NPC.netUpdate = true;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frame.X = 0;
            NPC.frame.Width = FrameWidth;
            NPC.frame.Height = frameHeight;

            NPC.frameCounter++;

            if (NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;

                if (NPC.frame.Y >= frameHeight * FrameCount)
                {
                    NPC.frame.Y = 0;
                }
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life > 0 || Main.netMode == NetmodeID.Server)
            {
                return;
            }

            // Gores sao apenas visuais. Eles aparecem no cliente quando o NPC morre.
            // O side usa a direcao do sprite para fazer as partes voarem para lados opostos.
            float side = NPC.spriteDirection == 1 ? 1f : -1f;
            Vector2 inheritedVelocity = NPC.velocity * 0.25f;

            Gore.NewGore(
                NPC.GetSource_Death(),
                NPC.Center + new Vector2(0f, -10f),
                inheritedVelocity + new Vector2(-side * 2.2f, -3.4f),
                ModContent.GoreType<global::Pelolelo.Gores.FleshWatcherUpperGore>(),
                NPC.scale
            );

            Gore.NewGore(
                NPC.GetSource_Death(),
                NPC.Center + new Vector2(0f, 8f),
                inheritedVelocity + new Vector2(side * 2f, -1.4f),
                ModContent.GoreType<global::Pelolelo.Gores.FleshWatcherMandibleGore>(),
                NPC.scale
            );

            for (int i = 0; i < 18; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    NPC.position,
                    NPC.width,
                    NPC.height,
                    DustID.Blood,
                    Main.rand.NextFloat(-2f, 2f),
                    Main.rand.NextFloat(-3f, 1f),
                    120,
                    default,
                    1.1f
                );

                dust.noGravity = Main.rand.NextBool(2);
            }
        }

        public override void OnKill()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            // Eco dos Mortos nao solta item.
            if (EchoGlobalNPC.Check(NPC))
            {
                return;
            }

            // 40% de chance real, sem depender de sobrecargas novas do ItemDropRule.
            if (Main.rand.NextFloat() < 0.4f)
            {
                Item.NewItem(NPC.GetSource_Loot(), NPC.getRect(), ModContent.ItemType<WatcherTissue>(), Main.rand.Next(1, 3));
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            SpriteEffects effects = NPC.spriteDirection == 1
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;
            Vector2 origin = new Vector2(
                NPC.frame.Width / 2f,
                NPC.frame.Height / 2f
            );

            // Esta copia vermelha e desenhada antes do sprite normal.
            // Como ela e um pouco maior, funciona como uma aura/contorno para enxergar melhor no escuro.
            spriteBatch.Draw(
                texture,
                NPC.Center - screenPos,
                NPC.frame,
                new Color(180, 20, 35, 0) * 0.35f,
                NPC.rotation,
                origin,
                NPC.scale * 1.04f,
                effects,
                0f
            );

            // Durante o dash, desenhamos copias antigas da posicao do NPC.
            // Isso cria o rastro fantasma parecido com inimigos que deixam afterimage.
            if (NPC.ai[0] == StateDash)
            {
                for (int i = 0; i < NPC.oldPos.Length; i++)
                {
                    float strength =
                        (NPC.oldPos.Length - i) /
                        (float)NPC.oldPos.Length;

                    Color ghostColor = new Color(180, 25, 40, 0) *
                        (strength * 0.55f);

                    Vector2 drawPosition =
                        NPC.oldPos[i] + NPC.Size / 2f - screenPos;

                    spriteBatch.Draw(
                        texture,
                        drawPosition,
                        NPC.frame,
                        ghostColor,
                        NPC.rotation,
                        origin,
                        NPC.scale,
                        effects,
                        0f
                    );
                }
            }

            // Retornar true deixa o tModLoader desenhar o sprite normal depois do nosso brilho.
            return true;
        }

        private static Vector2 SafeDirection(Vector2 vector)
        {
            if (vector == Vector2.Zero)
            {
                return Vector2.UnitY;
            }

            vector.Normalize();
            return vector;
        }
    }
}

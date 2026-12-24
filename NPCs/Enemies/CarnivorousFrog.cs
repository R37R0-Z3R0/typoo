using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Ra carnivora. Fica perto da agua na selva, puxa o jogador com a lingua e depois pula.
    public class CarnivorousFrog : VirelithEnemy
    {
        private const float TongueReach = 180f;
        private const float PullGap = 85f; // distancia que o jogador para na frente da ra

        public override void SetDefaults()
        {
            SetStats(30, 24, 18, 4, 95, 0.3f, 300f);
            DustType = DustID.Grass;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (spawnInfo.Player.ZoneJungle && spawnInfo.Water)
            {
                return 0.03f;
            }

            return 0f;
        }

        // ai[0]: 0 = anda, 1 = prepara lingua, 2 = lingua saindo, 3 = puxando,
        //        4 = pausa, 5 = prepara pulo, 6 = pulo.
        // ai[1] = tempo no estado atual.
        // ai[2] = 1 se a lingua acertou o jogador.
        // ai[3] = direcao travada da lingua.
        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (!player.active || player.dead)
            {
                NPC.velocity.X *= 0.9f;

                if (NPC.ai[0] != 6f)
                {
                    NPC.ai[0] = 0f;
                    NPC.ai[1] = 0f;
                }

                return;
            }

            float dx = player.Center.X - NPC.Center.X;
            float dy = player.Center.Y - NPC.Center.Y;
            bool onGround = NPC.velocity.Y == 0f;

            switch ((int)NPC.ai[0])
            {
                case 0:
                    if (!onGround)
                    {
                        return;
                    }

                    // So usa a lingua se o jogador esta na mesma altura e com caminho livre.
                    if (Math.Abs(dx) <= TongueReach
                        && Math.Abs(dy) <= 70f
                        && Collision.CanHitLine(NPC.Center, 1, 1, player.Center, 1, 1))
                    {
                        FacePlayer(player);
                        NPC.velocity.X *= 0.6f;
                        NPC.ai[0] = 1f;
                        NPC.ai[1] = 25f;
                        NPC.ai[2] = 0f;
                        NPC.ai[3] = NPC.direction;
                        NPC.netUpdate = true;
                        return;
                    }

                    WalkGround(player, 0.9f, 0.06f);
                    break;

                case 1:
                    // Para e prepara a lingua. O jogador tem tempo para perceber.
                    NPC.velocity.X *= 0.7f;
                    FacePlayer(player);
                    NPC.ai[1] -= 1f;

                    if (NPC.ai[1] <= 0f)
                    {
                        NPC.ai[0] = 2f;
                        NPC.ai[1] = 12f;
                        NPC.netUpdate = true;
                    }
                    break;

                case 2:
                {
                    // Lingua sai reta para a frente e volta. Nao passa por parede.
                    NPC.velocity.X *= 0.7f;
                    int step = 12 - (int)NPC.ai[1];
                    float reached = TongueReach * (step + 1) / 12f;
                    Vector2 start = NPC.Center;
                    Vector2 end = start + new Vector2(NPC.ai[3] * reached, 0f);

                    for (int i = 0; i < 10; i++)
                    {
                        Vector2 pos = Vector2.Lerp(start, end, i / 9f);
                        Dust dust = Dust.NewDustDirect(pos - new Vector2(4f), 8, 8, DustID.Grass, 0f, 0f, 120, default, 0.9f);
                        dust.noGravity = true;
                    }

                    // Acerta uma vez, quando a lingua esta toda esticada.
                    if (NPC.ai[2] == 0f && NPC.ai[1] == 1f)
                    {
                        bool inFront = Math.Sign(dx) == (int)NPC.ai[3];
                        bool inReach = Math.Abs(dx) <= TongueReach && Math.Abs(dy) <= 42f;

                        if (inFront && inReach && Collision.CanHitLine(NPC.Center, 1, 1, player.Center, 1, 1))
                        {
                            NPC.ai[2] = 1f;

                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                player.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), NPC.damage, (int)NPC.ai[3]);
                            }
                        }
                    }

                    NPC.ai[1] -= 1f;

                    if (NPC.ai[1] <= 0f)
                    {
                        NPC.ai[0] = 3f;
                        NPC.ai[1] = 40f;
                        NPC.netUpdate = true;
                    }
                    break;
                }

                case 3:
                    // Puxa o jogador ate a frente da ra, sem encostar nela.
                    NPC.velocity.X *= 0.7f;

                    if (NPC.ai[2] == 1f)
                    {
                        Vector2 stop = NPC.Center + new Vector2(NPC.ai[3] * PullGap, 0f);
                        Vector2 toStop = stop - player.Center;

                        if (toStop.Length() > 8f)
                        {
                            player.velocity.X = Math.Sign(toStop.X) * 6.5f;
                        }
                        else
                        {
                            NPC.ai[2] = 0f;
                        }
                    }

                    NPC.ai[1] -= 1f;

                    if (NPC.ai[1] <= 0f)
                    {
                        NPC.ai[0] = 4f;
                        NPC.ai[1] = 30f;
                        NPC.ai[2] = 0f;
                        NPC.netUpdate = true;
                    }
                    break;

                case 4:
                    // Parada: da tempo para o jogador sair.
                    NPC.velocity.X *= 0.7f;
                    NPC.ai[1] -= 1f;

                    if (NPC.ai[1] <= 0f)
                    {
                        NPC.ai[0] = 5f;
                        NPC.ai[1] = 22f;
                        NPC.netUpdate = true;
                    }
                    break;

                case 5:
                    // Agacha antes de pular.
                    NPC.velocity.X *= 0.7f;
                    FacePlayer(player);
                    NPC.ai[1] -= 1f;

                    if (NPC.ai[1] <= 0f && onGround)
                    {
                        NPC.ai[0] = 6f;
                        NPC.ai[1] = 0f;
                        NPC.velocity = new Vector2(NPC.direction * 3.0f, -5.2f);
                        NPC.netUpdate = true;
                    }
                    break;

                case 6:
                    // No ar: cai e volta a andar quando toca o chao.
                    NPC.ai[1] += 1f;

                    if (onGround && NPC.ai[1] > 5f)
                    {
                        NPC.ai[0] = 0f;
                        NPC.ai[1] = 0f;
                        NPC.netUpdate = true;
                    }
                    break;
            }
        }
    }
}

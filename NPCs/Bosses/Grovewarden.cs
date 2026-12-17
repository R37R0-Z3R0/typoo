using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Buffs.Debuffs;
using Pelolelo.Common.Bosses;
using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Bosses;

namespace Pelolelo.NPCs.Bosses
{
    public class Grovewarden : ModNPC
    {
        // ----- Sprite -----
        // A imagem Grovewarden.png tem 60 x 450 = 6 quadros de 60 x 75.
        private const int FrameWidth = 60;
        private const int FrameHeight = 75;
        private const int FrameCount = 6;
        private const int ChaseTicksPerFrame = 10;

        // Textura da animacao de entrada (6 quadros de 128 x 128).
        private const int IntroFrameWidth = 128;
        private const int IntroFrameHeight = 128;
        private const string IntroTexture =
            "Pelolelo/Assets/NPCs/Bosses/GrovewardenIntro";

        // ----- Estados (guardados em NPC.ai[0]) -----
        // StateSpawn = 0 porque o jogo cria NPCs com ai[0] = 0.
        private const int StateSpawn = 0;
        private const int StateChase = 1;
        private const int StateRootSnare = 2;
        private const int StateAcornRain = 3;
        private const int StateLeafStorm = 4;
        private const int StateBurrow = 5;
        private const int StatePhaseRoar = 6;
        private const int StateDespawn = 7;
        private const int StateTeleport = 8;

        // ----- Tempos (em frames; 60 frames = 1 segundo) -----
        private const int SpawnRiseDuration = 150;
        private const int IntroRoarDuration = 90;
        private const int SpawnTotalDuration =
            SpawnRiseDuration + IntroRoarDuration;
        private const int AttackCooldown = 150;
        private const int PhaseTwoAttackCooldown = 120;
        private const int BurrowCooldown = 300;
        private const int PhaseTwoBurrowCooldown = 240;
        private const int BurrowSinkDuration = 36;
        private const int BurrowHiddenDuration = 20;
        private const int BurrowRiseDuration = 42;
        private const int BurrowDuration =
            BurrowSinkDuration + BurrowHiddenDuration + BurrowRiseDuration;
        private const int RootSnareCastTime = 30;
        private const int RootSnareDuration = 150;
        private const int RootSnarePlayerDuration = 35;
        private const int AcornRainDuration = 120;
        private const int LeafStormDuration = 120;
        private const int PhaseRoarDuration = 90;
        private const int DespawnDuration = 60;
        private const int TeleportFadeOutDuration = 30;
        private const int TeleportHiddenDuration = 24;
        private const int TeleportFadeInDuration = 30;
        private const int TeleportDuration =
            TeleportFadeOutDuration + TeleportHiddenDuration + TeleportFadeInDuration;
        private const int TeleportBlockedTicks = 150;
        private const int TeleportCooldownTicks = 300;

        // ----- Distâncias (em pixels; 16 pixels = 1 bloco) -----
        private const float WalkSpeed = 1.6f;
        private const float ChaseStopDistance = 220f;
        private const float SnareStopDistance = 176f;
        private const float TooFarDistance = 700f;
        private const float AboveHeight = 160f;
        private const float BelowHeight = 160f;
        private const float RootSnareDistance = 460f;
        private const float LeafSightRange = 680f;
        private const float BurrowPredictTicks = 42f;
        private const float PhaseTwoLifeRatio = 0.4f;
        private const float IntroShakeStrength = 12f;
        private const float IntroSpawnSideDistance = 360f;

        public override string Texture =>
            "Pelolelo/Assets/NPCs/Bosses/Grovewarden";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = FrameCount;
            NPCID.Sets.MPAllowedEnemies[NPC.type] = true;
        }

        public override void SetDefaults()
        {
            NPC.scale = 2f;
            NPC.width = 60;
            NPC.height = 90;
            NPC.damage = 14;
            NPC.defense = 4;
            NPC.lifeMax = 950;
            NPC.knockBackResist = 0f;
            NPC.value = Item.buyPrice(gold: 2);

            // -1 = a IA e escrita por nos, no metodo AI().
            NPC.aiStyle = -1;
            NPC.boss = true;
            NPC.noGravity = false;      // cai e fica no chao
            NPC.noTileCollide = false;  // colide com os blocos

            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath6;
            Music = MusicID.Boss1;

            // Todo Grovewarden nasce no estado de entrada (cutscene).
            NPC.ai[0] = StateSpawn;
            NPC.alpha = 255;
            NPC.dontTakeDamage = true;
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            // Durante o rugido, o sumico e o desaparecimento ele nao causa dano.
            return NPC.ai[0] != StateSpawn
                && NPC.ai[0] != StateBurrow
                && NPC.ai[0] != StatePhaseRoar
                && NPC.ai[0] != StateDespawn
                && NPC.ai[0] != StateTeleport;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LivingBark>(), 1, 10, 25));
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            // Primeiro estado: ele sobe do chao enquanto a camera foca nele.
            if ((int)NPC.ai[0] == StateSpawn)
            {
                SpawnFromGround(player);
                return;
            }

            // Se ja esta desaparecendo, so continua a descida.
            if ((int)NPC.ai[0] == StateDespawn)
            {
                DespawnIntoGround();
                return;
            }

            // De dia, ou se o jogador morreu/saiu, o boss vai embora.
            if (!Main.dayTime || !player.active || player.dead)
            {
                StartDespawn();
                DespawnIntoGround();
                return;
            }

            // Entra na fase 2 quando a vida chega a 40%.
            if (ShouldEnterPhaseTwo())
            {
                StartPhaseTwoRoar();
            }

            // Gravidade. So nao vale durante o teleporte (noGravity = true).
            // O boss nunca pula porque nada aqui deixa velocity.Y negativo.
            if (!NPC.noGravity)
            {
                NPC.velocity.Y += 0.4f;
            }

            Lighting.AddLight(NPC.Center, 0.18f, 0.34f, 0.08f);
            NPC.spriteDirection = player.Center.X >= NPC.Center.X ? 1 : -1;

            switch ((int)NPC.ai[0])
            {
                case StateSpawn:
                    SpawnFromGround(player);
                    break;
                case StateRootSnare:
                    RootSnareAttack(player);
                    break;
                case StateAcornRain:
                    AcornRainAttack(player);
                    break;
                case StateLeafStorm:
                    LeafStormAttack(player);
                    break;
                case StateBurrow:
                    BurrowAndEmerge(player);
                    break;
                case StatePhaseRoar:
                    PhaseTwoRoar();
                    break;
                case StateTeleport:
                    TeleportToPlayer(player);
                    break;
                default:
                    ChaseAndChooseAttack(player);
                    break;
            }
        }

        // ---------------------------------------------------------------
        // Entrada do boss (cutscene de camera)
        // ---------------------------------------------------------------

        private void SpawnFromGround(Player player)
        {
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.velocity = Vector2.Zero;

            // Na primeira atualizacao, escolhe um ponto no chao ao lado do jogador.
            if (NPC.localAI[0] == 0f)
            {
                NPC.Center = FindIntroSpawnCenter(player);
                NPC.alpha = 255;
                NPC.localAI[0] = 1f;
                NPC.netUpdate = true;
            }

            NPC.ai[1] += 1f;

            float shakeStrength = 0f;

            if (NPC.ai[1] > SpawnRiseDuration)
            {
                float roarProgress = MathHelper.Clamp(
                    (NPC.ai[1] - SpawnRiseDuration) / (float)IntroRoarDuration,
                    0f,
                    1f
                );
                shakeStrength = MathHelper.Lerp(IntroShakeStrength, 0f, roarProgress);
            }

            // A camera segue o boss durante toda a entrada.
            // Depois que SpawnTotalDuration passa, ela volta sozinha para o jogador.
            BossIntroCamera.FocusOnBoss(
                NPC,
                (int)NPC.ai[1],
                SpawnTotalDuration,
                shakeStrength
            );

            PlayIntroEffects();

            // Fica visivel aos poucos enquanto sobe.
            float riseProgress = MathHelper.Clamp(
                NPC.ai[1] / SpawnRiseDuration,
                0f,
                1f
            );
            NPC.alpha = (int)MathHelper.Lerp(255f, 0f, riseProgress);

            if (NPC.ai[1] >= SpawnTotalDuration)
            {
                NPC.alpha = 0;
                NPC.dontTakeDamage = false;
                NPC.noGravity = false;
                NPC.noTileCollide = false;
                NPC.localAI[0] = 0f;
                NPC.localAI[2] = 0f;
                NPC.ai[3] = 0f;
                ReturnToChase();
                NPC.netUpdate = true;
            }
        }

        private Vector2 FindIntroSpawnCenter(Player player)
        {
            float direction = player.direction == 0 ? 1f : player.direction;
            float offsetX = direction * IntroSpawnSideDistance;

            if (TryFindGroundAt(player.Center.X + offsetX, player, out Vector2 center))
            {
                return center;
            }

            if (TryFindGroundAt(player.Center.X - offsetX, player, out center))
            {
                return center;
            }

            return new Vector2(
                player.Center.X + offsetX,
                player.Bottom.Y - NPC.height / 2f
            );
        }

        private bool TryFindGroundAt(float worldX, Player player, out Vector2 center)
        {
            int tileX = (int)MathHelper.Clamp(worldX / 16f, 20f, Main.maxTilesX - 20f);
            int startY = (int)MathHelper.Clamp(
                player.Bottom.Y / 16f - 10f,
                20f,
                Main.maxTilesY - 20f
            );
            int endY = (int)MathHelper.Clamp(startY + 70, 20, Main.maxTilesY - 20);

            for (int tileY = startY; tileY < endY; tileY++)
            {
                if (WorldGen.InWorld(tileX, tileY) && WorldGen.SolidTile(tileX, tileY))
                {
                    center = new Vector2(
                        tileX * 16f + 8f,
                        tileY * 16f - NPC.height / 2f
                    );
                    return true;
                }
            }

            center = Vector2.Zero;
            return false;
        }

        private void PlayIntroEffects()
        {
            SpawnGroundDust(5);

            bool inRoar = NPC.ai[1] > SpawnRiseDuration
                && NPC.ai[1] <= SpawnTotalDuration;

            if (inRoar && (NPC.ai[1] - SpawnRiseDuration) % 30f == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SoundEngine.PlaySound(SoundID.NPCDeath6, NPC.Center);
            }

            if (inRoar && NPC.ai[1] % 4f == 0f)
            {
                Dust dust = Dust.NewDustDirect(
                    NPC.position,
                    NPC.width,
                    NPC.height,
                    DustID.Grass,
                    Main.rand.NextFloat(-3f, 3f),
                    Main.rand.NextFloat(-4f, -1f),
                    120,
                    default,
                    1.4f
                );
                dust.noGravity = true;
            }
        }

        // ---------------------------------------------------------------
        // Perseguir, teleportar e escolher o proximo ataque
        // ---------------------------------------------------------------

        private void ChaseAndChooseAttack(Player player)
        {
            NPC.noGravity = false;
            NPC.noTileCollide = false;

            float speedMultiplier = IsPhaseTwo() ? 1.25f : 1f;
            MoveTowardPlayer(player, ChaseStopDistance, speedMultiplier);

            NPC.ai[1] += 1f; // cronometro do proximo ataque
            NPC.ai[3] += 1f; // cronometro da escavacao
            NPC.localAI[3] += 1f; // cronometro do teleporte

            // Se realmente nao tem como chegar no jogador (parede, buraco,
            // longe demais), espera um tempo e teleporta, como o King Slime.
            if (NPC.localAI[3] >= TeleportCooldownTicks && IsStuckFromPlayer(player))
            {
                NPC.localAI[2] += 1f;

                if (NPC.localAI[2] >= TeleportBlockedTicks)
                {
                    StartTeleport();
                    return;
                }
            }
            else
            {
                NPC.localAI[2] = 0f;
            }

            // Regras da escavacao: longe, acima, abaixo, ou preso no chao.
            if (ShouldBurrow(player))
            {
                StartBurrow();
                return;
            }

            if (NPC.ai[1] >= CurrentAttackCooldown())
            {
                StartNextAttack(player);
            }
        }

        private void MoveTowardPlayer(Player player, float stopDistance, float speedMultiplier)
        {
            float direction = player.Center.X >= NPC.Center.X ? 1f : -1f;
            float distanceX = Math.Abs(player.Center.X - NPC.Center.X);
            float desiredSpeed = 0f;

            if (distanceX > stopDistance)
            {
                desiredSpeed = direction * WalkSpeed * speedMultiplier;
            }

            // Lerp deixa a velocidade mudar suave, sem trancos.
            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, desiredSpeed, 0.06f);
        }

        private bool HasClearLineToPlayer(Player player)
        {
            return Collision.CanHitLine(
                NPC.position,
                NPC.width,
                NPC.height,
                player.position,
                player.width,
                player.height
            );
        }

        private bool IsStuckFromPlayer(Player player)
        {
            if (HasClearLineToPlayer(player))
            {
                return false;
            }

            bool blockedOnGround = NPC.collideX && Math.Abs(NPC.velocity.Y) < 0.5f;
            bool playerTooFar = NPC.Distance(player.Center) > TooFarDistance;
            bool playerFarVertically =
                Math.Abs(player.Center.Y - NPC.Center.Y) > 280f;

            return blockedOnGround || playerTooFar || playerFarVertically;
        }

        private void StartTeleport()
        {
            NPC.ai[0] = StateTeleport;
            NPC.ai[1] = 0f;
            NPC.ai[3] = 0f;
            NPC.localAI[2] = 0f;
            NPC.localAI[3] = 0f;
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            SpawnGroundDust(8, true);
            SoundEngine.PlaySound(SoundID.Grass, NPC.Center);
            NPC.netUpdate = true;
        }

        private void TeleportToPlayer(Player player)
        {
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;

            NPC.ai[1] += 1f;

            if (NPC.ai[1] <= TeleportFadeOutDuration)
            {
                // Fase 1: some devagar.
                float progress = NPC.ai[1] / TeleportFadeOutDuration;
                NPC.alpha = (int)MathHelper.Lerp(0f, 255f, progress);
                SpawnGroundDust(4);
            }
            else if (NPC.ai[1] <= TeleportFadeOutDuration + TeleportHiddenDuration)
            {
                // Fase 2: fica invisivel e reaparece perto do jogador.
                if (NPC.ai[1] == TeleportFadeOutDuration + 1)
                {
                    NPC.Center = FindTeleportCenter(player);
                    SpawnGroundDust(14, true);
                    SoundEngine.PlaySound(SoundID.Grass, NPC.Center);
                    NPC.netUpdate = true;
                }

                NPC.alpha = 255;
            }
            else
            {
                // Fase 3: volta a ficar visivel devagar.
                if (NPC.ai[1] == TeleportFadeOutDuration + TeleportHiddenDuration + 1)
                {
                    SpawnGroundDust(10, true);
                }

                float elapsed =
                    NPC.ai[1] - TeleportFadeOutDuration - TeleportHiddenDuration;
                float progress = MathHelper.Clamp(
                    elapsed / TeleportFadeInDuration,
                    0f,
                    1f
                );
                NPC.alpha = (int)MathHelper.Lerp(255f, 0f, progress);
            }

            if (NPC.ai[1] >= TeleportDuration)
            {
                NPC.alpha = 0;
                NPC.dontTakeDamage = false;
                NPC.noGravity = false;
                NPC.noTileCollide = false;
                NPC.localAI[2] = 0f;
                ReturnToChase();
            }
        }

        private Vector2 FindTeleportCenter(Player player)
        {
            // Procura um chao solido perto do jogador com espaco livre
            // para o corpo do boss, mesmo que seja dentro de um abrigo.
            int playerTileX = (int)(player.Center.X / 16f);
            int playerTileY = (int)(player.Bottom.Y / 16f);
            int[] columnOffsets = { -10, 10, -14, 14, -7, 7, -18, 18, -22, 22 };

            for (int i = 0; i < columnOffsets.Length; i++)
            {
                int tileX = playerTileX + columnOffsets[i];

                if (tileX < 20 || tileX > Main.maxTilesX - 21)
                {
                    continue;
                }

                for (int dy = -4; dy <= 4; dy++)
                {
                    int tileY = playerTileY + dy;

                    if (tileY < 20 || tileY > Main.maxTilesY - 30)
                    {
                        continue;
                    }

                    if (!WorldGen.SolidTile(tileX, tileY))
                    {
                        continue;
                    }

                    Vector2 candidate = new Vector2(
                        tileX * 16f + 8f,
                        tileY * 16f - NPC.height / 2f
                    );
                    Vector2 topLeft = candidate - new Vector2(
                        NPC.width / 2f,
                        NPC.height / 2f
                    );

                    if (Collision.SolidCollision(topLeft, NPC.width, NPC.height))
                    {
                        continue;
                    }

                    return candidate;
                }
            }

            // Se nao cabe em lugar nenhum, aparece ao lado do jogador.
            float side = player.direction == 0 ? 1f : player.direction;
            return new Vector2(
                player.Center.X + side * 12f * 16f,
                player.Bottom.Y - NPC.height / 2f
            );
        }

        private bool ShouldBurrow(Player player)
        {
            if (NPC.ai[3] < CurrentBurrowCooldown())
            {
                return false;
            }

            float distanceX = Math.Abs(player.Center.X - NPC.Center.X);
            float differenceY = player.Center.Y - NPC.Center.Y;

            bool playerIsFar = distanceX > TooFarDistance;
            bool playerIsAbove = differenceY < -AboveHeight;
            bool playerIsBelow = differenceY > BelowHeight;
            bool isBlocked = NPC.collideX && NPC.velocity.Y == 0f;

            return playerIsFar || playerIsAbove || playerIsBelow || isBlocked;
        }

        private void StartBurrow()
        {
            NPC.ai[0] = StateBurrow;
            NPC.ai[1] = 0f;
            NPC.ai[3] = 0f;
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.netUpdate = true;
        }

        private void BurrowAndEmerge(Player player)
        {
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;

            NPC.ai[1] += 1f;

            if (NPC.ai[1] <= BurrowSinkDuration)
            {
                // Fase 1: afunda e fica transparente.
                float progress = NPC.ai[1] / BurrowSinkDuration;
                NPC.alpha = (int)MathHelper.Lerp(0f, 255f, progress);
                SpawnGroundDust(5);
            }
            else if (NPC.ai[1] == BurrowSinkDuration + 1)
            {
                // Fase 2: some e reaparece perto do jogador.
                NPC.Center = FindBurrowCenter(player);
                NPC.alpha = 255;
                SpawnGroundDust(14, true);
                SoundEngine.PlaySound(SoundID.Grass, NPC.Center);
                NPC.netUpdate = true;
            }
            else if (NPC.ai[1] > BurrowSinkDuration + BurrowHiddenDuration)
            {
                // Fase 3: sobe do chao e volta a ficar visivel.
                float elapsed = NPC.ai[1] - BurrowSinkDuration - BurrowHiddenDuration;
                float progress = MathHelper.Clamp(elapsed / BurrowRiseDuration, 0f, 1f);
                NPC.alpha = (int)MathHelper.Lerp(255f, 0f, progress);
                SpawnGroundDust(5);
            }

            if (NPC.ai[1] >= BurrowDuration)
            {
                NPC.alpha = 0;
                NPC.dontTakeDamage = false;
                NPC.noGravity = false;
                NPC.noTileCollide = false;
                ReturnToChase();
            }
        }

        private Vector2 FindBurrowCenter(Player player)
        {
            // Preve para onde o jogador vai andando.
            float direction = player.Center.X >= NPC.Center.X ? 1f : -1f;

            if (player.velocity.X > 0.4f)
            {
                direction = 1f;
            }
            else if (player.velocity.X < -0.4f)
            {
                direction = -1f;
            }

            float predictedX =
                player.Center.X + player.velocity.X * BurrowPredictTicks + direction * 96f;

            int tileX = (int)MathHelper.Clamp(predictedX / 16f, 20f, Main.maxTilesX - 20f);
            int startY = (int)MathHelper.Clamp(player.Bottom.Y / 16f - 8f, 20f, Main.maxTilesY - 20f);
            int endY = (int)MathHelper.Clamp(startY + 45, 20, Main.maxTilesY - 20);

            // Procura o primeiro bloco solido abaixo do jogador.
            for (int tileY = startY; tileY < endY; tileY++)
            {
                if (WorldGen.InWorld(tileX, tileY) && WorldGen.SolidTile(tileX, tileY))
                {
                    return new Vector2(tileX * 16f + 8f, tileY * 16f - NPC.height / 2f);
                }
            }

            return new Vector2(predictedX, player.Bottom.Y - NPC.height / 2f);
        }

        private void StartNextAttack(Player player)
        {
            NPC.ai[1] = 0f;
            NPC.velocity.X *= 0.35f;

            // Rodizio de ataques: o ataque de bolotas sempre aparece,
            // mesmo quando o jogador esta no chao.
            NPC.localAI[1] += 1f;
            bool forceAcornRain = ((int)NPC.localAI[1] % 3) == 0;

            if (PlayerIsAbove(player) || forceAcornRain)
            {
                NPC.ai[0] = StateAcornRain;
            }
            else if (IsPhaseTwo() && PlayerIsInLeafSight(player))
            {
                NPC.ai[0] = StateLeafStorm;
            }
            else if (NPC.Distance(player.Center) >= RootSnareDistance)
            {
                NPC.ai[0] = StateRootSnare;
            }
            else if (PlayerIsInLeafSight(player))
            {
                NPC.ai[0] = StateLeafStorm;
            }
            else
            {
                NPC.ai[0] = StateRootSnare;
            }

            NPC.netUpdate = true;
        }

        private void ReturnToChase()
        {
            NPC.ai[0] = StateChase;
            NPC.ai[1] = 0f;
            NPC.localAI[2] = 0f;
            NPC.netUpdate = true;
        }

        // ---------------------------------------------------------------
        // Ataques
        // ---------------------------------------------------------------

        private void RootSnareAttack(Player player)
        {
            // O boss continua andando ate o jogador preso.
            float speedMultiplier = IsPhaseTwo() ? 1.25f : 1f;
            MoveTowardPlayer(player, SnareStopDistance, speedMultiplier);

            NPC.ai[1] += 1f;

            if (NPC.ai[1] == RootSnareCastTime)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    // Prende o jogador no chao.
                    player.AddBuff(
                        ModContent.BuffType<GroveVineRooted>(),
                        RootSnarePlayerDuration
                    );

                    // Cria a vinha que aparece no pe do jogador e puxa ele ate o boss.
                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        player.Bottom - new Vector2(0f, 24f),
                        Vector2.Zero,
                        ModContent.ProjectileType<GroveVineGrip>(),
                        0,
                        0f,
                        Main.myPlayer,
                        player.whoAmI,
                        NPC.whoAmI
                    );
                }

                SoundEngine.PlaySound(SoundID.Grass, NPC.Center);
            }

            if (NPC.ai[1] >= RootSnareDuration)
            {
                ReturnToChase();
            }
        }

        private void AcornRainAttack(Player player)
        {
            NPC.velocity.X *= 0.82f;
            NPC.ai[1] += 1f;

            int volleyInterval = IsPhaseTwo() ? 22 : 26;

            if (Main.netMode != NetmodeID.MultiplayerClient
                && NPC.ai[1] % volleyInterval == 0f)
            {
                for (int i = -2; i <= 2; i++)
                {
                    Vector2 spawnPosition = FindAcornSpawnPosition(player, i);
                    Vector2 velocity = new Vector2(
                        Main.rand.NextFloat(-0.8f, 0.8f),
                        Main.rand.NextFloat(6.5f, 8.2f)
                    );

                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        spawnPosition,
                        velocity,
                        ModContent.ProjectileType<GroveAcorn>(),
                        IsPhaseTwo() ? 10 : 8,
                        1.5f,
                        Main.myPlayer
                    );
                }
            }

            if (NPC.ai[1] >= AcornRainDuration)
            {
                ReturnToChase();
            }
        }

        private Vector2 FindAcornSpawnPosition(Player player, int index)
        {
            // Escolhe um tile de ar acima do jogador para a bolota nascer visivel,
            // mesmo quando ele esta embaixo de um teto ou dentro de uma caverna.
            float offsetX = index * 48f + Main.rand.NextFloat(-12f, 12f);
            int targetX = (int)((player.Center.X + offsetX) / 16f);
            int startTileY = (int)((player.Center.Y - 430f) / 16f);
            int playerTileY = (int)(player.Center.Y / 16f);
            int maxTileY = playerTileY - 8;

            targetX = (int)MathHelper.Clamp(targetX, 20, Main.maxTilesX - 20);
            startTileY = (int)MathHelper.Clamp(startTileY, 20, Main.maxTilesY - 20);

            if (maxTileY < 20)
            {
                maxTileY = 20;
            }

            int spawnTileY = -1;

            for (int tileY = startTileY; tileY <= maxTileY; tileY++)
            {
                if (!WorldGen.InWorld(targetX, tileY, 5))
                {
                    continue;
                }

                if (!Framing.GetTileSafely(targetX, tileY).HasTile)
                {
                    spawnTileY = tileY;
                    break;
                }
            }

            if (spawnTileY < 0)
            {
                spawnTileY = (int)MathHelper.Clamp(playerTileY - 16, 20, Main.maxTilesY - 20);
            }

            return new Vector2(targetX * 16f + 8f, spawnTileY * 16f);
        }

        private void LeafStormAttack(Player player)
        {
            NPC.velocity.X *= 0.9f;
            NPC.ai[1] += 1f;

            int volleyInterval = IsPhaseTwo() ? 20 : 24;

            if (Main.netMode != NetmodeID.MultiplayerClient
                && NPC.ai[1] % volleyInterval == 0f)
            {
                Vector2 toPlayer = SafeDirection(player.Center - NPC.Center);

                for (int i = -2; i <= 2; i++)
                {
                    Vector2 velocity =
                        toPlayer.RotatedBy(MathHelper.ToRadians(i * 10f)) * 5.5f;

                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        NPC.Center + new Vector2(0f, -35f),
                        velocity,
                        ModContent.ProjectileType<GroveLeafShard>(),
                        IsPhaseTwo() ? 8 : 6,
                        1f,
                        Main.myPlayer
                    );
                }
            }

            if (NPC.ai[1] >= LeafStormDuration)
            {
                ReturnToChase();
            }
        }

        // ---------------------------------------------------------------
        // Fase 2 e desaparecimento
        // ---------------------------------------------------------------

        private void StartPhaseTwoRoar()
        {
            NPC.ai[0] = StatePhaseRoar;
            NPC.ai[1] = 0f;
            NPC.ai[2] = 2f; // marca que a fase 2 comecou
            NPC.ai[3] = 0f;
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.netUpdate = true;
        }

        private void PhaseTwoRoar()
        {
            NPC.velocity.X *= 0.8f;
            NPC.ai[1] += 1f;

            if (NPC.ai[1] % 30f == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SoundEngine.PlaySound(SoundID.NPCDeath6, NPC.Center);
            }

            if (NPC.ai[1] % 4f == 0f)
            {
                Dust dust = Dust.NewDustDirect(
                    NPC.position,
                    NPC.width,
                    NPC.height,
                    DustID.Grass,
                    Main.rand.NextFloat(-4f, 4f),
                    Main.rand.NextFloat(-5f, -1f),
                    100,
                    default,
                    1.6f
                );
                dust.noGravity = true;
            }

            if (NPC.ai[1] >= PhaseRoarDuration)
            {
                NPC.dontTakeDamage = false;
                ReturnToChase();
            }
        }

        private void StartDespawn()
        {
            NPC.ai[0] = StateDespawn;
            NPC.ai[1] = 0f;
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.netUpdate = true;
        }

        private void DespawnIntoGround()
        {
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;

            NPC.ai[1] += 1f;
            float progress = MathHelper.Clamp(NPC.ai[1] / DespawnDuration, 0f, 1f);
            NPC.alpha = (int)MathHelper.Lerp(0f, 255f, progress);
            SpawnGroundDust(6);

            if (NPC.ai[1] >= DespawnDuration)
            {
                // Some em todos os lados (single player, servidor e clientes).
                NPC.active = false;
            }
        }

        // ---------------------------------------------------------------
        // Animacao
        // ---------------------------------------------------------------

        public override bool PreDraw(
            SpriteBatch spriteBatch,
            Vector2 screenPos,
            Color drawColor)
        {
            // Na entrada, usa a textura propria (GrovewardenIntro.png).
            // Nos outros estados, o desenho normal do jogo cuida de tudo.
            if ((int)NPC.ai[0] != StateSpawn)
            {
                return true;
            }

            Texture2D texture = ModContent.Request<Texture2D>(IntroTexture).Value;
            SpriteEffects effects = NPC.spriteDirection == 1
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;
            Vector2 origin = new Vector2(IntroFrameWidth / 2f, IntroFrameHeight / 2f);

            spriteBatch.Draw(
                texture,
                NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY),
                NPC.frame,
                NPC.GetAlpha(drawColor),
                NPC.rotation,
                origin,
                NPC.scale,
                effects,
                0f
            );

            return false;
        }

        public override void FindFrame(int frameHeight)
        {
            // Entrada: passa pelos quadros durante a subida e segura o ultimo no rugido.
            if (NPC.ai[0] == StateSpawn)
            {
                int spawnFrame = (int)MathHelper.Clamp(
                    NPC.ai[1] / SpawnRiseDuration * FrameCount,
                    0f,
                    FrameCount - 1
                );
                NPC.frame = new Rectangle(
                    0,
                    spawnFrame * IntroFrameHeight,
                    IntroFrameWidth,
                    IntroFrameHeight
                );
                return;
            }

            // Sumindo, enterrado ou teleportando: fica no primeiro quadro.
            if (NPC.ai[0] == StateBurrow
                || NPC.ai[0] == StateDespawn
                || NPC.ai[0] == StateTeleport)
            {
                NPC.frame = new Rectangle(0, 0, FrameWidth, FrameHeight);
                return;
            }

            NPC.frameCounter += 1;

            if (NPC.ai[0] == StateChase)
            {
                int chaseFrame =
                    (int)(NPC.frameCounter / (float)ChaseTicksPerFrame) % FrameCount;
                NPC.frame = new Rectangle(0, chaseFrame * FrameHeight, FrameWidth, FrameHeight);
                return;
            }

            // Ataques e rugido: anima um pouco mais rapido.
            int attackFrame = (int)(NPC.frameCounter / 8f) % FrameCount;
            NPC.frame = new Rectangle(0, attackFrame * FrameHeight, FrameWidth, FrameHeight);
        }

        // ---------------------------------------------------------------
        // Funcoes auxiliares
        // ---------------------------------------------------------------

        private bool IsPhaseTwo()
        {
            return NPC.ai[2] == 2f;
        }

        private int CurrentAttackCooldown()
        {
            return IsPhaseTwo() ? PhaseTwoAttackCooldown : AttackCooldown;
        }

        private int CurrentBurrowCooldown()
        {
            return IsPhaseTwo() ? PhaseTwoBurrowCooldown : BurrowCooldown;
        }

        private bool ShouldEnterPhaseTwo()
        {
            return !IsPhaseTwo()
                && (int)NPC.ai[0] != StateSpawn
                && (int)NPC.ai[0] != StateBurrow
                && (int)NPC.ai[0] != StateDespawn
                && (int)NPC.ai[0] != StateTeleport
                && NPC.life <= NPC.lifeMax * PhaseTwoLifeRatio;
        }

        private bool PlayerIsAbove(Player player)
        {
            return player.Center.Y < NPC.Center.Y - AboveHeight
                && Math.Abs(player.Center.X - NPC.Center.X) < 520f;
        }

        private bool PlayerIsInLeafSight(Player player)
        {
            return NPC.Distance(player.Center) <= LeafSightRange
                && Math.Abs(player.Center.Y - NPC.Center.Y) < 260f
                && Collision.CanHitLine(
                    NPC.position,
                    NPC.width,
                    NPC.height,
                    player.position,
                    player.width,
                    player.height
                );
        }

        private static Vector2 SafeDirection(Vector2 vector)
        {
            if (vector.LengthSquared() < 0.001f)
            {
                return Vector2.UnitY;
            }

            vector.Normalize();
            return vector;
        }

        private void SpawnGroundDust(int dustCount, bool force = false)
        {
            if (!force && NPC.ai[1] % 7 != 0)
            {
                return;
            }

            for (int i = 0; i < dustCount; i++)
            {
                Dust.NewDust(
                    NPC.Bottom - new Vector2(NPC.width / 2f, 12f),
                    NPC.width,
                    18,
                    DustID.Dirt,
                    Main.rand.NextFloat(-2f, 2f),
                    Main.rand.NextFloat(-2.5f, -0.3f)
                );
            }
        }
    }
}

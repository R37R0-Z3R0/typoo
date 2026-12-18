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
    // Boss Grovewarden. Codigo reescrito do zero: anda, pula obstaculos,
    // ataca em rodizio, cava quando o jogador some e teleporta se ficar preso.
    public class Grovewarden : ModNPC
    {
        // ----- Sprite principal -----
        // Grovewarden.png = 60 x 450 = 6 quadros de 60 x 75.
        private const int FrameWidth = 60;
        private const int FrameHeight = 75;
        private const int FrameCount = 6;
        private const int ChaseTicksPerFrame = 10;
        private const int AttackTicksPerFrame = 7;

        // ----- Sprite da entrada (cutscene) -----
        // GrovewardenIntro.png = 128 x 768 = 6 quadros de 128 x 128.
        private const int IntroFrameWidth = 128;
        private const int IntroFrameHeight = 128;
        private const string IntroTexture =
            "Pelolelo/Assets/NPCs/Bosses/GrovewardenIntro";

        // ----- Estados (NPC.ai[0]; 0 = valor inicial de um NPC novo) -----
        private const int StateSpawn = 0;
        private const int StateChase = 1;
        private const int StateRootSnare = 2;
        private const int StateAcornRain = 3;
        private const int StateLeafStorm = 4;
        private const int StateBurrow = 5;
        private const int StatePhaseRoar = 6;
        private const int StateDespawn = 7;
        private const int StateTeleport = 8;

        // ----- Tempos (60 frames = 1 segundo) -----
        private const int SpawnRiseDuration = 110;
        private const int SpawnRoarDuration = 60;
        private const int SpawnTotalDuration = SpawnRiseDuration + SpawnRoarDuration;

        private const int AttackCooldown = 150;
        private const int PhaseTwoAttackCooldown = 120;

        private const int RootSnareCastTime = 24;
        private const int RootSnareDuration = 130;
        private const int RootSnarePlayerDuration = 40;

        private const int AcornRainDuration = 110;
        private const int LeafStormDuration = 100;
        private const int PhaseRoarDuration = 70;
        private const int DespawnDuration = 45;

        private const int BurrowSinkDuration = 24;
        private const int BurrowHiddenDuration = 12;
        private const int BurrowRiseDuration = 30;
        private const int BurrowDuration =
            BurrowSinkDuration + BurrowHiddenDuration + BurrowRiseDuration;
        private const int BurrowCooldown = 300;
        private const int PhaseTwoBurrowCooldown = 240;

        private const int TeleportFadeOutDuration = 24;
        private const int TeleportHiddenDuration = 12;
        private const int TeleportFadeInDuration = 24;
        private const int TeleportDuration =
            TeleportFadeOutDuration + TeleportHiddenDuration + TeleportFadeInDuration;

        // ----- Numeros de movimento e distancia (16 px = 1 bloco) -----
        private const float WalkSpeed = 1.8f;
        private const float PhaseTwoSpeedMultiplier = 1.25f;
        private const float JumpSpeed = 8.6f;
        private const float MaxFallSpeed = 12f;
        private const float StopDistance = 190f;
        private const float SnareStopDistance = 150f;
        private const float FarDistance = 600f;
        private const float FarVerticalDistance = 220f;
        private const float RootSnareRange = 420f;
        private const float LeafRange = 620f;
        private const float PhaseTwoLifeRatio = 0.4f;
        private const float IntroSideDistance = 340f;

        public override string Texture =>
            "Pelolelo/Assets/NPCs/Bosses/Grovewarden";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = FrameCount;
            NPCID.Sets.MPAllowedEnemies[NPC.type] = true;
        }

        public override void SetDefaults()
        {
            // Sprite 60 x 75 com escala 1.6 = cerca de 96 x 120 na tela.
            NPC.scale = 1.6f;
            NPC.width = 64;
            NPC.height = 108;

            NPC.damage = 14;
            NPC.defense = 4;
            NPC.lifeMax = 950;
            NPC.knockBackResist = 0f;
            NPC.value = Item.buyPrice(gold: 2);

            NPC.aiStyle = -1;
            NPC.boss = true;
            NPC.noGravity = false;
            NPC.noTileCollide = false;

            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath6;
            Music = MusicID.Boss1;

            NPC.ai[0] = StateSpawn;
            NPC.alpha = 255;
            NPC.dontTakeDamage = true;
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            int state = (int)NPC.ai[0];

            return state != StateSpawn
                && state != StateBurrow
                && state != StatePhaseRoar
                && state != StateDespawn
                && state != StateTeleport;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LivingBark>(), 1, 10, 25));
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            // Gravidade propria (aiStyle = -1 nao aplica gravidade sozinho).
            if (NPC.noGravity)
            {
                NPC.velocity.Y *= 0.9f;
            }
            else if (NPC.velocity.Y < MaxFallSpeed)
            {
                NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y + 0.4f, -20f, MaxFallSpeed);
            }

            NPC.localAI[0] = 0f;

            switch ((int)NPC.ai[0])
            {
                case StateSpawn:
                    UpdateSpawn(player);
                    return;

                case StateDespawn:
                    UpdateDespawn();
                    return;
            }

            // De dia, ou se o jogador morreu/saiu, o boss vai embora.
            if (!Main.dayTime || !player.active || player.dead)
            {
                StartDespawn();
                return;
            }

            if (ShouldEnterPhaseTwo())
            {
                StartPhaseRoar();
            }

            Lighting.AddLight(NPC.Center, 0.18f, 0.34f, 0.08f);

            if (player.active && !player.dead)
            {
                NPC.spriteDirection = player.Center.X >= NPC.Center.X ? 1 : -1;
            }

            switch ((int)NPC.ai[0])
            {
                case StateRootSnare:
                    UpdateRootSnare(player);
                    break;

                case StateAcornRain:
                    UpdateAcornRain(player);
                    break;

                case StateLeafStorm:
                    UpdateLeafStorm(player);
                    break;

                case StateBurrow:
                    UpdateBurrow(player);
                    break;

                case StatePhaseRoar:
                    UpdatePhaseRoar();
                    break;

                case StateTeleport:
                    UpdateTeleport(player);
                    break;

                default:
                    UpdateChase(player);
                    break;
            }
        }

        // ---------------------------------------------------------------
        // Entrada do boss
        // ---------------------------------------------------------------

        private void UpdateSpawn(Player player)
        {
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.velocity = Vector2.Zero;
            NPC.alpha = 255;

            if (NPC.localAI[1] == 0f)
            {
                NPC.Center = FindSpawnPoint(player);
                NPC.localAI[1] = 1f;
                NPC.netUpdate = true;
            }

            NPC.ai[1] += 1f;

            float shake = 0f;

            if (NPC.ai[1] > SpawnRiseDuration)
            {
                float roarProgress = MathHelper.Clamp(
                    (NPC.ai[1] - SpawnRiseDuration) / (float)SpawnRoarDuration,
                    0f,
                    1f
                );
                shake = MathHelper.Lerp(10f, 0f, roarProgress);

                if ((NPC.ai[1] - SpawnRiseDuration) % 24f == 1f)
                {
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                }

                NPC.dontTakeDamage = false;
            }

            BossIntroCamera.FocusOnBoss(
                NPC,
                (int)NPC.ai[1],
                SpawnTotalDuration,
                shake
            );

            if (Main.rand.NextBool(2))
            {
                Dust dust = Dust.NewDustDirect(
                    NPC.position,
                    NPC.width,
                    NPC.height,
                    DustID.Grass,
                    Main.rand.NextFloat(-2f, 2f),
                    Main.rand.NextFloat(-3f, -1f),
                    120,
                    default,
                    1.3f
                );
                dust.noGravity = true;
            }

            if (NPC.ai[1] >= SpawnTotalDuration)
            {
                NPC.alpha = 0;
                NPC.dontTakeDamage = false;
                NPC.noGravity = false;
                NPC.noTileCollide = false;
                NPC.localAI[1] = 0f;
                NPC.velocity = Vector2.Zero;
                SetState(StateChase);
            }
        }

        private Vector2 FindSpawnPoint(Player player)
        {
            float side = player.direction == 0 ? 1f : player.direction;

            if (TryFindGround(player.Center.X + side * IntroSideDistance, player, out Vector2 point))
            {
                return point;
            }

            if (TryFindGround(player.Center.X - side * IntroSideDistance, player, out point))
            {
                return point;
            }

            return new Vector2(
                player.Center.X + side * IntroSideDistance,
                player.Bottom.Y - NPC.height / 2f
            );
        }

        private bool TryFindGround(float worldX, Player player, out Vector2 point)
        {
            int tileX = (int)MathHelper.Clamp(worldX / 16f, 20f, Main.maxTilesX - 20f);
            int startY = (int)MathHelper.Clamp(player.Bottom.Y / 16f - 10f, 20f, Main.maxTilesY - 20f);
            int endY = (int)MathHelper.Clamp(startY + 60, 20, Main.maxTilesY - 20);

            for (int tileY = startY; tileY < endY; tileY++)
            {
                if (WorldGen.InWorld(tileX, tileY)
                    && WorldGen.SolidTile(tileX, tileY)
                    && !Collision.SolidCollision(
                        new Vector2(tileX * 16f - NPC.width / 2f + 8f, tileY * 16f - NPC.height),
                        NPC.width,
                        NPC.height))
                {
                    point = new Vector2(
                        tileX * 16f + 8f,
                        tileY * 16f - NPC.height / 2f
                    );
                    return true;
                }
            }

            point = Vector2.Zero;
            return false;
        }

        // ---------------------------------------------------------------
        // Perseguir, pular e escolher ataques
        // ---------------------------------------------------------------

        private void UpdateChase(Player player)
        {
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.dontTakeDamage = false;

            float maxSpeed = CurrentWalkSpeed();
            MoveTowardPlayer(player, StopDistance, maxSpeed);
            JumpIfNeeded(player, maxSpeed);
            Animate(ChaseTicksPerFrame);

            NPC.ai[1] += 1f; // tempo desde o ultimo ataque
            NPC.localAI[2] += 1f; // tempo desde a ultima escavacao
            NPC.localAI[3] += 1f; // tempo preso no mesmo lugar

            // Preso de verdade (parede que nao da pra pular ou longe sem visao).
            if (IsReallyStuck(player))
            {
                NPC.localAI[3] += 1f;

                if (NPC.localAI[3] >= 90f)
                {
                    StartTeleport();
                    return;
                }
            }
            else if (NPC.localAI[3] > 30f)
            {
                NPC.localAI[3] -= 1f;
            }
            else
            {
                NPC.localAI[3] = 0f;
            }

            // Longe demais ou em outro andar: cava ate o jogador.
            if (NPC.localAI[2] >= CurrentBurrowCooldown() && ShouldBurrow(player))
            {
                StartBurrow();
                return;
            }

            if (NPC.ai[1] >= CurrentAttackCooldown())
            {
                StartNextAttack(player);
            }
        }

        private void MoveTowardPlayer(Player player, float stopDistance, float maxSpeed)
        {
            float direction = player.Center.X >= NPC.Center.X ? 1f : -1f;
            float distanceX = Math.Abs(player.Center.X - NPC.Center.X);
            float targetSpeed = distanceX > stopDistance ? direction * maxSpeed : 0f;

            // Aceleracao suave, sem trancos.
            float acceleration = NPC.velocity.Y == 0f ? 0.18f : 0.1f;
            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, targetSpeed, acceleration);

            if (distanceX <= stopDistance && Math.Abs(NPC.velocity.X) < 0.1f)
            {
                NPC.velocity.X = 0f;
            }
        }

        private void JumpIfNeeded(Player player, float maxSpeed)
        {
            bool onGround = NPC.velocity.Y == 0f;

            if (!onGround || NPC.ai[2] > 0f)
            {
                if (NPC.ai[2] > 0f)
                {
                    NPC.ai[2] -= 1f;
                }

                return;
            }

            float heightToPlayer = NPC.Bottom.Y - player.Bottom.Y;
            bool playerIsAboveAndClose = heightToPlayer > 40f
                && Math.Abs(player.Center.X - NPC.Center.X) < 260f;

            // Parede na frente: pula para passar.
            bool blocked = NPC.collideX;

            if (blocked || playerIsAboveAndClose)
            {
                NPC.velocity.Y = -JumpSpeed;

                if (blocked)
                {
                    NPC.velocity.X = (player.Center.X >= NPC.Center.X ? 1f : -1f) * maxSpeed * 1.15f;
                }

                NPC.ai[2] = 18f; // pequeno intervalo entre pulos
            }
        }

        private bool IsReallyStuck(Player player)
        {
            bool onGround = NPC.velocity.Y == 0f;
            bool blocked = onGround && NPC.collideX;
            bool farAway = Math.Abs(player.Center.X - NPC.Center.X) > FarDistance * 1.6f;
            bool farVertically = Math.Abs(player.Center.Y - NPC.Center.Y) > 420f;
            bool noSight = !Collision.CanHitLine(
                NPC.position,
                NPC.width,
                NPC.height,
                player.position,
                player.width,
                player.height
            );

            return (blocked && noSight) || (noSight && (farAway || farVertically));
        }

        private bool ShouldBurrow(Player player)
        {
            float distanceX = Math.Abs(player.Center.X - NPC.Center.X);
            float distanceY = Math.Abs(player.Center.Y - NPC.Center.Y);

            return distanceX > FarDistance || distanceY > FarVerticalDistance;
        }

        private void StartNextAttack(Player player)
        {
            NPC.ai[1] = 0f;
            NPC.ai[2] = 0f;
            NPC.velocity.X *= 0.3f;

            NPC.localAI[1] += 1f;
            bool forceAcornRain = ((int)NPC.localAI[1] % 3) == 0;

            float distanceX = Math.Abs(player.Center.X - NPC.Center.X);
            float distanceY = Math.Abs(player.Center.Y - NPC.Center.Y);

            if (forceAcornRain || player.Center.Y < NPC.Center.Y - 130f)
            {
                SetState(StateAcornRain);
            }
            else if (IsPhaseTwo() && distanceX < LeafRange && distanceY < 240f)
            {
                SetState(StateLeafStorm);
            }
            else if (distanceX > RootSnareRange)
            {
                SetState(StateRootSnare);
            }
            else
            {
                SetState(StateLeafStorm);
            }
        }

        // ---------------------------------------------------------------
        // Ataques
        // ---------------------------------------------------------------

        private void UpdateRootSnare(Player player)
        {
            MoveTowardPlayer(player, SnareStopDistance, CurrentWalkSpeed());
            JumpIfNeeded(player, CurrentWalkSpeed());
            Animate(AttackTicksPerFrame);

            NPC.ai[1] += 1f;

            if (NPC.ai[1] == RootSnareCastTime)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    player.AddBuff(
                        ModContent.BuffType<GroveVineRooted>(),
                        RootSnarePlayerDuration
                    );

                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        player.Bottom - new Vector2(0f, 12f),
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
                SetState(StateChase);
            }
        }

        private void UpdateAcornRain(Player player)
        {
            NPC.velocity.X *= 0.8f;
            Animate(AttackTicksPerFrame);
            NPC.ai[1] += 1f;

            int interval = IsPhaseTwo() ? 20 : 24;

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[1] % interval == 0f)
            {
                for (int i = -2; i <= 2; i++)
                {
                    Vector2 position = FindAcornSpawnPosition(player, i);
                    Vector2 velocity = new Vector2(
                        Main.rand.NextFloat(-0.8f, 0.8f),
                        Main.rand.NextFloat(6.5f, 8.2f)
                    );

                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        position,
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
                SetState(StateChase);
            }
        }

        private Vector2 FindAcornSpawnPosition(Player player, int index)
        {
            float offsetX = index * 48f + Main.rand.NextFloat(-12f, 12f);
            int targetX = (int)MathHelper.Clamp((player.Center.X + offsetX) / 16f, 20f, Main.maxTilesX - 20f);
            int startTileY = (int)MathHelper.Clamp((player.Center.Y - 420f) / 16f, 20, Main.maxTilesY - 20);
            int playerTileY = (int)(player.Center.Y / 16f);
            int endTileY = Math.Max(20, playerTileY - 8);

            int spawnTileY = -1;

            for (int tileY = startTileY; tileY <= endTileY; tileY++)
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

        private void UpdateLeafStorm(Player player)
        {
            NPC.velocity.X *= 0.85f;
            Animate(AttackTicksPerFrame);
            NPC.ai[1] += 1f;

            int interval = IsPhaseTwo() ? 20 : 24;

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[1] % interval == 0f)
            {
                Vector2 toPlayer = SafeDirection(player.Center - NPC.Center);

                for (int i = -2; i <= 2; i++)
                {
                    Vector2 velocity =
                        toPlayer.RotatedBy(MathHelper.ToRadians(i * 10f)) * 5.2f;

                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        NPC.Center + new Vector2(0f, -30f),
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
                SetState(StateChase);
            }
        }

        // ---------------------------------------------------------------
        // Cavar e teleportar
        // ---------------------------------------------------------------

        private void StartBurrow()
        {
            NPC.ai[1] = 0f;
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.localAI[2] = 0f;
            NPC.localAI[3] = 0f;
            SetState(StateBurrow);
        }

        private void UpdateBurrow(Player player)
        {
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;

            NPC.ai[1] += 1f;

            if (NPC.ai[1] <= BurrowSinkDuration)
            {
                float progress = NPC.ai[1] / BurrowSinkDuration;
                NPC.alpha = (int)MathHelper.Lerp(0f, 255f, progress);
                SetFrame(0);
                SpawnDust(4);
            }
            else if (NPC.ai[1] <= BurrowSinkDuration + 1)
            {
                NPC.Center = FindGroundNearPlayer(player, 4);
                NPC.alpha = 255;
                SpawnDust(14, true);
                SoundEngine.PlaySound(SoundID.Grass, NPC.Center);
                NPC.netUpdate = true;
            }
            else if (NPC.ai[1] > BurrowSinkDuration + BurrowHiddenDuration)
            {
                float elapsed = NPC.ai[1] - BurrowSinkDuration - BurrowHiddenDuration;
                float progress = MathHelper.Clamp(elapsed / BurrowRiseDuration, 0f, 1f);
                NPC.alpha = (int)MathHelper.Lerp(255f, 0f, progress);
                SetFrame(0);
                SpawnDust(4);
            }
            else
            {
                NPC.alpha = 255;
                SetFrame(0);
            }

            if (NPC.ai[1] >= BurrowDuration)
            {
                FinishTeleportLikeState();
            }
        }

        private void StartTeleport()
        {
            NPC.ai[1] = 0f;
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.localAI[3] = 0f;
            SetState(StateTeleport);
        }

        private void UpdateTeleport(Player player)
        {
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;

            NPC.ai[1] += 1f;
            SetFrame(0);

            if (NPC.ai[1] <= TeleportFadeOutDuration)
            {
                float progress = NPC.ai[1] / TeleportFadeOutDuration;
                NPC.alpha = (int)MathHelper.Lerp(0f, 255f, progress);
                SpawnDust(4);
            }
            else if (NPC.ai[1] <= TeleportFadeOutDuration + TeleportHiddenDuration)
            {
                if (NPC.ai[1] == TeleportFadeOutDuration + 1)
                {
                    NPC.Center = FindGroundNearPlayer(player, 10);
                    SpawnDust(14, true);
                    SoundEngine.PlaySound(SoundID.Grass, NPC.Center);
                    NPC.netUpdate = true;
                }

                NPC.alpha = 255;
            }
            else
            {
                float elapsed = NPC.ai[1] - TeleportFadeOutDuration - TeleportHiddenDuration;
                float progress = MathHelper.Clamp(elapsed / TeleportFadeInDuration, 0f, 1f);
                NPC.alpha = (int)MathHelper.Lerp(255f, 0f, progress);
                SpawnDust(4);
            }

            if (NPC.ai[1] >= TeleportDuration)
            {
                FinishTeleportLikeState();
            }
        }

        private void FinishTeleportLikeState()
        {
            NPC.alpha = 0;
            NPC.dontTakeDamage = false;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.velocity = Vector2.Zero;
            SetState(StateChase);
        }

        // Acha um chao solido perto do jogador, com espaco para o boss.
        private Vector2 FindGroundNearPlayer(Player player, int maxOffsetTiles)
        {
            int playerTileX = (int)(player.Center.X / 16f);
            int playerTileY = (int)(player.Bottom.Y / 16f);
            int[] offsets = { 0, -4, 4, -7, 7, -10, 10, -14, 14, -18, 18, -22, 22 };

            for (int i = 0; i < offsets.Length; i++)
            {
                if (Math.Abs(offsets[i]) > maxOffsetTiles)
                {
                    continue;
                }

                int tileX = playerTileX + offsets[i];

                if (tileX < 20 || tileX > Main.maxTilesX - 21)
                {
                    continue;
                }

                for (int dy = -5; dy <= 5; dy++)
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
                    Vector2 topLeft = candidate - new Vector2(NPC.width / 2f, NPC.height / 2f);

                    if (Collision.SolidCollision(topLeft, NPC.width, NPC.height))
                    {
                        continue;
                    }

                    return candidate;
                }
            }

            // Nao achou chao livre: aparece ao lado do jogador.
            float side = player.direction == 0 ? 1f : player.direction;

            return new Vector2(
                player.Center.X + side * 10f * 16f,
                player.Bottom.Y - NPC.height / 2f
            );
        }

        // ---------------------------------------------------------------
        // Fase 2 e desaparecimento
        // ---------------------------------------------------------------

        private void StartPhaseRoar()
        {
            NPC.ai[3] = 2f; // marca a fase 2 (fica guardado ate o fim da luta)
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            SetState(StatePhaseRoar);
        }

        private void UpdatePhaseRoar()
        {
            NPC.velocity.X *= 0.75f;
            NPC.ai[1] += 1f;
            Animate(AttackTicksPerFrame);

            if (NPC.ai[1] % 24f == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (NPC.ai[1] % 4f == 0f)
            {
                Dust dust = Dust.NewDustDirect(
                    NPC.position,
                    NPC.width,
                    NPC.height,
                    DustID.Grass,
                    Main.rand.NextFloat(-3f, 3f),
                    Main.rand.NextFloat(-4f, -1f),
                    100,
                    default,
                    1.5f
                );
                dust.noGravity = true;
            }

            if (NPC.ai[1] >= PhaseRoarDuration)
            {
                NPC.dontTakeDamage = false;
                SetState(StateChase);
            }
        }

        private void StartDespawn()
        {
            NPC.ai[1] = 0f;
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            SetState(StateDespawn);
        }

        private void UpdateDespawn()
        {
            NPC.velocity = Vector2.Zero;
            NPC.ai[1] += 1f;

            float progress = MathHelper.Clamp(NPC.ai[1] / DespawnDuration, 0f, 1f);
            NPC.alpha = (int)MathHelper.Lerp(0f, 255f, progress);
            SetFrame(0);
            SpawnDust(4);

            if (NPC.ai[1] >= DespawnDuration)
            {
                NPC.active = false;
            }
        }

        // ---------------------------------------------------------------
        // Desenho e quadros
        // ---------------------------------------------------------------

        public override bool PreDraw(
            SpriteBatch spriteBatch,
            Vector2 screenPos,
            Color drawColor
        )
        {
            // So a cutscene de entrada usa a textura propria.
            // O retangulo do quadro e calculado aqui mesmo, sem depender de NPC.frame.
            if ((int)NPC.ai[0] != StateSpawn)
            {
                return true;
            }

            int frame = (int)MathHelper.Clamp(
                NPC.ai[1] / SpawnRiseDuration * FrameCount,
                0f,
                FrameCount - 1
            );
            Rectangle source = new Rectangle(
                0,
                frame * IntroFrameHeight,
                IntroFrameWidth,
                IntroFrameHeight
            );

            Texture2D texture = ModContent.Request<Texture2D>(IntroTexture).Value;
            SpriteEffects effects = NPC.spriteDirection == 1
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;
            Vector2 origin = new Vector2(IntroFrameWidth / 2f, IntroFrameHeight / 2f);

            spriteBatch.Draw(
                texture,
                NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY),
                source,
                NPC.GetAlpha(drawColor),
                0f,
                origin,
                NPC.scale,
                effects,
                0f
            );

            return false;
        }

        private void Animate(int ticksPerFrame)
        {
            NPC.frameCounter += 1.0;

            int frame = (int)(NPC.frameCounter / ticksPerFrame) % FrameCount;
            SetFrame(frame);
        }

        private void SetFrame(int frame)
        {
            NPC.frame = new Rectangle(0, frame * FrameHeight, FrameWidth, FrameHeight);
        }

        // ---------------------------------------------------------------
        // Ajudantes
        // ---------------------------------------------------------------

        private void SetState(int state)
        {
            NPC.ai[0] = state;
            NPC.ai[1] = 0f;
            NPC.ai[2] = 0f;
            NPC.netUpdate = true;
        }

        private bool IsPhaseTwo()
        {
            return NPC.ai[3] == 2f;
        }

        private bool ShouldEnterPhaseTwo()
        {
            int state = (int)NPC.ai[0];

            return NPC.ai[3] != 2f
                && state != StateSpawn
                && state != StatePhaseRoar
                && state != StateBurrow
                && state != StateTeleport
                && state != StateDespawn
                && NPC.life > 0
                && NPC.life <= NPC.lifeMax * PhaseTwoLifeRatio;
        }

        private float CurrentWalkSpeed()
        {
            return WalkSpeed * (IsPhaseTwo() ? PhaseTwoSpeedMultiplier : 1f);
        }

        private int CurrentAttackCooldown()
        {
            return IsPhaseTwo() ? PhaseTwoAttackCooldown : AttackCooldown;
        }

        private int CurrentBurrowCooldown()
        {
            return IsPhaseTwo() ? PhaseTwoBurrowCooldown : BurrowCooldown;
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

        private void SpawnDust(int count, bool force = false)
        {
            if (!force && NPC.ai[1] % 8 != 0)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Dust.NewDust(
                    NPC.Bottom - new Vector2(NPC.width / 2f, 10f),
                    NPC.width,
                    16,
                    DustID.Dirt,
                    Main.rand.NextFloat(-2f, 2f),
                    Main.rand.NextFloat(-2.5f, -0.3f)
                );
            }
        }
    }
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.Players;
using Pelolelo.Items.Materials;

namespace Pelolelo.NPCs.Bosses
{
    public class Grovewarden : ModNPC
    {
        public const int FrameWidth = 128;
        public const int FrameHeight = 128;
        public const int NormalFrameCount = 8;
        public const int IntroFrameCount = 8;
        public const int RootSnareFrameCount = 8;
        public const int AcornRainFrameCount = 8;
        public const int LeafStormFrameCount = 8;

        private const int StateSpawn = 0;
        private const int StateChase = 1;
        private const int StateRootSnare = 2;
        private const int StateAcornRain = 3;
        private const int StateLeafStorm = 4;
        private const int StateDespawn = 5;
        private const int StateBurrow = 6;
        private const int StatePhaseRoar = 7;

        private const int SpawnRiseDuration = 240;
        private const int IntroRoarDuration = 150;
        private const int SpawnDuration = SpawnRiseDuration + IntroRoarDuration;
        private const int AttackCooldown = 125;
        private const int PhaseTwoAttackCooldown = 95;
        private const int BurrowCooldown = 360;
        private const int PhaseTwoBurrowCooldown = 300;
        private const int BurrowSinkDuration = 54;
        private const int BurrowHiddenDuration = 18;
        private const int BurrowRiseDuration = 72;
        private const int BurrowDuration = BurrowSinkDuration + BurrowHiddenDuration + BurrowRiseDuration;
        private const int DespawnDuration = SpawnRiseDuration;

        private const int RootSnarePlayerDuration = 75;
        private const int RootSnareCastTime = 54;
        private const int RootSnareAttackDuration = 96;

        private const int AcornRainDuration = 120;
        private const int LeafStormDuration = 120;
        private const int PhaseTwoRoarDuration = 180;

        private const int IntroCameraDuration = SpawnDuration;
        private const int IntroRoarTick = SpawnRiseDuration;
        private const int IntroShakeDuration = IntroRoarDuration;
        private const float IntroShakeStrength = 12f;
        private const float PhaseTwoShakeStrength = 10f;
        private const float PhaseTwoFlag = 2f;
        private const float PhaseTwoLifeRatio = 0.4f;
        private const float BurrowPredictTicks = 42f;
        private const float PreferredDistanceMin = 260f;
        private const float PreferredDistanceMax = 420f;
        private const float RootSnareDistance = 460f;
        private const float LeafSightRange = 680f;
        private const float AcornAboveHeight = 120f;

        public override string Texture =>
            "Pelolelo/Assets/NPCs/Bosses/Grovewarden";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = NormalFrameCount;
            NPCID.Sets.MPAllowedEnemies[NPC.type] = true;
        }

        public override void SetDefaults()
        {
            NPC.scale = 2f;
            NPC.width = 60;
            NPC.height = 90;
            NPC.damage = 20;
            NPC.defense = 6;
            NPC.lifeMax = 1250;
            NPC.knockBackResist = 0f;
            NPC.value = Item.buyPrice(silver: 0);
        
            NPC.aiStyle = -1;
            NPC.boss = true;
            NPC.noGravity = false;
            NPC.noTileCollide = false;

            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath6;
            Music = MusicID.Boss1;
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            // Ele so causa dano de contato quando esta realmente lutando.
            // Durante cutscene, rugido de fase, sumico e reaparecimento, o contato fica justo.
            return NPC.ai[0] != StateSpawn
                && NPC.ai[0] != StateDespawn
                && NPC.ai[0] != StateBurrow
                && NPC.ai[0] != StatePhaseRoar;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if ((int)NPC.ai[0] == StateDespawn)
            {
                DespawnIntoGround();
                return;
            }

            if (ShouldStartDespawn(player))
            {
                StartDespawn();
                DespawnIntoGround();
                return;
            }

            if (ShouldEnterPhaseTwo())
            {
                StartPhaseTwoRoar();
            }

            Lighting.AddLight(NPC.Center, 0.18f, 0.34f, 0.08f);
            NPC.spriteDirection = player.Center.X >= NPC.Center.X ? 1 : -1;

            switch ((int)NPC.ai[0])
            {
                case StateSpawn:
                    SpawnFromGround();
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
                default:
                    ChaseAndChooseAttack(player);
                    break;
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            // LivingBark agora e recompensa do primeiro boss de natureza,
            // em vez de ser craftado diretamente no Work Bench.
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LivingBark>(), 1, 10, 25));
        }

        private void SpawnFromGround()
        {
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.velocity = Vector2.Zero;

            if (NPC.ai[2] == 0f)
            {
                NPC.Center = FindIntroSpawnCenter(Main.player[NPC.target]);
                NPC.ai[2] = 1f;
                NPC.netUpdate = true;
            }

            NPC.ai[1]++;
            UpdateIntroCameraFocus();
            PlayIntroEffects();

            float riseProgress = MathHelper.Clamp(NPC.ai[1] / SpawnRiseDuration, 0f, 1f);
            NPC.alpha = (int)MathHelper.Lerp(255f, 0f, riseProgress);

            if (NPC.ai[1] % 7 == 0)
            {
                Dust.NewDust(NPC.Bottom - new Vector2(NPC.width / 2f, 12f), NPC.width, 18, DustID.Dirt);
            }

            if (NPC.ai[1] >= SpawnDuration)
            {
                NPC.ai[0] = StateChase;
                NPC.ai[1] = 0f;
                NPC.ai[2] = 0f;
                NPC.ai[3] = 0f;
                NPC.dontTakeDamage = false;
                NPC.noGravity = false;
                NPC.noTileCollide = false;
                NPC.alpha = 0;
                NPC.netUpdate = true;
            }
        }

        private void ChaseAndChooseAttack(Player player)
        {
            NPC.noGravity = false;
            NPC.noTileCollide = false;

            // O Grovewarden e um boss pre-King Slime: ele pressiona o jogador,
            // mas anda devagar para ainda permitir esquiva com equipamento inicial.
            float horizontalDirection = player.Center.X > NPC.Center.X ? 1f : -1f;
            float horizontalDistance = System.Math.Abs(player.Center.X - NPC.Center.X);
            float desiredSpeed = 0f;
            float speedMultiplier = IsPhaseTwo() ? 1.22f : 1f;

            if (horizontalDistance > PreferredDistanceMax)
            {
                desiredSpeed = horizontalDirection * 1.45f * speedMultiplier;
            }
            else if (horizontalDistance < PreferredDistanceMin)
            {
                desiredSpeed = -horizontalDirection * 1.15f * speedMultiplier;
            }

            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, desiredSpeed, 0.05f);

            NPC.ai[1]++;
            NPC.ai[3]++;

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

        private void StartNextAttack(Player player)
        {
            NPC.ai[1] = 0f;
            NPC.velocity.X *= 0.35f;

            // A escolha agora depende da situacao do jogador:
            // acima = bolotas; longe = vinhas; visivel = folhas.
            if (PlayerIsAbove(player))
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

            NPC.ai[1]++;

            if (NPC.ai[1] <= BurrowSinkDuration)
            {
                float sinkProgress = NPC.ai[1] / BurrowSinkDuration;
                NPC.alpha = (int)MathHelper.Lerp(0f, 255f, sinkProgress);
                SpawnGroundDust(7);
            }
            else if (NPC.ai[1] == BurrowSinkDuration + 1)
            {
                NPC.Center = FindPredictedBurrowCenter(player);
                NPC.alpha = 255;
                NPC.netUpdate = true;
                SpawnGroundDust(14, true);
                SoundEngine.PlaySound(SoundID.Grass, NPC.Center);
            }
            else if (NPC.ai[1] > BurrowSinkDuration + BurrowHiddenDuration)
            {
                float riseProgress = MathHelper.Clamp(
                    (NPC.ai[1] - BurrowSinkDuration - BurrowHiddenDuration) / BurrowRiseDuration,
                    0f,
                    1f
                );

                NPC.alpha = (int)MathHelper.Lerp(255f, 0f, riseProgress);
                SpawnGroundDust(7);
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

        private void StartPhaseTwoRoar()
        {
            NPC.ai[0] = StatePhaseRoar;
            NPC.ai[1] = 0f;
            NPC.ai[2] = PhaseTwoFlag;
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
            NPC.ai[1]++;

            if (NPC.ai[1] % 35f == 1f)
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

            UpdatePhaseTwoRoarCameraShake();

            if (NPC.ai[1] >= PhaseTwoRoarDuration)
            {
                NPC.dontTakeDamage = false;
                ReturnToChase();
            }
        }

        private void RootSnareAttack(Player player)
        {
            NPC.velocity.X *= 0.85f;
            NPC.ai[1]++;

            if (NPC.ai[1] == RootSnareCastTime)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    player.AddBuff(ModContent.BuffType<global::Pelolelo.Buffs.Debuffs.GroveVineRooted>(), RootSnarePlayerDuration);

                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        player.Bottom - new Vector2(0f, 24f),
                        Vector2.Zero,
                        ModContent.ProjectileType<global::Pelolelo.Projectiles.Bosses.GroveVineGrip>(),
                        0,
                        0f,
                        Main.myPlayer,
                        player.whoAmI
                    );
                }

                SoundEngine.PlaySound(SoundID.Grass, NPC.Center);
            }

            if (NPC.ai[1] >= RootSnareAttackDuration)
            {
                StartBurrow();
            }
        }

        private void AcornRainAttack(Player player)
        {
            NPC.velocity.X *= 0.82f;
            NPC.ai[1]++;

            int volleyInterval = IsPhaseTwo() ? 16 : 18;

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[1] % volleyInterval == 0f)
            {
                for (int i = -2; i <= 2; i++)
                {
                    Vector2 spawnPosition = player.Center + new Vector2(i * 48f + Main.rand.NextFloat(-12f, 12f), -430f);
                    Vector2 velocity = new Vector2(Main.rand.NextFloat(-0.8f, 0.8f), Main.rand.NextFloat(7.5f, 9.5f));

                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        spawnPosition,
                        velocity,
                        ModContent.ProjectileType<global::Pelolelo.Projectiles.Bosses.GroveAcorn>(),
                        IsPhaseTwo() ? 13 : 11,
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

        private void LeafStormAttack(Player player)
        {
            NPC.velocity.X *= 0.9f;
            NPC.ai[1]++;

            int volleyInterval = IsPhaseTwo() ? 14 : 16;

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[1] % volleyInterval == 0f)
            {
                Vector2 toPlayer = SafeDirection(player.Center - NPC.Center);

                for (int i = -2; i <= 2; i++)
                {
                    Vector2 velocity = toPlayer.RotatedBy(MathHelper.ToRadians(i * 10f)) * 6.15f;

                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        NPC.Center + new Vector2(0f, -35f),
                        velocity,
                        ModContent.ProjectileType<global::Pelolelo.Projectiles.Bosses.GroveLeafShard>(),
                        IsPhaseTwo() ? 10 : 8,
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

        private void ReturnToChase()
        {
            NPC.ai[0] = StateChase;
            NPC.ai[1] = 0f;
            NPC.netUpdate = true;
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            int frame = CurrentTimedFrame();

            if (NPC.ai[0] == StateChase)
            {
                frame = (int)(NPC.frameCounter / 10f % NormalFrameCount);
            }

            NPC.frame = new Rectangle(0, frame * FrameHeight, FrameWidth, FrameHeight);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC.ai[0] == StateBurrow
                && NPC.ai[1] > BurrowSinkDuration
                && NPC.ai[1] <= BurrowSinkDuration + BurrowHiddenDuration)
            {
                return false;
            }

            Texture2D texture = ModContent.Request<Texture2D>(CurrentAnimationTexture()).Value;
            SpriteEffects effects = NPC.spriteDirection == 1
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;

            Vector2 origin = new Vector2(
                NPC.frame.Width / 2f,
                NPC.frame.Height / 2f
            );

            spriteBatch.Draw(
                texture,
                NPC.Center - screenPos,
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

        private string CurrentAnimationTexture()
        {
            return (int)NPC.ai[0] switch
            {
                StateSpawn => "Pelolelo/Assets/NPCs/Bosses/GrovewardenIntro",
                StateRootSnare => "Pelolelo/Assets/NPCs/Bosses/GrovewardenRootSnare",
                StateAcornRain => "Pelolelo/Assets/NPCs/Bosses/GrovewardenAcornRain",
                StateLeafStorm => "Pelolelo/Assets/NPCs/Bosses/GrovewardenLeafStorm",
                StateDespawn => "Pelolelo/Assets/NPCs/Bosses/GrovewardenIntro",
                StateBurrow => "Pelolelo/Assets/NPCs/Bosses/GrovewardenIntro",
                StatePhaseRoar => "Pelolelo/Assets/NPCs/Bosses/GrovewardenIntro",
                _ => Texture
            };
        }

        private int CurrentAnimationFrameCount()
        {
            return (int)NPC.ai[0] switch
            {
                StateSpawn => IntroFrameCount,
                StateRootSnare => RootSnareFrameCount,
                StateAcornRain => AcornRainFrameCount,
                StateLeafStorm => LeafStormFrameCount,
                StateDespawn => IntroFrameCount,
                StateBurrow => IntroFrameCount,
                StatePhaseRoar => IntroFrameCount,
                _ => NormalFrameCount
            };
        }

        private int CurrentAnimationDuration()
        {
            return (int)NPC.ai[0] switch
            {
                StateSpawn => SpawnDuration,
                StateRootSnare => RootSnareAttackDuration,
                StateAcornRain => AcornRainDuration,
                StateLeafStorm => LeafStormDuration,
                StateDespawn => DespawnDuration,
                StateBurrow => BurrowDuration,
                StatePhaseRoar => PhaseTwoRoarDuration,
                _ => NormalFrameCount * 10
            };
        }

        private void PlayIntroEffects()
        {
            if (NPC.ai[1] >= IntroRoarTick
                && NPC.ai[1] < IntroRoarTick + IntroRoarDuration
                && (NPC.ai[1] - IntroRoarTick) % 45 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SoundEngine.PlaySound(SoundID.NPCDeath6, NPC.Center);
            }

            if (NPC.ai[1] >= IntroRoarTick && NPC.ai[1] < IntroRoarTick + IntroShakeDuration && NPC.ai[1] % 4 == 0)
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

        private static Vector2 SafeDirection(Vector2 vector)
        {
            if (vector.LengthSquared() < 0.001f)
            {
                return Vector2.UnitY;
            }

            vector.Normalize();
            return vector;
        }

        private int CurrentTimedFrame()
        {
            return (int)NPC.ai[0] switch
            {
                StateSpawn => SpawnIntroFrame(),
                StateDespawn => ReverseIntroFrame(NPC.ai[1], DespawnDuration),
                StateBurrow => BurrowFrame(),
                StatePhaseRoar => PhaseRoarFrame(),
                _ => ForwardFrame(NPC.ai[1], CurrentAnimationDuration(), CurrentAnimationFrameCount())
            };
        }

        private int SpawnIntroFrame()
        {
            if (NPC.ai[1] >= SpawnRiseDuration)
            {
                return IntroFrameCount - 1;
            }

            return ForwardFrame(NPC.ai[1], SpawnRiseDuration, IntroFrameCount);
        }

        private int BurrowFrame()
        {
            if (NPC.ai[1] <= BurrowSinkDuration)
            {
                return ReverseIntroFrame(NPC.ai[1], BurrowSinkDuration);
            }

            if (NPC.ai[1] <= BurrowSinkDuration + BurrowHiddenDuration)
            {
                return 0;
            }

            return ForwardFrame(
                NPC.ai[1] - BurrowSinkDuration - BurrowHiddenDuration,
                BurrowRiseDuration,
                IntroFrameCount
            );
        }

        private static int ForwardFrame(float timer, int duration, int frameCount)
        {
            return (int)MathHelper.Clamp(
                timer / (duration / (float)frameCount),
                0f,
                frameCount - 1
            );
        }

        private static int ReverseIntroFrame(float timer, int duration)
        {
            return IntroFrameCount - 1 - ForwardFrame(timer, duration, IntroFrameCount);
        }

        private int PhaseRoarFrame()
        {
            return 5 + (int)(NPC.frameCounter / 8f % 3f);
        }

        private bool IsPhaseTwo()
        {
            return NPC.ai[2] == PhaseTwoFlag;
        }

        private int CurrentAttackCooldown()
        {
            return IsPhaseTwo() ? PhaseTwoAttackCooldown : AttackCooldown;
        }

        private bool ShouldEnterPhaseTwo()
        {
            return !IsPhaseTwo()
                && NPC.ai[0] != StateSpawn
                && NPC.ai[0] != StateDespawn
                && NPC.ai[0] != StateBurrow
                && NPC.life <= NPC.lifeMax * PhaseTwoLifeRatio;
        }

        private bool ShouldStartDespawn(Player player)
        {
            return !Main.dayTime || !player.active || player.dead;
        }

        private bool ShouldBurrow(Player player)
        {
            return NPC.ai[3] >= BurrowCooldown
                || (IsPhaseTwo() && NPC.ai[3] >= PhaseTwoBurrowCooldown)
                || (NPC.collideX && NPC.velocity.Y == 0f);
        }

        private bool PlayerIsAbove(Player player)
        {
            return player.Center.Y < NPC.Center.Y - AcornAboveHeight
                && System.Math.Abs(player.Center.X - NPC.Center.X) < 520f;
        }

        private bool PlayerIsInLeafSight(Player player)
        {
            return NPC.Distance(player.Center) <= LeafSightRange
                && System.Math.Abs(player.Center.Y - NPC.Center.Y) < 260f
                && Collision.CanHitLine(
                    NPC.position,
                    NPC.width,
                    NPC.height,
                    player.position,
                    player.width,
                    player.height
                );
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

            NPC.ai[1]++;
            float sinkProgress = MathHelper.Clamp(NPC.ai[1] / DespawnDuration, 0f, 1f);
            NPC.alpha = (int)MathHelper.Lerp(0f, 255f, sinkProgress);
            SpawnGroundDust(8);

            if (NPC.ai[1] >= DespawnDuration && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.active = false;
                NPC.netUpdate = true;
            }
        }

        private Vector2 FindPredictedBurrowCenter(Player player)
        {
            float direction = player.Center.X >= NPC.Center.X ? 1f : -1f;

            if (player.velocity.X > 0.4f)
            {
                direction = 1f;
            }
            else if (player.velocity.X < -0.4f)
            {
                direction = -1f;
            }

            float predictedX = player.Center.X + player.velocity.X * BurrowPredictTicks + direction * 96f;
            int tileX = (int)MathHelper.Clamp(predictedX / 16f, 20f, Main.maxTilesX - 20f);
            int startY = (int)MathHelper.Clamp(player.Bottom.Y / 16f - 8f, 20f, Main.maxTilesY - 20f);
            int endY = (int)MathHelper.Clamp(startY + 45, 20, Main.maxTilesY - 20);

            for (int tileY = startY; tileY < endY; tileY++)
            {
                if (WorldGen.InWorld(tileX, tileY) && WorldGen.SolidTile(tileX, tileY))
                {
                    return new Vector2(tileX * 16f + 8f, tileY * 16f - NPC.height / 2f);
                }
            }

            return new Vector2(predictedX, player.Bottom.Y - NPC.height / 2f);
        }

        private Vector2 FindIntroSpawnCenter(Player player)
        {
            float direction = player.direction == 0 ? 1f : player.direction;
            float offscreenDistance = (float)System.Math.Max(Main.screenWidth * 0.5f + 220f, 760f);
            float spawnX = player.Center.X + direction * offscreenDistance;
            int tileX = (int)MathHelper.Clamp(spawnX / 16f, 20f, Main.maxTilesX - 20f);
            int startY = (int)MathHelper.Clamp(player.Bottom.Y / 16f - 12f, 20f, Main.maxTilesY - 20f);
            int endY = (int)MathHelper.Clamp(startY + 55, 20, Main.maxTilesY - 20);

            for (int tileY = startY; tileY < endY; tileY++)
            {
                if (WorldGen.InWorld(tileX, tileY) && WorldGen.SolidTile(tileX, tileY))
                {
                    return new Vector2(tileX * 16f + 8f, tileY * 16f - NPC.height / 2f);
                }
            }

            return new Vector2(spawnX, player.Bottom.Y - NPC.height / 2f);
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

        private void UpdatePhaseTwoRoarCameraShake()
        {
            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }

            int remainingTicks = PhaseTwoRoarDuration - (int)NPC.ai[1];
            float roarProgress = NPC.ai[1] / PhaseTwoRoarDuration;
            float shakeStrength = MathHelper.Lerp(PhaseTwoShakeStrength, 2f, roarProgress);

            Main.player[Main.myPlayer]
                .GetModPlayer<VirelithCameraPlayer>()
                .FocusOn(
                    NPC.Center,
                    remainingTicks,
                    PhaseTwoRoarDuration,
                    shakeStrength
                );
        }

        private void UpdateIntroCameraFocus()
        {
            if (Main.netMode == NetmodeID.Server || NPC.ai[1] > IntroCameraDuration)
            {
                return;
            }

            int remainingTicks = IntroCameraDuration - (int)NPC.ai[1];
            float shakeStrength = 0f;

            if (NPC.ai[1] >= IntroRoarTick && NPC.ai[1] < IntroRoarTick + IntroShakeDuration)
            {
                float shakeProgress = (NPC.ai[1] - IntroRoarTick) / (float)IntroShakeDuration;
                shakeStrength = MathHelper.Lerp(IntroShakeStrength, 0f, shakeProgress);
            }

            Main.player[Main.myPlayer]
                .GetModPlayer<VirelithCameraPlayer>()
                .FocusOn(
                    NPC.Center,
                    remainingTicks,
                    IntroCameraDuration,
                    shakeStrength,
                    true
                );
        }
    }
}

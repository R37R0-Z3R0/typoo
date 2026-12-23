using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Common.Bosses
{
    // Base dos bosses novos do Virelith (Wardens, guardioes e divindades).
    // Cuida do que todo boss tem igual: entrada, fase 2, teleporte, despawn e
    // a trava de dano de contato. Cada boss implementa a luta em UpdateFight.
    //
    // Slots usados pela base:
    //   ai[0] estado, ai[1] tempo do estado, ai[2] ataque, ai[3] tempo do ataque.
    //   localAI[0] marca a fase 2, localAI[1] e o timer de "longe demais".
    //   localAI[2] e localAI[3] ficam livres para o boss.
    public abstract class VirelithBoss : ModNPC
    {
        public const int StateSpawn = 0;
        public const int StateFight = 1;
        public const int StatePhaseRoar = 2;
        public const int StateDespawn = 3;
        public const int StateTeleport = 4;

        protected const int SpawnDuration = 90;
        protected const int PhaseRoarDuration = 60;
        protected const int DespawnDuration = 45;

        protected const int TeleportFadeOutDuration = 12;
        protected const int TeleportHiddenDuration = 6;
        protected const int TeleportFadeInDuration = 14;
        protected const int TeleportDuration =
            TeleportFadeOutDuration + TeleportHiddenDuration + TeleportFadeInDuration;

        protected const float MaxFallSpeed = 12f;
        protected const float PhaseTwoLifeRatio = 0.5f;

        protected ref float State => ref NPC.ai[0];
        protected ref float StateTimer => ref NPC.ai[1];
        protected ref float Attack => ref NPC.ai[2];
        protected ref float AttackTimer => ref NPC.ai[3];

        protected ref float PhaseTwoFlag => ref NPC.localAI[0];
        protected ref float AntiCampTimer => ref NPC.localAI[1];
        protected ref float ScratchA => ref NPC.localAI[2];
        protected ref float ScratchB => ref NPC.localAI[3];

        protected bool PhaseTwo => PhaseTwoFlag >= 1f;

        // Wardens do pre-Hardmode tem uma fase so.
        protected virtual bool HasPhaseTwo => true;

        protected const float AntiCampDistance = 2200f;
        protected const int AntiCampDuration = 70;

        protected virtual Vector3 LightColor => Vector3.Zero;
        protected virtual int DustType => DustID.Smoke;

        // Onde o boss pode existir. Se o jogador sair de la, o boss vai embora.
        protected abstract bool CanFightHere(Player player);

        // Comportamento da luta. Chamado todo tick enquanto State == StateFight.
        protected abstract void UpdateFight(Player player);

        protected virtual void OnSpawnFinished(Player player) { }
        protected virtual void OnPhaseTwoStart(Player player) { }
        protected virtual bool CanHitPlayerNow() => true;

        // Boss escondido (enterrado, submerso): o anti-camp nao conta enquanto isso.
        protected virtual bool SuppressAntiCamp => false;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[NPC.type] = true;
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return State == StateFight && CanHitPlayerNow();
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            // Gravidade propria: com aiStyle = -1 o jogo nao aplica gravidade sozinho.
            if (NPC.noGravity)
            {
                NPC.velocity.Y *= 0.9f;
            }
            else if (NPC.velocity.Y < MaxFallSpeed)
            {
                NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y + 0.4f, -20f, MaxFallSpeed);
            }

            switch ((int)State)
            {
                case StateSpawn:
                    UpdateSpawn(player);
                    return;

                case StateDespawn:
                    UpdateDespawn();
                    return;

                case StatePhaseRoar:
                    UpdatePhaseRoar();
                    return;

                case StateTeleport:
                    UpdateTeleport(player);
                    return;
            }

            if (!player.active || player.dead || !CanFightHere(player))
            {
                StartDespawn();
                return;
            }

            if (HasPhaseTwo && !PhaseTwo && NPC.life <= NPC.lifeMax * PhaseTwoLifeRatio)
            {
                StartPhaseRoar(player);
                return;
            }

            Vector3 light = LightColor;

            if (light != Vector3.Zero)
            {
                Lighting.AddLight(NPC.Center, light);
            }

            if (player.active && !player.dead)
            {
                NPC.spriteDirection = player.Center.X >= NPC.Center.X ? 1 : -1;
            }

            UpdateFight(player);

            // Anti-camuflagem: se o jogador ficar longe ou atras de parede por
            // muito tempo, o boss teleporta perto dele (estilo King Slime).
            if (State == StateFight && !SuppressAntiCamp)
            {
                float distance = Vector2.Distance(NPC.Center, player.Center);
                bool blocked = distance > AntiCampDistance
                    || !Collision.CanHitLine(NPC.Center, 1, 1, player.Center, 1, 1);

                if (blocked)
                {
                    AntiCampTimer += 1f;

                    if (AntiCampTimer >= AntiCampDuration)
                    {
                        StartTeleport();
                    }
                }
                else
                {
                    AntiCampTimer = 0f;
                }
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

            if (StateTimer == 0f)
            {
                NPC.Center = FindGroundNearPlayer(player, 14);
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                NPC.netUpdate = true;
            }

            StateTimer += 1f;

            float progress = MathHelper.Clamp(StateTimer / SpawnDuration, 0f, 1f);
            NPC.alpha = (int)MathHelper.Lerp(255f, 0f, progress);
            SpawnDust(2);

            if (StateTimer >= SpawnDuration)
            {
                NPC.alpha = 0;
                NPC.dontTakeDamage = false;
                NPC.noGravity = false;
                NPC.noTileCollide = false;
                State = StateFight;
                StateTimer = 0f;
                Attack = 0f;
                AttackTimer = 0f;
                OnSpawnFinished(player);
            }
        }

        // ---------------------------------------------------------------
        // Fase 2
        // ---------------------------------------------------------------

        private void StartPhaseRoar(Player player)
        {
            State = StatePhaseRoar;
            StateTimer = 0f;
            PhaseTwoFlag = 1f;
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.alpha = 0;
            SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            OnPhaseTwoStart(player);
        }

        private void UpdatePhaseRoar()
        {
            NPC.velocity.X *= 0.75f;
            StateTimer += 1f;

            if (StateTimer % 4f == 0f)
            {
                SpawnDust(2);
            }

            if (StateTimer >= PhaseRoarDuration)
            {
                NPC.dontTakeDamage = false;
                State = StateFight;
                StateTimer = 0f;
                Attack = 0f;
                AttackTimer = 0f;
            }
        }

        // ---------------------------------------------------------------
        // Teleporte (estilo King Slime, mas devagar)
        // ---------------------------------------------------------------

        protected void StartTeleport()
        {
            State = StateTeleport;
            StateTimer = 0f;
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
        }

        private void UpdateTeleport(Player player)
        {
            NPC.velocity = Vector2.Zero;
            StateTimer += 1f;

            if (StateTimer <= TeleportFadeOutDuration)
            {
                NPC.alpha = (int)MathHelper.Lerp(0f, 255f, StateTimer / TeleportFadeOutDuration);
                SpawnDust(3);
            }
            else if (StateTimer <= TeleportFadeOutDuration + TeleportHiddenDuration)
            {
                if (StateTimer == TeleportFadeOutDuration + 1f)
                {
                    int side = Main.rand.NextBool() ? 1 : -1;
                    NPC.Center = FindGroundNearPlayer(player, 12, side);
                    SpawnDust(12, true);
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                    NPC.netUpdate = true;
                }

                NPC.alpha = 255;
            }
            else
            {
                float elapsed = StateTimer - TeleportFadeOutDuration - TeleportHiddenDuration;
                float progress = MathHelper.Clamp(elapsed / TeleportFadeInDuration, 0f, 1f);
                NPC.alpha = (int)MathHelper.Lerp(255f, 0f, progress);
                SpawnDust(3);
            }

            if (StateTimer >= TeleportDuration)
            {
                BackToFight();
            }
        }

        // ---------------------------------------------------------------
        // Despawn
        // ---------------------------------------------------------------

        protected void StartDespawn()
        {
            State = StateDespawn;
            StateTimer = 0f;
            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.takenDamageMultiplier = 1f;
        }

        private void UpdateDespawn()
        {
            NPC.velocity = Vector2.Zero;
            StateTimer += 1f;

            float progress = MathHelper.Clamp(StateTimer / DespawnDuration, 0f, 1f);
            NPC.alpha = (int)MathHelper.Lerp(0f, 255f, progress);
            SpawnDust(3);

            if (StateTimer >= DespawnDuration)
            {
                NPC.active = false;
            }
        }

        // Volta para o estado de luta normal (fim de ataque ou de teleporte).
        protected void BackToFight()
        {
            State = StateFight;
            StateTimer = 0f;
            Attack = 0f;
            AttackTimer = 0f;
            NPC.alpha = 0;
            NPC.dontTakeDamage = false;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.takenDamageMultiplier = 1f;
            AntiCampTimer = 0f;
        }

        // ---------------------------------------------------------------
        // Ajudas de movimento e efeito
        // ---------------------------------------------------------------

        protected void WalkToward(Player player, float maxSpeed, float stopDistance, float accel = 0.18f)
        {
            float direction = player.Center.X >= NPC.Center.X ? 1f : -1f;
            float distanceX = Math.Abs(player.Center.X - NPC.Center.X);
            float targetSpeed = distanceX > stopDistance ? direction * maxSpeed : 0f;

            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, targetSpeed, accel);

            if (distanceX <= stopDistance && Math.Abs(NPC.velocity.X) < 0.1f)
            {
                NPC.velocity.X = 0f;
            }
        }

        protected void JumpIfBlocked(Player player, float jumpSpeed)
        {
            if (NPC.velocity.Y != 0f)
            {
                return;
            }

            bool playerAbove = NPC.Bottom.Y - player.Bottom.Y > 48f
                && Math.Abs(player.Center.X - NPC.Center.X) < 280f;

            if (NPC.collideX || playerAbove)
            {
                NPC.velocity.Y = -jumpSpeed;

                if (NPC.collideX)
                {
                    float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                    NPC.velocity.X = dir * (Math.Abs(NPC.velocity.X) + 1.5f);
                }
            }
        }

        protected void SpawnDust(int count, bool spread = false)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 position = spread
                    ? NPC.Bottom + new Vector2(
                        Main.rand.NextFloat(-NPC.width, NPC.width),
                        Main.rand.NextFloat(-12f, 12f))
                    : NPC.position + new Vector2(
                        Main.rand.Next(NPC.width),
                        Main.rand.Next(NPC.height));

                Dust dust = Dust.NewDustDirect(
                    position,
                    8,
                    8,
                    DustType,
                    Main.rand.NextFloat(-2f, 2f),
                    Main.rand.NextFloat(-3f, -1f),
                    100,
                    default,
                    1.4f
                );
                dust.noGravity = true;
            }
        }

        // Acha um chao solido perto do jogador, com espaco para o boss.
        protected Vector2 FindGroundNearPlayer(Player player, int maxOffsetTiles, int preferredSide = 0)
        {
            int playerTileX = (int)(player.Center.X / 16f);
            int playerTileY = (int)(player.Bottom.Y / 16f);
            int[] offsets = preferredSide == 0
                ? new[] { 0, -4, 4, -7, 7, -10, 10, -14, 14, -18, 18, -22, 22 }
                : new[]
                {
                    preferredSide * 6, preferredSide * 9, preferredSide * 4,
                    preferredSide * 12, preferredSide * 15,
                    -preferredSide * 6, -preferredSide * 9, -preferredSide * 12, 0,
                    preferredSide * 18, -preferredSide * 15, -preferredSide * 18
                };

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
    }
}

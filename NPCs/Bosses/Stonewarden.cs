using System;
using Microsoft.Xna.Framework;
using Pelolelo.Common.Bosses;
using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Bosses.Wardens;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.NPCs.Bosses
{
    // Warden da caverna. Servo e tranca da runa de Saxum.
    // Identidade: massa geologica. Muda a arena, usa o proprio peso e
    // arremessa rochedos para atingir quem esta no alto.
    //   1. Impacto Profundo: golpeia o chao e ondas correm pela superficie.
    //   2. Arremesso de Rochas: pega pedras soltas e joga para cima; elas
    //      sobem e caem em cima do jogador, no chao ou no ar.
    //   3. Ruptura: o chao levanta pilares de pedra que atrapalham o movimento.
    //   4. Compressao: recolhe as placas, fica protegido e solta uma explosao.
    // Uma fase so.
    public class Stonewarden : VirelithBoss
    {
        private const int AttackImpact = 1;
        private const int AttackRockToss = 2;
        private const int AttackRupture = 3;
        private const int AttackCompression = 4;

        private const int Cooldown = 58;
        private const float BlastRadius = 285f;

        protected override bool HasPhaseTwo => false;

        public override string Texture => "Pelolelo/Assets/NPCs/Bosses/Stonewarden";

        protected override Vector3 LightColor => new Vector3(0.24f, 0.22f, 0.2f);
        protected override int DustType => DustID.Stone;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[NPC.type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.scale = 1f;
            NPC.width = 104;
            NPC.height = 112;
            NPC.damage = 24;
            NPC.defense = 14;
            NPC.lifeMax = 3800;
            NPC.knockBackResist = 0f;
            NPC.value = Item.buyPrice(gold: 6);
            NPC.aiStyle = -1;
            NPC.boss = true;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath6;
            Music = MusicID.Boss2;
            NPC.alpha = 255;
            NPC.dontTakeDamage = true;
            State = StateSpawn;
        }

        protected override bool CanFightHere(Player player)
        {
            return player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LivingBark>(), 1, 12, 20));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RootFiber>(), 1, 5, 10));
        }

        protected override void UpdateFight(Player player)
        {
            switch ((int)Attack)
            {
                case AttackImpact:
                    UpdateImpact(player);
                    break;

                case AttackRockToss:
                    UpdateRockToss(player);
                    break;

                case AttackRupture:
                    UpdateRupture(player);
                    break;

                case AttackCompression:
                    UpdateCompression(player);
                    break;

                default:
                    UpdateChase(player);
                    break;
            }
        }

        private void UpdateChase(Player player)
        {
            // Passo pesado: devagar, com pulos curtos de vez em quando.
            WalkToward(player, 2.1f, 150f, 0.16f);
            JumpIfBlocked(player, 8.6f);

            AttackTimer += 1f;

            if (NPC.velocity.Y == 0f && AttackTimer % 95f == 1f)
            {
                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                NPC.velocity = new Vector2(dir * 3.4f, -7.0f);
            }

            ScratchA += 1f;

            if (ScratchA >= Cooldown)
            {
                StartNextAttack();
            }
        }

        private void StartNextAttack()
        {
            ScratchA = 0f;
            AttackTimer = 0f;
            NPC.takenDamageMultiplier = 1f;

            int next = (int)ScratchB % 4;
            ScratchB += 1f;

            Attack = next == 0
                ? AttackImpact
                : next == 1
                    ? AttackRockToss
                    : next == 2
                        ? AttackRupture
                        : AttackCompression;
        }

        // ------------------------------------------------------------------
        // Poder 1: Impacto Profundo (golpe no chao + ondas na superficie)
        // ------------------------------------------------------------------

        private void UpdateImpact(Player player)
        {
            const int windup = 30;

            AttackTimer += 1f;
            NPC.velocity.X *= 0.6f;

            if (AttackTimer <= windup)
            {
                if (AttackTimer == 1f)
                {
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                }

                if (AttackTimer % 5f == 0f)
                {
                    SpawnDust(3, true);
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                // Braco desce: treme o chao e saem duas ondas.
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SpawnDust(22, true);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    SpawnShockwave(1f);
                    SpawnShockwave(-1f);
                }
            }

            if (AttackTimer >= windup + 30f)
            {
                BackToChase();
            }
        }

        private void SpawnShockwave(float dir)
        {
            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                new Vector2(NPC.Center.X + dir * 34f, NPC.Bottom.Y - 26f),
                new Vector2(dir * 8f, 0f),
                ModContent.ProjectileType<GroundShockwave>(),
                24,
                6f
            );
        }

        // ------------------------------------------------------------------
        // Poder 2: Arremesso de Rochas (pega pedras e joga para cima)
        // ------------------------------------------------------------------

        private const int TossWindup = 34;
        private const int TossCount = 5;
        private const int TossInterval = 7;

        private void UpdateRockToss(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.72f;

            float facing = player.Center.X >= NPC.Center.X ? 1f : -1f;
            Vector2 hands = NPC.Center + new Vector2(facing * 46f, -24f);

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer <= TossWindup)
            {
                // Pega pedras soltas: cascalho e poeira puxados para as maos.
                for (int i = 0; i < 2; i++)
                {
                    float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                    Vector2 spawn = hands + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle) * 0.6f) * Main.rand.NextFloat(70f, 120f);
                    Vector2 dir = (hands - spawn).SafeNormalize(new Vector2(-facing, 0f));
                    Dust dust = Dust.NewDustDirect(spawn, 4, 4, DustID.Stone, 0f, 0f, 120, default, 1.4f);
                    dust.velocity = dir * Main.rand.NextFloat(4f, 7f);
                    dust.noGravity = true;
                }

                // Brilho acumulando na mao.
                if (AttackTimer % 4f == 0f)
                {
                    SpawnDustAt(hands + Main.rand.NextVector2Circular(12f, 12f));
                }

                return;
            }

            int throwTick = (int)AttackTimer - TossWindup - 1;

            if (throwTick < TossCount * TossInterval && throwTick % TossInterval == 0)
            {
                // Arremessa: a mao sobe e a pedra sai voando para cima.
                SpawnTossDust(hands, facing);
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
                SpawnHeavedRock(player, throwTick / TossInterval, facing, hands);
            }

            if (AttackTimer >= TossWindup + TossCount * TossInterval + 26f)
            {
                BackToChase();
            }
        }

        private void SpawnTossDust(Vector2 hands, float facing)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector2 dir = new Vector2(facing * Main.rand.NextFloat(-0.9f, 0.4f), -1f).SafeNormalize(-Vector2.UnitY);
                Dust dust = Dust.NewDustDirect(hands, 4, 4, DustID.Stone, 0f, 0f, 110, default, 1.5f);
                dust.velocity = dir * Main.rand.NextFloat(4f, 8f);
                dust.noGravity = true;
            }
        }

        private void SpawnHeavedRock(Player player, int index, float facing, Vector2 hands)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            const float gravity = HeavedRock.Gravity;
            float flight = 74f + index * 5f;
            float[] offsets = { 0f, -36f, 36f, -18f, 18f };

            // Mira onde o jogador deve estar quando a pedra cair.
            Vector2 predicted = player.Center + player.velocity * (flight * 0.6f);
            float targetX = predicted.X + offsets[index % offsets.Length];
            targetX = MathHelper.Clamp(targetX, player.Center.X - 260f, player.Center.X + 260f);
            targetX = MathHelper.Clamp(targetX, NPC.Center.X - 640f, NPC.Center.X + 640f);
            float targetY = MathHelper.Clamp(predicted.Y, player.Center.Y - 140f, player.Center.Y + 140f);
            targetY = MathHelper.Clamp(targetY, NPC.Center.Y - 760f, NPC.Bottom.Y + 10f);

            Vector2 target = new Vector2(targetX, targetY);
            Vector2 velocity = new Vector2(
                (target.X - hands.X) / flight,
                (target.Y - hands.Y - 0.5f * gravity * flight * (flight + 1f)) / flight);

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                hands,
                velocity,
                ModContent.ProjectileType<HeavedRock>(),
                22,
                5f
            );
        }

        // ------------------------------------------------------------------
        // Poder 3: Ruptura (o chao levanta pilares temporarios)
        // ------------------------------------------------------------------

        private void UpdateRupture(Player player)
        {
            const int windup = 22;

            AttackTimer += 1f;
            NPC.velocity.X *= 0.7f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer == windup + 1f)
            {
                SpawnRupture(player);
                SpawnDust(16, true);
            }

            if (AttackTimer >= windup + 42f)
            {
                BackToChase();
            }
        }

        private void SpawnRupture(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            int playerTileX = (int)(player.Center.X / 16f);
            int playerTileY = (int)(player.Bottom.Y / 16f);
            int[] offsets = { -4, 0, 4 };
            int type = ModContent.ProjectileType<RisingRock>();

            for (int i = 0; i < offsets.Length; i++)
            {
                int tileX = playerTileX + offsets[i];

                if (tileX < 20 || tileX > Main.maxTilesX - 21)
                {
                    continue;
                }

                int tileY = FindFloorTileY(tileX, playerTileY);

                if (tileY < 0)
                {
                    continue;
                }

                Vector2 rest = new Vector2(tileX * 16f + 8f - 23f, tileY * 16f - 104f);

                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    rest,
                    Vector2.Zero,
                    type,
                    20,
                    5f,
                    ai0: i * 4f
                );
            }
        }

        // ------------------------------------------------------------------
        // Poder 4: Compressao (protegido, depois explosao mineral)
        // ------------------------------------------------------------------

        private void UpdateCompression(Player player)
        {
            const int charge = 46;

            AttackTimer += 1f;
            NPC.velocity.X *= 0.65f;

            if (AttackTimer <= charge)
            {
                // Recolhe as placas: protegido contra dano.
                NPC.takenDamageMultiplier = 0.25f;

                if (AttackTimer == 1f)
                {
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                }

                // Poeira sugada para dentro do corpo.
                for (int i = 0; i < 2; i++)
                {
                    float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                    Vector2 spawn = NPC.Center + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * Main.rand.NextFloat(120f, 190f);
                    Vector2 dir = (NPC.Center - spawn).SafeNormalize(Vector2.UnitX);
                    Dust dust = Dust.NewDustDirect(spawn, 4, 4, DustID.Stone, 0f, 0f, 120, default, 1.3f);
                    dust.velocity = dir * Main.rand.NextFloat(4f, 7f);
                    dust.noGravity = true;
                }

                return;
            }

            if (AttackTimer == charge + 1f)
            {
                // Explosao de energia mineral ao redor.
                NPC.takenDamageMultiplier = 1f;
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

                for (int i = 0; i < 34; i++)
                {
                    float angle = MathHelper.TwoPi * i / 34f;
                    Vector2 dir = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
                    Dust dust = Dust.NewDustDirect(NPC.Center + dir * 30f, 6, 6, DustID.Stone, dir.X * 7f, dir.Y * 7f, 90, default, 1.7f);
                    dust.noGravity = true;
                }

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    SpawnShockwave(1f);
                    SpawnShockwave(-1f);

                    Vector2 diff = player.Center - NPC.Center;

                    if (diff.Length() < BlastRadius)
                    {
                        Vector2 dir = diff.SafeNormalize(Vector2.UnitX);
                        int hitDir = dir.X >= 0f ? 1 : -1;
                        player.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), 28, hitDir);
                        player.velocity = dir * 11.5f + new Vector2(0f, -5f);
                    }
                }
            }

            if (AttackTimer >= charge + 34f)
            {
                BackToChase();
            }
        }

        private int FindFloorTileY(int tileX, int nearTileY)
        {
            int startY = Math.Max(20, nearTileY - 12);
            int endY = Math.Min(Main.maxTilesY - 30, nearTileY + 14);

            for (int tileY = startY; tileY <= endY; tileY++)
            {
                if (WorldGen.SolidTile(tileX, tileY)
                    && !WorldGen.SolidTile(tileX, tileY - 1)
                    && !WorldGen.SolidTile(tileX, tileY - 2)
                    && !WorldGen.SolidTile(tileX, tileY - 3))
                {
                    return tileY;
                }
            }

            return -1;
        }

        private void SpawnDustAt(Vector2 pos)
        {
            Dust dust = Dust.NewDustDirect(pos, 4, 4, DustID.Stone, 0f, 0f, 110, default, 1.3f);
            dust.velocity *= 0.3f;
            dust.noGravity = true;
        }

        private void BackToChase()
        {
            Attack = 0f;
            AttackTimer = 0f;
            ScratchA = 0f;
            NPC.dontTakeDamage = false;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.takenDamageMultiplier = 1f;
        }
    }
}

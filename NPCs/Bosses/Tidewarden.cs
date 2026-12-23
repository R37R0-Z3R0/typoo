using System;
using Microsoft.Xna.Framework;
using Pelolelo.Common.Bosses;
using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Bosses.Wardens;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.NPCs.Bosses
{
    // Warden da praia. Servo e tranca da runa de Seave.
    // Identidade: ostra colossal. Alterna defesa e exposicao: com a concha
    // fechada toma pouco dano; quando abre o nucleo, e a hora de atacar.
    //   1. Bolhas Errantes: varias bolhas pequenas que perseguem e passam por blocos.
    //   2. Bolha de Pressao: bolha grande e lenta que estoura em bolhas menores.
    //   3. Mare Violenta: fecha a concha, junta agua e solta uma onda que empurra.
    //   4. Abertura Abissal: abre a concha e dispara um jato de agua reto;
    //      o nucleo fica exposto antes e depois do ataque.
    // Uma fase so.
    public class Tidewarden : VirelithBoss
    {
        private const int AttackErrantBubbles = 1;
        private const int AttackPressure = 2;
        private const int AttackViolentTide = 3;
        private const int AttackAbyssalOpening = 4;

        private const float ShellClosed = 0.45f;
        private const float ShellHalfOpen = 1.2f;
        private const float ShellOpen = 1.35f;

        private const int Cooldown = 60;

        private Vector2 abyssAim;

        protected override bool HasPhaseTwo => false;

        public override string Texture => "Pelolelo/Assets/NPCs/Bosses/Tidewarden";

        protected override Vector3 LightColor => new Vector3(0.12f, 0.28f, 0.38f);
        protected override int DustType => DustID.Water;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[NPC.type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.scale = 1f;
            NPC.width = 104;
            NPC.height = 92;
            NPC.damage = 18;
            NPC.defense = 8;
            NPC.lifeMax = 2200;
            NPC.knockBackResist = 0f;
            NPC.value = Item.buyPrice(gold: 4);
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
            return player.ZoneBeach;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LivingBark>(), 1, 8, 15));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RootFiber>(), 1, 4, 8));
        }

        protected override void UpdateFight(Player player)
        {
            switch ((int)Attack)
            {
                case AttackErrantBubbles:
                    UpdateErrantBubbles(player);
                    break;

                case AttackPressure:
                    UpdatePressure(player);
                    break;

                case AttackViolentTide:
                    UpdateViolentTide(player);
                    break;

                case AttackAbyssalOpening:
                    UpdateAbyssalOpening(player);
                    break;

                default:
                    UpdateChase(player);
                    break;
            }
        }

        private void UpdateChase(Player player)
        {
            // Sem pernas: anda devagar e se impulsiona com pequenos jatos de agua.
            WalkToward(player, 1.9f, 170f, 0.2f);
            JumpIfBlocked(player, 8f);
            NPC.takenDamageMultiplier = ShellClosed;

            AttackTimer += 1f;

            if (NPC.velocity.Y == 0f && AttackTimer % 52f == 1f)
            {
                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                NPC.velocity = new Vector2(dir * 3.4f, -5.2f);
                SpawnWaterDust(6);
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
            NPC.takenDamageMultiplier = ShellClosed;

            int next = (int)ScratchB % 4;
            ScratchB += 1f;

            Attack = next == 0
                ? AttackErrantBubbles
                : next == 1
                    ? AttackPressure
                    : next == 2
                        ? AttackViolentTide
                        : AttackAbyssalOpening;
        }

        // ------------------------------------------------------------------
        // Poder 1: Bolhas Errantes (bolhas pequenas que perseguem)
        // ------------------------------------------------------------------

        private void UpdateErrantBubbles(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.85f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            // Concha entreaberta: leve exposicao durante o ataque.
            NPC.takenDamageMultiplier = ShellHalfOpen;

            if (AttackTimer == 10f || AttackTimer == 20f || AttackTimer == 30f)
            {
                SpawnBubblePair(player);
            }

            if (AttackTimer >= 62f)
            {
                BackToChase();
            }
        }

        private void SpawnBubblePair(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
            Vector2 origin = NPC.Center + new Vector2(dir * 24f, -12f);
            Vector2 aim = (player.Center - origin).SafeNormalize(new Vector2(dir, 0f));
            int type = ModContent.ProjectileType<BrineBubble>();

            for (int i = 0; i < 2; i++)
            {
                float angle = (i - 0.5f) * 0.5f;

                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    origin,
                    aim.RotatedBy(angle) * 2.6f,
                    type,
                    14,
                    2f
                );
            }
        }

        // ------------------------------------------------------------------
        // Poder 2: Bolha de Pressao (bolha grande que estoura em varias)
        // ------------------------------------------------------------------

        private void UpdatePressure(Player player)
        {
            const int windup = 18;
            const int travel = 70;

            AttackTimer += 1f;
            NPC.velocity.X *= 0.8f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer <= windup)
            {
                // Concha fechada enquanto junta ar.
                NPC.takenDamageMultiplier = ShellClosed;

                if (AttackTimer % 4f == 0f)
                {
                    SpawnWaterDust(3);
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                SpawnPressureBubble(player);
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
            }

            // Concha aberta enquanto a bolha persegue o jogador.
            NPC.takenDamageMultiplier = ShellHalfOpen;

            if (AttackTimer >= windup + travel)
            {
                BackToChase();
            }
        }

        private void SpawnPressureBubble(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Vector2 origin = NPC.Center + new Vector2(0f, -12f);
            Vector2 aim = (player.Center - origin).SafeNormalize(Vector2.UnitX);

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                origin,
                aim * 2.8f,
                ModContent.ProjectileType<PressureBubble>(),
                22,
                5f
            );
        }

        // ------------------------------------------------------------------
        // Poder 3: Mare Violenta (fecha a concha e solta a onda)
        // ------------------------------------------------------------------

        private void UpdateViolentTide(Player player)
        {
            const int windup = 26;
            const int after = 36;

            AttackTimer += 1f;
            NPC.velocity.X *= 0.7f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            // Concha bem fechada: quase nao toma dano.
            NPC.takenDamageMultiplier = 0.35f;

            if (AttackTimer <= windup)
            {
                // Agua sendo sugada para dentro da concha.
                if (AttackTimer % 3f == 0f)
                {
                    float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                    Vector2 spawn = NPC.Center + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * Main.rand.NextFloat(70f, 130f);
                    Vector2 dir = (NPC.Center - spawn).SafeNormalize(Vector2.UnitX);
                    Dust dust = Dust.NewDustDirect(spawn, 4, 4, DustID.Water, 0f, 0f, 120, default, 1.3f);
                    dust.velocity = dir * Main.rand.NextFloat(3f, 6f);
                    dust.noGravity = true;
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SpawnWaterDust(18);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                    Vector2 spawn = new Vector2(NPC.Center.X + dir * 34f, NPC.Bottom.Y - 36f);

                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        spawn,
                        new Vector2(dir * 7.5f, 0f),
                        ModContent.ProjectileType<TideWave>(),
                        20,
                        10f
                    );
                }
            }

            if (AttackTimer >= windup + after)
            {
                BackToChase();
            }
        }

        // ------------------------------------------------------------------
        // Poder 4: Abertura Abissal (concha aberta e jato de agua)
        // ------------------------------------------------------------------

        private void UpdateAbyssalOpening(Player player)
        {
            const int windup = 44;
            const int openAfter = 58;

            AttackTimer += 1f;
            NPC.velocity *= 0.85f;

            Vector2 core = NPC.Center + new Vector2(0f, -4f);

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SpawnWaterDust(10);
            }

            // Concha aberta: nucleo exposto durante todo o ataque.
            NPC.takenDamageMultiplier = ShellOpen;

            if (AttackTimer <= windup)
            {
                if (AttackTimer <= 38f)
                {
                    abyssAim = (player.Center - core).SafeNormalize(Vector2.UnitX);
                }

                // Aviso: linha de agua apontando para o jogador.
                for (int i = 0; i < 2; i++)
                {
                    float dist = 46f + AttackTimer * 21f + i * 150f + Main.rand.NextFloat(-28f, 28f);

                    if (dist < 1100f)
                    {
                        Vector2 pos = core + abyssAim * dist;
                        Dust dust = Dust.NewDustDirect(pos, 4, 4, DustID.Water, 0f, 0f, 110, default, 1.1f + AttackTimer * 0.015f);
                        dust.velocity *= 0.2f;
                        dust.noGravity = true;
                    }
                }

                // Nucleo pulsando.
                if (AttackTimer % 3f == 0f)
                {
                    Dust dust = Dust.NewDustDirect(core + Main.rand.NextVector2Circular(18f, 18f), 4, 4, DustID.Water, 0f, 0f, 110, default, 1.5f);
                    dust.noGravity = true;
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SpawnWaterDust(16);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        core + abyssAim * 48f,
                        abyssAim * 24f,
                        ModContent.ProjectileType<AbyssalBeam>(),
                        30,
                        8f
                    );
                }
            }

            // Depois do tiro a concha continua aberta: hora de bater.
            if (AttackTimer >= windup + 1f + openAfter)
            {
                BackToChase();
            }
        }

        private void SpawnWaterDust(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    NPC.position,
                    NPC.width,
                    NPC.height,
                    DustID.Water,
                    Main.rand.NextFloat(-2.2f, 2.2f),
                    Main.rand.NextFloat(-3.2f, -0.8f),
                    110,
                    default,
                    1.4f);
                dust.noGravity = true;
            }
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

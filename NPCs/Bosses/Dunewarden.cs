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
    // Warden do deserto. Servo e tranca da runa de Sanblo.
    // Identidade: piramide viva. Luta com geometria, alinhamento e
    // reorganizacao espacial. Flutua, sem bracos e sem pernas.
    //   1. Geometria Instavel: tres pontos viram um triangulo; a descarga
    //      atravessa as linhas depois do aviso.
    //   2. Distorcao: inclina o corpo e empurra o jogador para o lado.
    //   3. Camara Interna: abre o centro e dispara uma descarga reta.
    //   4. Reorganizacao: placas giram em volta do nucleo; o nucleo fica
    //      exposto, mas as placas bloqueiam a aproximacao.
    // Uma fase so.
    public class Dunewarden : VirelithBoss
    {
        private const int AttackTriangle = 1;
        private const int AttackDistortion = 2;
        private const int AttackChamber = 3;
        private const int AttackReorganize = 4;

        private const int Cooldown = 62;

        private float tiltTarget;
        private Vector2 chamberAim;

        protected override bool HasPhaseTwo => false;

        public override string Texture => "Pelolelo/Assets/NPCs/Bosses/Dunewarden";

        protected override Vector3 LightColor => new Vector3(0.35f, 0.27f, 0.12f);
        protected override int DustType => DustID.Sand;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[NPC.type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.scale = 1f;
            NPC.width = 96;
            NPC.height = 96;
            NPC.damage = 20;
            NPC.defense = 8;
            NPC.lifeMax = 1800;
            NPC.knockBackResist = 0f;
            NPC.value = Item.buyPrice(gold: 3);
            NPC.aiStyle = -1;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath6;
            Music = MusicID.Boss2;
            NPC.alpha = 255;
            NPC.dontTakeDamage = true;
            State = StateSpawn;
        }

        protected override bool CanFightHere(Player player)
        {
            return player.ZoneDesert && player.ZoneOverworldHeight;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LivingBark>(), 1, 6, 12));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RootFiber>(), 1, 3, 6));
        }

        protected override void UpdateFight(Player player)
        {
            // A piramide sempre flutua.
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.rotation = MathHelper.Lerp(NPC.rotation, tiltTarget, 0.14f);

            switch ((int)Attack)
            {
                case AttackTriangle:
                    UpdateTriangle(player);
                    break;

                case AttackDistortion:
                    UpdateDistortion(player);
                    break;

                case AttackChamber:
                    UpdateChamber(player);
                    break;

                case AttackReorganize:
                    UpdateReorganize(player);
                    break;

                default:
                    UpdateChase(player);
                    break;
            }
        }

        private void UpdateChase(Player player)
        {
            tiltTarget = 0f;

            // Flutua a uma distancia do jogador, balancando devagar.
            float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
            Vector2 target = new Vector2(player.Center.X - dir * 215f, player.Center.Y - 195f);
            Vector2 to = target - NPC.Center;
            float dist = to.Length();
            Vector2 desired = dist > 24f
                ? to / dist * MathHelper.Clamp(dist * 0.045f, 1.0f, 5.4f)
                : Vector2.Zero;

            desired.Y += (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.4f + NPC.whoAmI) * 0.35f;
            NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.07f);

            if (Main.rand.NextBool(8))
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Sand, 0f, 1.5f, 120, default, 1.1f);
                dust.noGravity = true;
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
            tiltTarget = 0f;
            NPC.takenDamageMultiplier = 1f;

            int next = (int)ScratchB % 4;
            ScratchB += 1f;

            Attack = next == 0
                ? AttackTriangle
                : next == 1
                    ? AttackDistortion
                    : next == 2
                        ? AttackChamber
                        : AttackReorganize;
        }

        // ------------------------------------------------------------------
        // Poder 1: Geometria Instavel (triangulo de energia no chao)
        // ------------------------------------------------------------------

        private void UpdateTriangle(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity *= 0.92f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        new Vector2(player.Center.X, player.Bottom.Y - 8f),
                        Vector2.Zero,
                        ModContent.ProjectileType<GeoTriangle>(),
                        0,
                        0f,
                        ai0: NPC.whoAmI
                    );
                }
            }

            if (AttackTimer >= 60f)
            {
                BackToChase();
            }
        }

        // ------------------------------------------------------------------
        // Poder 2: Distorcao (corrente de areia empurra para o lado)
        // ------------------------------------------------------------------

        private void UpdateDistortion(Player player)
        {
            const int windup = 26;
            const int pushEnd = 78;

            AttackTimer += 1f;
            NPC.velocity *= 0.92f;

            if (AttackTimer == 1f)
            {
                ScratchA = player.Center.X >= NPC.Center.X ? 1f : -1f;
                tiltTarget = ScratchA * 0.22f;
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            float pushDir = ScratchA;

            if (AttackTimer <= windup)
            {
                // Aviso: areia ja comecando a correr para o lado.
                if (AttackTimer % 2f == 0f)
                {
                    SpawnSandStreak(player, pushDir, 1.5f);
                }

                return;
            }

            if (AttackTimer <= pushEnd)
            {
                for (int i = 0; i < 2; i++)
                {
                    SpawnSandStreak(player, pushDir, 6f);
                }

                if (Main.netMode != NetmodeID.MultiplayerClient && player.active && !player.dead)
                {
                    float along = player.velocity.X * pushDir;

                    if (along < 4.2f)
                    {
                        player.velocity.X += pushDir * 0.26f;
                    }
                }

                return;
            }

            tiltTarget = 0f;

            if (AttackTimer >= pushEnd + 14f)
            {
                BackToChase();
            }
        }

        private void SpawnSandStreak(Player player, float dir, float speed)
        {
            Vector2 spawn = new Vector2(
                player.Center.X + Main.rand.NextFloat(-340f, 340f),
                player.Center.Y + Main.rand.NextFloat(-130f, 60f));
            Dust dust = Dust.NewDustDirect(spawn, 6, 6, DustID.Sand, dir * speed, Main.rand.NextFloat(-0.4f, 0.4f), 110, default, 1.4f);
            dust.noGravity = true;
        }

        // ------------------------------------------------------------------
        // Poder 3: Camara Interna (abre o centro e dispara em linha reta)
        // ------------------------------------------------------------------

        private void UpdateChamber(Player player)
        {
            const int windup = 40;

            AttackTimer += 1f;
            NPC.velocity *= 0.9f;

            Vector2 core = NPC.Center + new Vector2(0f, 4f);

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer <= windup)
            {
                // Mira no jogador ate pouco antes do disparo.
                if (AttackTimer <= 36f)
                {
                    chamberAim = (player.Center - core).SafeNormalize(Vector2.UnitX);
                }

                // Linha de aviso: a piramide esta abrindo.
                float maxDist = 1100f;

                for (int i = 0; i < 2; i++)
                {
                    float dist = 50f + AttackTimer * 22f + i * 160f + Main.rand.NextFloat(-30f, 30f);

                    if (dist < maxDist)
                    {
                        SpawnGoldDust(core + chamberAim * dist, 0.8f + AttackTimer * 0.02f);
                    }
                }

                // Nucleo brilhando.
                if (AttackTimer % 3f == 0f)
                {
                    SpawnGoldDust(core + Main.rand.NextVector2Circular(18f, 18f), 1.4f);
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
                SpawnDust(10, true);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        core + chamberAim * 46f,
                        chamberAim * 26f,
                        ModContent.ProjectileType<GeoBeam>(),
                        30,
                        8f
                    );
                }
            }

            if (AttackTimer >= windup + 34f)
            {
                BackToChase();
            }
        }

        // ------------------------------------------------------------------
        // Poder 4: Reorganizacao (placas giram em volta do nucleo)
        // ------------------------------------------------------------------

        private void UpdateReorganize(Player player)
        {
            const int openTick = 8;
            const int end = 160;

            AttackTimer += 1f;
            NPC.velocity *= 0.9f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer == openTick)
            {
                // Nucleo exposto, placas bloqueando em volta.
                NPC.takenDamageMultiplier = 1.35f;

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            NPC.Center,
                            Vector2.Zero,
                            ModContent.ProjectileType<PyramidPlate>(),
                            20,
                            4f,
                            ai0: NPC.whoAmI,
                            ai1: i
                        );
                    }
                }
            }

            tiltTarget = 0.1f * (float)Math.Sin(AttackTimer * 0.08f);

            if (AttackTimer % 4f == 0f)
            {
                SpawnGoldDust(NPC.Center + Main.rand.NextVector2Circular(24f, 24f), 1.2f);
            }

            if (AttackTimer >= end)
            {
                BackToChase();
            }
        }

        private void SpawnGoldDust(Vector2 pos, float scale)
        {
            Dust dust = Dust.NewDustDirect(pos, 4, 4, DustID.Torch, 0f, 0f, 110, default, scale);
            dust.velocity *= 0.2f;
            dust.noGravity = true;
        }

        private void BackToChase()
        {
            Attack = 0f;
            AttackTimer = 0f;
            ScratchA = 0f;
            tiltTarget = 0f;
            NPC.rotation = 0f;
            NPC.dontTakeDamage = false;
            NPC.takenDamageMultiplier = 1f;
        }
    }
}

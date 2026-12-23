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
    // Warden do gelo. Servo e tranca da runa de Nix.
    // Identidade: cervo congelado, um animal de impacto. Nao cria armadilhas
    // nem estruturas: o perigo e o peso e as investidas.
    //   1. Investida dos Chifres: aviso longo; se erra a parede, fica tonto.
    //   2. Pisoteio Congelante: patas dianteiras no chao, onda de gelo na superficie.
    //   3. Sopro Invernal: cone frontal de ar gelado, com preparo visivel.
    //   4. Ruptura dos Chifres: fragmentos em volta; depois a cabeca fica baixa.
    // Uma fase so.
    public class Frostwarden : VirelithBoss
    {
        private const int AttackCharge = 1;
        private const int AttackStomp = 2;
        private const int AttackStunned = 3;
        private const int AttackBreath = 4;
        private const int AttackHornBurst = 5;
        private const int AttackSkid = 6;

        private const int Cooldown = 52;

        private Vector2 breathAim;

        protected override bool HasPhaseTwo => false;

        public override string Texture => "Pelolelo/Assets/NPCs/Bosses/Frostwarden";

        protected override Vector3 LightColor => new Vector3(0.2f, 0.3f, 0.45f);
        protected override int DustType => DustID.Snow;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[NPC.type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.scale = 1f;
            NPC.width = 116;
            NPC.height = 104;
            NPC.damage = 22;
            NPC.defense = 10;
            NPC.lifeMax = 3200;
            NPC.knockBackResist = 0f;
            NPC.value = Item.buyPrice(gold: 5);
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
            return player.ZoneSnow;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LivingBark>(), 1, 10, 18));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RootFiber>(), 1, 4, 9));
        }

        protected override bool CanHitPlayerNow()
        {
            // Atordoado de cara na parede: nao machuca quem encosta.
            return (int)Attack != AttackStunned;
        }

        protected override void UpdateFight(Player player)
        {
            switch ((int)Attack)
            {
                case AttackCharge:
                    UpdateCharge(player);
                    break;

                case AttackStomp:
                    UpdateStomp(player);
                    break;

                case AttackStunned:
                    UpdateStunned(player);
                    break;

                case AttackSkid:
                    UpdateSkid(player);
                    break;

                case AttackBreath:
                    UpdateBreath(player);
                    break;

                case AttackHornBurst:
                    UpdateHornBurst(player);
                    break;

                default:
                    UpdateChase(player);
                    break;
            }
        }

        private void UpdateChase(Player player)
        {
            // Passo pesado de cervo: anda firme e da pequenos pulos.
            WalkToward(player, 3.0f, 130f, 0.2f);
            JumpIfBlocked(player, 9.0f);

            AttackTimer += 1f;

            if (NPC.velocity.Y == 0f && AttackTimer % 85f == 1f)
            {
                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                NPC.velocity = new Vector2(dir * 4.4f, -8.2f);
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
                ? AttackCharge
                : next == 1
                    ? AttackStomp
                    : next == 2
                        ? AttackBreath
                        : AttackHornBurst;
        }

        // ------------------------------------------------------------------
        // Poder 1: Investida dos Chifres (bem telegrafada, pune quem erra)
        // ------------------------------------------------------------------

        private void UpdateCharge(Player player)
        {
            const int windup = 34;
            const int chargeTicks = 56;

            AttackTimer += 1f;

            if (AttackTimer <= windup)
            {
                // Prepara: cabeca baixa, patas raspando o chao.
                NPC.velocity.X *= 0.6f;

                if (AttackTimer == 1f)
                {
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                }

                if (AttackTimer % 5f == 0f)
                {
                    SpawnDust(2, true);
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                ScratchA = player.Center.X >= NPC.Center.X ? 1f : -1f;
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
            }

            if (AttackTimer <= windup + chargeTicks)
            {
                NPC.velocity.X = ScratchA * 15.5f;

                if (AttackTimer % 3f == 0f)
                {
                    SpawnDust(2, true);
                }

                if (NPC.collideX)
                {
                    // Errou: bateu na parede e ficou tonto.
                    Attack = AttackStunned;
                    AttackTimer = 0f;
                    NPC.velocity = Vector2.Zero;
                    SpawnDust(14, true);
                    SoundEngine.PlaySound(SoundID.Dig, NPC.Center);
                }

                return;
            }

            if (AttackTimer == windup + chargeTicks + 1f)
            {
                // Passou direto e freiou: janela curta.
                Attack = AttackSkid;
                AttackTimer = 0f;
                NPC.takenDamageMultiplier = 1.25f;
            }
        }

        private void UpdateStunned(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.6f;
            NPC.takenDamageMultiplier = 1.5f;

            if (AttackTimer % 6f == 0f)
            {
                SpawnDust(2);
            }

            if (AttackTimer >= 75f)
            {
                BackToChase();
            }
        }

        private void UpdateSkid(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.74f;
            NPC.takenDamageMultiplier = 1.25f;

            if (AttackTimer % 5f == 0f)
            {
                SpawnDust(2, true);
            }

            if (AttackTimer >= 42f || Math.Abs(NPC.velocity.X) < 0.6f)
            {
                BackToChase();
            }
        }

        // ------------------------------------------------------------------
        // Poder 2: Pisoteio Congelante (onda de gelo na superficie)
        // ------------------------------------------------------------------

        private void UpdateStomp(Player player)
        {
            const int windup = 26;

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
                    SpawnDust(2, true);
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SpawnDust(20, true);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int type = ModContent.ProjectileType<IceWave>();
                    Vector2 spawn = new Vector2(NPC.Center.X, NPC.Bottom.Y - 24f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), spawn + new Vector2(30f, 0f), new Vector2(8.5f, 0f), type, 22, 6f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), spawn - new Vector2(30f, 0f), new Vector2(-8.5f, 0f), type, 22, 6f);
                }
            }

            if (AttackTimer >= windup + 30f)
            {
                BackToChase();
            }
        }

        // ------------------------------------------------------------------
        // Poder 3: Sopro Invernal (cone frontal de ar gelado)
        // ------------------------------------------------------------------

        private void UpdateBreath(Player player)
        {
            const int windup = 28;
            const int blow = 32;

            AttackTimer += 1f;
            NPC.velocity.X *= 0.75f;

            Vector2 origin = NPC.Center + new Vector2(0f, -8f);

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer <= windup)
            {
                // Aviso: linha de neve apontando para o jogador.
                breathAim = (player.Center - origin).SafeNormalize(Vector2.UnitX);

                for (int i = 0; i < 2; i++)
                {
                    float dist = 60f + AttackTimer * 16f + i * 90f;

                    if (dist > 660f)
                    {
                        continue;
                    }

                    SpawnDustAt(origin + breathAim * dist);
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
            }

            if (AttackTimer <= windup + blow)
            {
                Vector2 forward = new Vector2(breathAim.X, 0f).SafeNormalize(Vector2.UnitX);

                for (int i = 0; i < 3; i++)
                {
                    float dist = Main.rand.NextFloat(40f, 640f);
                    float spread = Main.rand.NextFloat(-0.35f, 0.35f) * dist;
                    Vector2 pos = origin + breathAim * dist + new Vector2(0f, spread - 20f);
                    Dust dust = Dust.NewDustDirect(pos, 6, 6, DustID.Snow, 0f, 0f, 110, default, 1.4f);
                    dust.velocity = forward * 5f + new Vector2(0f, -0.4f);
                    dust.noGravity = true;
                }

                Vector2 diff = player.Center - origin;
                float forwardDist = Vector2.Dot(diff, breathAim);
                float sideDist = Math.Abs(Vector2.Dot(diff, new Vector2(-breathAim.Y, breathAim.X)));

                if (forwardDist > 0f && forwardDist < 640f && sideDist < 40f + forwardDist * 0.3f)
                {
                    player.AddBuff(BuffID.Slow, 90);
                    player.velocity += breathAim * 0.35f;

                    if (Main.netMode != NetmodeID.MultiplayerClient && !player.immune)
                    {
                        int hitDir = breathAim.X >= 0f ? 1 : -1;
                        player.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), 14, hitDir);
                    }
                }

                return;
            }

            if (AttackTimer >= windup + blow + 8f)
            {
                BackToChase();
            }
        }

        // ------------------------------------------------------------------
        // Poder 4: Ruptura dos Chifres (fragmentos em volta, depois vulneravel)
        // ------------------------------------------------------------------

        private void UpdateHornBurst(Player player)
        {
            const int windup = 28;
            const int openTicks = 54;

            AttackTimer += 1f;
            NPC.velocity.X *= 0.65f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer <= windup)
            {
                // Chifres brilhando.
                for (int i = 0; i < 2; i++)
                {
                    float angle = AttackTimer * 0.5f + i * MathHelper.Pi;
                    SpawnDustAt(NPC.Center + new Vector2(0f, -NPC.height * 0.3f) + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 52f);
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
                SpawnDust(14, true);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Vector2 origin = NPC.Center + new Vector2(0f, -NPC.height * 0.2f);
                    int count = 10;
                    int type = ModContent.ProjectileType<FrostShard>();

                    for (int i = 0; i < count; i++)
                    {
                        float angle = MathHelper.TwoPi * i / count + 0.2f;
                        Vector2 velocity = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 6.8f;

                        // ai0 = 1: sem perseguicao, direcao fixa.
                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            origin,
                            velocity,
                            type,
                            16,
                            3f,
                            ai0: 1f
                        );
                    }
                }
            }

            if (AttackTimer <= windup + 1f + openTicks)
            {
                // Cabeca baixa: vulneravel.
                NPC.takenDamageMultiplier = 1.4f;

                if (AttackTimer % 6f == 0f)
                {
                    SpawnDust(2);
                }

                return;
            }

            BackToChase();
        }

        private void SpawnDustAt(Vector2 pos)
        {
            Dust dust = Dust.NewDustDirect(pos, 4, 4, DustID.Snow, 0f, 0f, 110, default, 1.3f);
            dust.noGravity = true;
            dust.velocity *= 0.3f;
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

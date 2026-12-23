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
    // Warden do gelo. Servo e tranca da runa de Nix.
    // Identidade: cervo de gelo. Investe com chifres de estaca (e fica preso
    // na parede quando erra), pula esmagando com anel de estacas, cospe uma
    // rajada de gelo de longe que deixa lento e solta uma nova de gelo para
    // punir quem cola nele. Uma fase so.
    public class Frostwarden : VirelithBoss
    {
        private const int AttackCharge = 1;
        private const int AttackLeap = 2;
        private const int AttackStunned = 3;
        private const int AttackBreath = 4;
        private const int AttackNova = 5;

        private const int Cooldown = 50;

        protected override bool HasPhaseTwo => false;

        public override string Texture => "Pelolelo/Assets/NPCs/Bosses/Frostwarden";

        protected override Vector3 LightColor => new Vector3(0.2f, 0.3f, 0.45f);
        protected override int DustType => DustID.Smoke;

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

                case AttackLeap:
                    UpdateLeap(player);
                    break;

                case AttackStunned:
                    UpdateStunned(player);
                    break;

                case AttackBreath:
                    UpdateBreath(player);
                    break;

                case AttackNova:
                    UpdateNova(player);
                    break;

                default:
                    UpdateChase(player);
                    break;
            }
        }

        private void UpdateChase(Player player)
        {
            WalkToward(player, 3.8f, 130f, 0.24f);
            JumpIfBlocked(player, 9.5f);

            // Pulos para nao ficar parado e para encurtar distancia.
            AttackTimer += 1f;

            if (NPC.velocity.Y == 0f && AttackTimer % 68f == 1f)
            {
                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                NPC.velocity = new Vector2(dir * 5.2f, -9.5f);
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

            int next = (int)ScratchB % 4;
            ScratchB += 1f;

            Attack = next == 0
                ? AttackCharge
                : next == 1
                    ? AttackLeap
                    : next == 2
                        ? AttackBreath
                        : AttackNova;
        }

        // ------------------------------------------------------------------
        // Poder 1: investida com chifres de estaca
        // ------------------------------------------------------------------

        private void UpdateCharge(Player player)
        {
            const int windup = 22;

            AttackTimer += 1f;

            if (AttackTimer <= windup)
            {
                NPC.velocity.X *= 0.7f;

                if (AttackTimer == 1f)
                {
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                }

                if (AttackTimer % 5f == 0f)
                {
                    SpawnDust(2);
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                ScratchA = player.Center.X >= NPC.Center.X ? 1f : -1f;
            }

            NPC.velocity.X = ScratchA * 14.5f;

            // Deixa estacas de gelo no caminho.
            if (AttackTimer % 7f == 0f)
            {
                SpawnIceShard(new Vector2(NPC.Center.X, NPC.Bottom.Y - 20f));
            }

            if (NPC.collideX || AttackTimer >= windup + 50f)
            {
                // Bateu na parede ou terminou a investida: para e fica aberto.
                Attack = AttackStunned;
                AttackTimer = 0f;
                NPC.velocity = Vector2.Zero;
                SpawnDust(10, true);
                SoundEngine.PlaySound(SoundID.Dig, NPC.Center);
            }
        }

        private void UpdateStunned(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.6f;

            if (AttackTimer % 6f == 0f)
            {
                SpawnDust(2);
            }

            if (AttackTimer >= 55f)
            {
                BackToChase();
            }
        }

        // ------------------------------------------------------------------
        // Poder 2: salto que esmaga com anel de estacas
        // ------------------------------------------------------------------

        private void UpdateLeap(Player player)
        {
            AttackTimer += 1f;

            if (AttackTimer == 1f)
            {
                // Salto longo mirando no jogador, para pegar quem fica longe.
                float dx = player.Center.X - NPC.Center.X;
                float dir = dx >= 0f ? 1f : -1f;
                float jumpX = MathHelper.Clamp(Math.Abs(dx) / 55f, 2.5f, 9.5f) * dir;
                float jumpY = -13.2f - MathHelper.Clamp(Math.Abs(dx) / 400f, 0f, 2.6f);
                NPC.velocity = new Vector2(jumpX, jumpY);
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
            }

            if (AttackTimer > 12f && NPC.velocity.Y == 0f)
            {
                SpawnDust(12, true);
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

                Vector2 feet = new Vector2(NPC.Center.X, NPC.Bottom.Y - 20f);
                SpawnIceShard(feet + new Vector2(-55f, 0f));
                SpawnIceShard(feet + new Vector2(55f, 0f));
                SpawnIceShard(feet + new Vector2(-110f, 0f));
                SpawnIceShard(feet + new Vector2(110f, 0f));
                SpawnIceShard(feet + new Vector2(-165f, 0f));
                SpawnIceShard(feet + new Vector2(165f, 0f));

                if (Vector2.Distance(player.Center, NPC.Center) < 120f)
                {
                    player.AddBuff(BuffID.Slow, 100);
                }

                BackToChase();
                return;
            }

            if (AttackTimer > 200f)
            {
                BackToChase();
            }
        }

        // ------------------------------------------------------------------
        // Poder 3: sopro gelado de longe (congela e lanca bolas de gelo)
        // ------------------------------------------------------------------

        private void UpdateBreath(Player player)
        {
            const int windup = 22;
            const int blow = 30;

            AttackTimer += 1f;
            NPC.velocity.X *= 0.8f;

            Vector2 origin = NPC.Center + new Vector2(0f, -8f);
            Vector2 aim = (player.Center - origin).SafeNormalize(Vector2.UnitX);

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer <= windup)
            {
                // Aviso: linha de neve apontando para o jogador.
                for (int i = 0; i < 2; i++)
                {
                    float dist = 60f + AttackTimer * 16f + i * 90f;

                    if (dist > 660f)
                    {
                        continue;
                    }

                    SpawnDustAt(origin + aim * dist);
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                // Rajada de bolas de gelo miradas no jogador.
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    for (int i = -1; i <= 1; i++)
                    {
                        Vector2 velocity = aim.RotatedBy(i * 0.14f) * 7.2f;

                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            origin,
                            velocity,
                            ModContent.ProjectileType<FrostShard>(),
                            15,
                            3f
                        );
                    }
                }

                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
            }

            if (AttackTimer <= windup + blow)
            {
                Vector2 forward = new Vector2(aim.X, 0f).SafeNormalize(Vector2.UnitX);

                for (int i = 0; i < 3; i++)
                {
                    float dist = Main.rand.NextFloat(40f, 640f);
                    float spread = Main.rand.NextFloat(-0.35f, 0.35f) * dist;
                    Vector2 pos = origin + aim * dist + new Vector2(0f, spread - 20f);
                    Dust dust = Dust.NewDustDirect(pos, 6, 6, DustID.Snow, 0f, 0f, 110, default, 1.4f);
                    dust.velocity = forward * 5f + new Vector2(0f, -0.4f);
                    dust.noGravity = true;
                }

                Vector2 diff = player.Center - origin;
                float forwardDist = Vector2.Dot(diff, aim);
                float sideDist = Math.Abs(Vector2.Dot(diff, new Vector2(-aim.Y, aim.X)));

                if (forwardDist > 0f && forwardDist < 640f && sideDist < 40f + forwardDist * 0.3f)
                {
                    player.AddBuff(BuffID.Slow, 90);
                    player.velocity += aim * 0.35f;
                }

                return;
            }

            if (AttackTimer >= windup + blow + 8f)
            {
                BackToChase();
            }
        }

        // ------------------------------------------------------------------
        // Poder 4: nova de gelo (empurra e cerca quem cola no boss)
        // ------------------------------------------------------------------

        private void UpdateNova(Player player)
        {
            const int windup = 24;

            AttackTimer += 1f;
            NPC.velocity.X *= 0.7f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer <= windup)
            {
                for (int i = 0; i < 2; i++)
                {
                    float angle = MathHelper.TwoPi * (i / 2f + AttackTimer * 0.01f);
                    Vector2 pos = NPC.Center + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle) * 0.5f) * (44f + AttackTimer * 2.2f);
                    SpawnDustAt(pos);
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                int count = 10;

                for (int i = 0; i < count; i++)
                {
                    float angle = MathHelper.TwoPi * i / count;
                    Vector2 offset = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle) * 0.55f) * 86f;
                    SpawnIceShard(NPC.Center + new Vector2(offset.X, offset.Y + NPC.height * 0.35f));
                }

                SpawnDust(18, true);

                Vector2 diff = player.Center - NPC.Center;

                if (diff.Length() < 150f)
                {
                    Vector2 dir = diff.SafeNormalize(Vector2.UnitX);
                    player.velocity = dir * 9f + new Vector2(0f, -3f);
                }
            }

            if (AttackTimer >= 48f)
            {
                BackToChase();
            }
        }

        private void SpawnDustAt(Vector2 pos)
        {
            Dust dust = Dust.NewDustDirect(pos, 4, 4, DustID.Snow, 0f, 0f, 110, default, 1.3f);
            dust.noGravity = true;
            dust.velocity *= 0.3f;
        }

        private void SpawnIceShard(Vector2 position)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                position,
                Vector2.Zero,
                ModContent.ProjectileType<IceShard>(),
                16,
                1f
            );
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

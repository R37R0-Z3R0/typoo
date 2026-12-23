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
    // Identidade: escaravelho das areias. Se enterra para aparecer debaixo do
    // jogador, joga bolas de areia que quicam, cria areia movedica e puxa a
    // presa com uma boca de areia. Uma fase so.
    public class Dunewarden : VirelithBoss
    {
        private const int AttackBoulder = 1;
        private const int AttackBurrow = 2;
        private const int AttackQuicksand = 3;
        private const int AttackMaw = 4;

        private const int Cooldown = 52;

        protected override bool HasPhaseTwo => false;

        // Enterrado: nao pode ser teleportado pelo anti-camp nem machucar por contato.
        protected override bool SuppressAntiCamp => (int)Attack == AttackBurrow;

        protected override bool CanHitPlayerNow()
        {
            return (int)Attack != AttackBurrow;
        }

        public override string Texture => "Pelolelo/Assets/NPCs/Bosses/Dunewarden";

        protected override Vector3 LightColor => new Vector3(0.28f, 0.22f, 0.1f);
        protected override int DustType => DustID.Dirt;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[NPC.type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.scale = 1f;
            NPC.width = 104;
            NPC.height = 80;
            NPC.damage = 16;
            NPC.defense = 6;
            NPC.lifeMax = 1800;
            NPC.knockBackResist = 0f;
            NPC.value = Item.buyPrice(gold: 3);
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
            return player.ZoneDesert && player.ZoneOverworldHeight;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LivingBark>(), 1, 6, 12));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RootFiber>(), 1, 3, 6));
        }

        protected override void UpdateFight(Player player)
        {
            switch ((int)Attack)
            {
                case AttackBoulder:
                    UpdateBoulder(player);
                    break;

                case AttackBurrow:
                    UpdateBurrow(player);
                    break;

                case AttackQuicksand:
                    UpdateQuicksand(player);
                    break;

                case AttackMaw:
                    UpdateMaw(player);
                    break;

                default:
                    UpdateChase(player);
                    break;
            }
        }

        private void UpdateChase(Player player)
        {
            WalkToward(player, 3.4f, 150f, 0.22f);
            JumpIfBlocked(player, 9.2f);

            // Pulinhos curtos para nao ficar parado.
            AttackTimer += 1f;

            if (NPC.velocity.Y == 0f && AttackTimer % 55f == 1f)
            {
                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                NPC.velocity = new Vector2(dir * 4.8f, -7.5f);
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
                ? AttackBoulder
                : next == 1
                    ? AttackBurrow
                    : next == 2
                        ? AttackQuicksand
                        : AttackMaw;
        }

        // ------------------------------------------------------------------
        // Poder 1: bolas de areia que quicam
        // ------------------------------------------------------------------

        private void UpdateBoulder(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.78f;

            if (AttackTimer == 12f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SpawnBoulder(player, 0f);
            }

            if (AttackTimer == 24f)
            {
                SpawnBoulder(player, 0.22f);
            }

            if (AttackTimer >= 42f)
            {
                BackToChase();
            }
        }

        private void SpawnBoulder(Player player, float angleOffset)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
            float distance = Math.Min(Math.Abs(player.Center.X - NPC.Center.X), 900f);
            float speedX = 5.5f + distance / 900f * 3f;

            Vector2 velocity = new Vector2(dir * speedX, -6.2f).RotatedBy(angleOffset * dir);
            Vector2 spawn = NPC.Center + new Vector2(0f, -NPC.height * 0.15f);

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                spawn,
                velocity,
                ModContent.ProjectileType<SandBoulder>(),
                18,
                2f
            );
        }

        // ------------------------------------------------------------------
        // Poder 2: se enterra e ataca debaixo do jogador
        // ------------------------------------------------------------------

        private void UpdateBurrow(Player player)
        {
            const int sink = 12;
            const int hidden = 34;
            const int emerge = 16;

            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            AttackTimer += 1f;

            if (AttackTimer <= sink)
            {
                // Afunda: some devagar enquanto levanta poeira.
                NPC.velocity = new Vector2(0f, 2.2f);
                NPC.alpha = (int)MathHelper.Lerp(0f, 255f, AttackTimer / sink);
                SpawnDust(4, true);

                if (AttackTimer == 1f)
                {
                    SoundEngine.PlaySound(SoundID.Dig, NPC.Center);
                    ScratchA = Main.rand.NextBool() ? 1f : -1f;
                }

                return;
            }

            if (AttackTimer <= sink + hidden)
            {
                // Escondido: anda rapido debaixo da terra ate o jogador.
                if (AttackTimer == sink + 1f)
                {
                    NPC.alpha = 255;
                    NPC.velocity = Vector2.Zero;
                }

                Vector2 target = FindGroundNearPlayer(player, 2, (int)ScratchA);
                NPC.Center = Vector2.Lerp(NPC.Center, target, 0.4f);

                // Monte de areia correndo pelo chao.
                for (int i = 0; i < 2; i++)
                {
                    Vector2 pos = new Vector2(
                        NPC.Center.X + Main.rand.NextFloat(-34f, 34f),
                        NPC.Bottom.Y - 6f
                    );
                    Dust dust = Dust.NewDustDirect(pos, 8, 8, DustID.Sand, Main.rand.NextFloat(-2.5f, 2.5f), Main.rand.NextFloat(-3.5f, -1f), 100, default, 1.6f);
                    dust.noGravity = true;
                }

                if (AttackTimer == sink + hidden)
                {
                    NPC.Center = target;
                }

                return;
            }

            if (AttackTimer <= sink + hidden + emerge)
            {
                // Sai debaixo do jogador: pula, levanta areia e cospe bolas de areia.
                float elapsed = AttackTimer - sink - hidden - 1f;

                if (AttackTimer == sink + hidden + 1f)
                {
                    NPC.alpha = 255;
                    NPC.noGravity = false;
                    NPC.noTileCollide = false;

                    float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                    NPC.velocity = new Vector2(dir * 3.5f, -9.5f);
                    SpawnDust(22, true);
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        for (int i = -1; i <= 1; i++)
                        {
                            Vector2 velocity = new Vector2(dir * 3.2f + i * 2.6f, -8.2f);

                            Projectile.NewProjectile(
                                NPC.GetSource_FromAI(),
                                NPC.Center + new Vector2(0f, -20f),
                                velocity,
                                ModContent.ProjectileType<SandGlob>(),
                                16,
                                1.5f
                            );
                        }
                    }
                }

                NPC.alpha = (int)MathHelper.Lerp(255f, 0f, MathHelper.Clamp(elapsed / (emerge - 2f), 0f, 1f));
                SpawnDust(2, true);
                return;
            }

            NPC.alpha = 0;
            NPC.dontTakeDamage = false;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            BackToChase();
        }

        // ------------------------------------------------------------------
        // Poder 3: areia movedica
        // ------------------------------------------------------------------

        private void UpdateQuicksand(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.8f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer == 14f || AttackTimer == 22f || AttackTimer == 30f)
            {
                int index = (int)((AttackTimer - 14f) / 8f);
                SpawnGlob(player, (index - 1) * 150f);
            }

            if (AttackTimer >= 46f)
            {
                BackToChase();
            }
        }

        private void SpawnGlob(Player player, float offsetX)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Vector2 spawn = NPC.Center + new Vector2(0f, -NPC.height * 0.25f);
            float targetX = player.Bottom.X + offsetX;
            float dx = targetX - spawn.X;
            float flightTime = MathHelper.Clamp(Math.Abs(dx) / 6.5f + 18f, 34f, 58f);
            float gravity = 0.3f;
            float velY = (player.Bottom.Y - spawn.Y - 0.5f * gravity * flightTime * flightTime) / flightTime;

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                spawn,
                new Vector2(dx / flightTime, velY),
                ModContent.ProjectileType<SandGlob>(),
                14,
                1f
            );
        }

        // ------------------------------------------------------------------
        // Poder 4: boca de areia puxa o jogador (funciona por tras de paredes)
        // ------------------------------------------------------------------

        private void UpdateMaw(Player player)
        {
            const int windup = 16;
            const int pull = 46;

            AttackTimer += 1f;
            NPC.velocity.X *= 0.7f;

            if (AttackTimer <= windup)
            {
                if (AttackTimer % 4f == 0f)
                {
                    SpawnDust(2, true);
                }

                return;
            }

            if (AttackTimer <= windup + pull)
            {
                if (AttackTimer == windup + 1f)
                {
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                }

                Vector2 toBoss = NPC.Center - player.Center;
                float distance = toBoss.Length();

                if (distance > 1f && distance < 1100f)
                {
                    float dirX = toBoss.X / distance;
                    float strength = distance > 260f ? 0.4f : 0.18f;
                    player.velocity.X = MathHelper.Clamp(player.velocity.X + dirX * strength, -9f, 9f);

                    // Dificulta pular para escapar.
                    if (player.velocity.Y < 0f)
                    {
                        player.velocity.Y *= 0.9f;
                    }
                }

                // Poeira de areia sendo sugada para a boca do boss.
                for (int i = 0; i < 2; i++)
                {
                    Vector2 spawn = player.Center + Main.rand.NextVector2Circular(220f, 160f);
                    Vector2 dir = (NPC.Center - spawn).SafeNormalize(Vector2.UnitX);
                    Dust dust = Dust.NewDustDirect(spawn, 4, 4, DustID.Sand, 0f, 0f, 120, default, 1.3f);
                    dust.velocity = dir * Main.rand.NextFloat(5f, 9f);
                    dust.noGravity = true;
                }

                return;
            }

            BackToChase();
        }

        private void BackToChase()
        {
            Attack = 0f;
            AttackTimer = 0f;
            ScratchA = 0f;
            NPC.alpha = 0;
            NPC.dontTakeDamage = false;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.takenDamageMultiplier = 1f;
        }
    }
}

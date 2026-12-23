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
    // Warden da selva. Servo e tranca da runa de Thyra.
    // Identidade: inseto vegetal construido. Combatente corpo a corpo: nao
    // controla a arena com espinhos, ele proprio e a arma.
    //   1. Corte Duplo: dois golpes rapidos em sequencia, em alturas diferentes.
    //   2. Salto Predatorio: salta para perto do jogador; o pouso e marcado antes.
    //   3. Laminas Dispersas: leque de folhas em trajetorias fixas, com vaos seguros.
    //   4. Postura de Caca: abaixa, encadeia golpes e termina aberto para contra-ataque.
    // Uma fase so.
    public class Thornwarden : VirelithBoss
    {
        private const int AttackDoubleSlash = 1;
        private const int AttackPredLeap = 2;
        private const int AttackLeafFan = 3;
        private const int AttackHuntStance = 4;

        private const int Cooldown = 46;

        private bool counterOpen;

        protected override bool HasPhaseTwo => false;

        public override string Texture => "Pelolelo/Assets/NPCs/Bosses/Thornwarden";

        protected override Vector3 LightColor => new Vector3(0.1f, 0.3f, 0.05f);
        protected override int DustType => DustID.Grass;

        protected override bool CanHitPlayerNow()
        {
            return !counterOpen;
        }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[NPC.type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.scale = 1f;
            NPC.width = 76;
            NPC.height = 136;
            NPC.damage = 20;
            NPC.defense = 8;
            NPC.lifeMax = 2700;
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
            return player.ZoneJungle;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LivingBark>(), 1, 8, 16));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RootFiber>(), 1, 4, 8));
        }

        protected override void UpdateFight(Player player)
        {
            switch ((int)Attack)
            {
                case AttackDoubleSlash:
                    UpdateDoubleSlash(player);
                    break;

                case AttackPredLeap:
                    UpdatePredLeap(player);
                    break;

                case AttackLeafFan:
                    UpdateLeafFan(player);
                    break;

                case AttackHuntStance:
                    UpdateHuntStance(player);
                    break;

                default:
                    UpdateChase(player);
                    break;
            }
        }

        private void UpdateChase(Player player)
        {
            // Pressao constante: anda rapido e pula atras do jogador.
            WalkToward(player, 3.6f, 120f, 0.3f);
            JumpIfBlocked(player, 8.8f);

            AttackTimer += 1f;

            if (NPC.velocity.Y == 0f && AttackTimer % 80f == 1f)
            {
                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                NPC.velocity = new Vector2(dir * 5.2f, -7.4f);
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
            counterOpen = false;
            NPC.takenDamageMultiplier = 1f;

            int next = (int)ScratchB % 4;
            ScratchB += 1f;

            Attack = next == 0
                ? AttackDoubleSlash
                : next == 1
                    ? AttackPredLeap
                    : next == 2
                        ? AttackLeafFan
                        : AttackHuntStance;
        }

        // ------------------------------------------------------------------
        // Poder 1: Corte Duplo (dois golpes rapidos em alturas diferentes)
        // ------------------------------------------------------------------

        private void UpdateDoubleSlash(Player player)
        {
            const int windup = 18;
            const int lungeTicks = 10;
            const int pauseEnd = windup + lungeTicks + 8;
            const int end = pauseEnd + lungeTicks + 8;

            AttackTimer += 1f;

            if (AttackTimer <= windup)
            {
                // Cruza os bracos.
                NPC.velocity.X *= 0.6f;

                if (AttackTimer == 1f)
                {
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                }

                if (AttackTimer % 4f == 0f)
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

            if (AttackTimer <= windup + lungeTicks)
            {
                // Primeiro golpe, na altura normal.
                NPC.velocity.X = ScratchA * 11.5f;

                if (AttackTimer % 2f == 0f)
                {
                    SpawnDust(2, true);
                }

                if (NPC.collideX)
                {
                    AttackTimer = pauseEnd - 7f;
                }

                return;
            }

            if (AttackTimer <= pauseEnd)
            {
                NPC.velocity.X *= 0.65f;
                return;
            }

            if (AttackTimer == pauseEnd + 1f)
            {
                ScratchA = player.Center.X >= NPC.Center.X ? 1f : -1f;
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
            }

            if (AttackTimer <= pauseEnd + lungeTicks)
            {
                // Segundo golpe, mais alto.
                NPC.velocity.X = ScratchA * 13f;
                NPC.velocity.Y = -3.0f;

                if (AttackTimer % 2f == 0f)
                {
                    SpawnDust(2, true);
                }

                if (NPC.collideX)
                {
                    AttackTimer = end - 6f;
                }

                return;
            }

            NPC.velocity.X *= 0.7f;

            if (AttackTimer >= end)
            {
                BackToChase();
            }
        }

        // ------------------------------------------------------------------
        // Poder 2: Salto Predatorio (pouso marcado no chao)
        // ------------------------------------------------------------------

        private void UpdatePredLeap(Player player)
        {
            const int windup = 22;

            AttackTimer += 1f;

            if (AttackTimer <= windup)
            {
                NPC.velocity.X *= 0.65f;

                if (AttackTimer == 1f)
                {
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                }

                if (AttackTimer % 4f == 0f)
                {
                    SpawnDust(3, true);
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                // Mira um pouco a frente do jogador e marca o ponto de pouso.
                float targetX = MathHelper.Clamp(
                    player.Center.X + player.velocity.X * 16f,
                    NPC.Center.X - 620f,
                    NPC.Center.X + 620f);
                int tileX = (int)(targetX / 16f);
                int tileY = FindFloorTileY(tileX, (int)(player.Bottom.Y / 16f));
                float groundY = tileY >= 0 ? tileY * 16f : player.Bottom.Y;

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        new Vector2(targetX, groundY - 10f),
                        Vector2.Zero,
                        ModContent.ProjectileType<GroundMark>(),
                        0,
                        0f
                    );
                }

                float flightTime = 42f;
                float dx = targetX - NPC.Center.X;
                float dy = groundY - NPC.Bottom.Y;
                float gravity = 0.4f;
                float vx = MathHelper.Clamp(dx / flightTime, -15f, 15f);
                float vy = (dy - 0.5f * gravity * flightTime * flightTime) / flightTime;

                NPC.velocity = new Vector2(vx, vy);
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
                return;
            }

            // Espera cair.
            if (ScratchA < 1f)
            {
                if (AttackTimer > windup + 10f && NPC.velocity.Y == 0f)
                {
                    ScratchA = 1f;
                    SpawnDust(18, true);
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

                    if (Main.netMode != NetmodeID.MultiplayerClient
                        && Vector2.Distance(player.Center, NPC.Center) < 112f)
                    {
                        int hitDir = player.Center.X >= NPC.Center.X ? 1 : -1;
                        player.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), 24, hitDir);
                        player.velocity.Y -= 5.5f;
                        player.velocity.X += hitDir * 4f;
                    }
                }

                if (AttackTimer > 210f)
                {
                    BackToChase();
                }

                return;
            }

            // Pousou: pequena recuperacao.
            ScratchA += 1f;
            NPC.velocity.X *= 0.7f;

            if (ScratchA > 26f)
            {
                BackToChase();
            }
        }

        // ------------------------------------------------------------------
        // Poder 3: Laminas Dispersas (leque de folhas)
        // ------------------------------------------------------------------

        private void UpdateLeafFan(Player player)
        {
            const int windup = 20;

            AttackTimer += 1f;
            NPC.velocity.X *= 0.7f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer <= windup)
            {
                // Gira os bracos: folhas girando em volta.
                for (int i = 0; i < 2; i++)
                {
                    float angle = AttackTimer * 0.4f + i * MathHelper.Pi;
                    SpawnDustAt(NPC.Center + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 62f);
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                SpawnLeafFan(player);
            }

            if (AttackTimer >= windup + 34f)
            {
                BackToChase();
            }
        }

        private void SpawnLeafFan(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Vector2 origin = NPC.Center + new Vector2(0f, -20f);
            Vector2 aim = (player.Center - origin).SafeNormalize(Vector2.UnitX);
            int type = ModContent.ProjectileType<LeafBlade>();

            // 9 folhas em leque: as velocidades alternadas deixam vaos seguros.
            for (int i = -4; i <= 4; i++)
            {
                float angle = i * 0.21f;
                float speed = i % 2 == 0 ? 8.8f : 7.0f;
                Vector2 velocity = aim.RotatedBy(angle) * speed;

                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    origin,
                    velocity,
                    type,
                    16,
                    2f
                );
            }
        }

        // ------------------------------------------------------------------
        // Poder 4: Postura de Caca (encadeia golpes e abre para contra-ataque)
        // ------------------------------------------------------------------

        private void UpdateHuntStance(Player player)
        {
            const int crouchEnd = 30;
            const int lunge1End = 44;
            const int pause1End = 54;
            const int lunge2End = 70;
            const int pause2End = 80;
            const int heavyEnd = 94;
            const int openEnd = 152;

            AttackTimer += 1f;

            if (AttackTimer <= crouchEnd)
            {
                // Abaixa o corpo e fica imovel.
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

            if (AttackTimer == crouchEnd + 1f)
            {
                ScratchA = player.Center.X >= NPC.Center.X ? 1f : -1f;
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
            }

            if (AttackTimer <= lunge1End)
            {
                NPC.velocity.X = ScratchA * 13.5f;

                if (AttackTimer % 2f == 0f)
                {
                    SpawnDust(2, true);
                }

                if (NPC.collideX)
                {
                    AttackTimer = pause1End - 6f;
                }

                return;
            }

            if (AttackTimer <= pause1End)
            {
                NPC.velocity.X *= 0.6f;
                return;
            }

            if (AttackTimer == pause1End + 1f)
            {
                ScratchA = player.Center.X >= NPC.Center.X ? 1f : -1f;
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
            }

            if (AttackTimer <= lunge2End)
            {
                NPC.velocity.X = ScratchA * 14.5f;
                NPC.velocity.Y = -1.5f;

                if (AttackTimer % 2f == 0f)
                {
                    SpawnDust(2, true);
                }

                if (NPC.collideX)
                {
                    AttackTimer = pause2End - 6f;
                }

                return;
            }

            if (AttackTimer <= pause2End)
            {
                NPC.velocity.X *= 0.6f;
                return;
            }

            if (AttackTimer == pause2End + 1f)
            {
                ScratchA = player.Center.X >= NPC.Center.X ? 1f : -1f;
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SpawnDust(12, true);

                if (Main.netMode != NetmodeID.MultiplayerClient
                    && Vector2.Distance(player.Center, NPC.Center) < 150f)
                {
                    int hitDir = player.Center.X >= NPC.Center.X ? 1 : -1;
                    player.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), 26, hitDir);
                    player.velocity = new Vector2(hitDir * 7f, -4.5f);
                }
            }

            if (AttackTimer <= heavyEnd)
            {
                NPC.velocity.X = ScratchA * 15f;

                if (AttackTimer % 2f == 0f)
                {
                    SpawnDust(2, true);
                }

                if (NPC.collideX)
                {
                    AttackTimer = heavyEnd;
                }

                return;
            }

            // Abertura: sem dano de contato e tomando mais dano.
            if (AttackTimer == heavyEnd + 1f)
            {
                counterOpen = true;
                NPC.takenDamageMultiplier = 1.5f;
            }

            NPC.velocity.X *= 0.7f;

            if (AttackTimer % 6f == 0f)
            {
                SpawnDust(2, true);
            }

            if (AttackTimer >= openEnd)
            {
                BackToChase();
            }
        }

        private int FindFloorTileY(int tileX, int nearTileY)
        {
            if (tileX < 20 || tileX > Main.maxTilesX - 21)
            {
                return -1;
            }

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
            Dust dust = Dust.NewDustDirect(pos, 4, 4, DustID.Grass, 0f, 0f, 110, default, 1.3f);
            dust.velocity *= 0.3f;
            dust.noGravity = true;
        }

        private void BackToChase()
        {
            Attack = 0f;
            AttackTimer = 0f;
            ScratchA = 0f;
            counterOpen = false;
            NPC.dontTakeDamage = false;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.takenDamageMultiplier = 1f;
        }
    }
}

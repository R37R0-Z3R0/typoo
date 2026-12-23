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
    // Identidade: louva-a-deus de planta. Solta espinhos em linha, joga
    // nuvens de esporos que atravessam paredes, corta em duas investidas
    // rapidas e usa um cipo chicote que puxa o jogador.
    // Se o jogador esta lento por esporo, o Thornwarden toma +25% de dano.
    // Uma fase so.
    public class Thornwarden : VirelithBoss
    {
        private const int AttackSpikes = 1;
        private const int AttackSpores = 2;
        private const int AttackDash = 3;
        private const int AttackLash = 4;
        private const int AttackDashSecond = 5;

        private const int Cooldown = 90;

        protected override bool HasPhaseTwo => false;

        public override string Texture => "Pelolelo/Assets/NPCs/Bosses/Thornwarden";

        protected override Vector3 LightColor => new Vector3(0.1f, 0.3f, 0.05f);
        protected override int DustType => DustID.Grass;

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

        public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            if (player.HasBuff(BuffID.Slow))
            {
                modifiers.FinalDamage *= 1.25f;
            }
        }

        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            Player player = Main.player[projectile.owner];

            if (player.active && player.HasBuff(BuffID.Slow))
            {
                modifiers.FinalDamage *= 1.25f;
            }
        }

        protected override void UpdateFight(Player player)
        {
            switch ((int)Attack)
            {
                case AttackSpikes:
                    UpdateSpikes(player);
                    break;

                case AttackSpores:
                    UpdateSpores(player);
                    break;

                case AttackDash:
                case AttackDashSecond:
                    UpdateDash(player);
                    break;

                case AttackLash:
                    UpdateLash(player);
                    break;

                default:
                    UpdateChase(player);
                    break;
            }
        }

        private void UpdateChase(Player player)
        {
            WalkToward(player, 2.5f, 140f, 0.18f);
            JumpIfBlocked(player, 8.6f);

            // Pulo de mante-religiosa para pressionar o jogador.
            AttackTimer += 1f;

            if (NPC.velocity.Y == 0f && AttackTimer % 110f == 1f)
            {
                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                NPC.velocity = new Vector2(dir * 4.8f, -7.8f);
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
                ? AttackSpikes
                : next == 1
                    ? AttackSpores
                    : next == 2
                        ? AttackDash
                        : AttackLash;
        }

        // ------------------------------------------------------------------
        // Poder 1: espinhos em linha no chao
        // ------------------------------------------------------------------

        private void UpdateSpikes(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.8f;

            if (AttackTimer == 1f)
            {
                // Aviso antes dos espinhos sairem.
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SpawnDust(4, true);
            }

            if (AttackTimer == 14f)
            {
                SpawnSpikeLine(player);
            }

            if (AttackTimer >= 48f)
            {
                BackToChase();
            }
        }

        private void SpawnSpikeLine(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            int count = 7;
            int playerTileX = (int)(player.Center.X / 16f);
            int playerTileY = (int)(player.Bottom.Y / 16f);

            for (int i = 0; i < count; i++)
            {
                int tileX = playerTileX + (i - count / 2) * 2;

                if (tileX < 20 || tileX > Main.maxTilesX - 21)
                {
                    continue;
                }

                int tileY = FindFloorTileY(tileX, playerTileY);

                if (tileY < 0)
                {
                    continue;
                }

                Vector2 position = new Vector2(tileX * 16f + 8f - 9f, tileY * 16f - 44f);

                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    position,
                    Vector2.Zero,
                    ModContent.ProjectileType<ThornSpike>(),
                    18,
                    1f
                );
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

        // ------------------------------------------------------------------
        // Poder 2: nuvens de esporos (atravessam paredes)
        // ------------------------------------------------------------------

        private void UpdateSpores(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.8f;

            if (AttackTimer == 10f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer == 16f || AttackTimer == 26f || AttackTimer == 36f)
            {
                int index = (int)((AttackTimer - 16f) / 10f);
                SpawnSpore(player, (index - 1) * 90f);
            }

            if (AttackTimer >= 56f)
            {
                BackToChase();
            }
        }

        private void SpawnSpore(Player player, float offsetX)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Vector2 position = new Vector2(
                player.Center.X + offsetX,
                player.Bottom.Y - 30f
            );

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                position,
                Vector2.Zero,
                ModContent.ProjectileType<SporeCloud>(),
                12,
                0f
            );
        }

        // ------------------------------------------------------------------
        // Poder 3: duas investidas rapidas de foice
        // ------------------------------------------------------------------

        private void UpdateDash(Player player)
        {
            const int firstWindup = 30;
            const int secondWindup = 20;
            const int dashTicks = 13;

            float windup = (int)Attack == AttackDash ? firstWindup : secondWindup;
            AttackTimer += 1f;

            if (AttackTimer <= windup)
            {
                NPC.velocity.X *= 0.6f;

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
                ScratchA = player.Center.X >= NPC.Center.X ? 1f : -1f;
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
            }

            NPC.velocity.X = ScratchA * 12f;

            if (AttackTimer % 2f == 0f)
            {
                SpawnDust(2, true);
            }

            if (NPC.collideX || AttackTimer >= windup + dashTicks)
            {
                NPC.velocity.X *= 0.2f;

                if ((int)Attack == AttackDash)
                {
                    Attack = AttackDashSecond;
                    AttackTimer = 0f;
                    SpawnDust(6, true);
                    return;
                }

                BackToChase();
            }
        }

        // ------------------------------------------------------------------
        // Poder 4: cipo chicote puxa o jogador para perto
        // ------------------------------------------------------------------

        private void UpdateLash(Player player)
        {
            const int windup = 36;

            AttackTimer += 1f;
            NPC.velocity.X *= 0.8f;

            if (AttackTimer <= windup)
            {
                if (AttackTimer == 1f)
                {
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                }

                Vector2 start = NPC.Center + new Vector2(0f, -NPC.height * 0.25f);
                Vector2 end = player.Center;

                for (int i = 0; i < 4; i++)
                {
                    float t = (AttackTimer * 0.06f + i * 0.25f) % 1f;
                    Vector2 pos = Vector2.Lerp(start, end, t);
                    Dust dust = Dust.NewDustDirect(pos, 4, 4, DustID.Grass, 0f, 0f, 120, default, 1.4f);
                    dust.velocity *= 0.2f;
                    dust.noGravity = true;
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                Vector2 toPlayer = player.Center - NPC.Center;

                if (toPlayer.Length() < 820f)
                {
                    Vector2 pull = -toPlayer.SafeNormalize(Vector2.UnitX);

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int hitDir = pull.X >= 0f ? 1 : -1;
                        player.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), 15, hitDir);
                    }

                    player.velocity = pull * 11.5f + new Vector2(0f, -3.5f);
                    SoundEngine.PlaySound(SoundID.Item1, player.Center);
                }

                SpawnDust(8, true);
            }

            if (AttackTimer >= windup + 20f)
            {
                BackToChase();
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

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
    // Warden da caverna. Servo e tranca da runa de Saxum.
    // Identidade: golem de pedra. Derruba estalactites, vira uma pedra que rola
    // rapido, bate no chao criando ondas de choque que passam por paredes e
    // faz uma rachadura de pilares de pedra seguindo o jogador.
    // Uma fase so.
    public class Stonewarden : VirelithBoss
    {
        private const int AttackStalactites = 1;
        private const int AttackRoll = 2;
        private const int AttackQuake = 3;
        private const int AttackFissure = 4;

        private const int Cooldown = 52;

        protected override bool HasPhaseTwo => false;

        public override string Texture => "Pelolelo/Assets/NPCs/Bosses/Stonewarden";

        protected override Vector3 LightColor => new Vector3(0.2f, 0.2f, 0.2f);
        protected override int DustType => DustID.Smoke;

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
                case AttackStalactites:
                    UpdateStalactites(player);
                    break;

                case AttackRoll:
                    UpdateRoll(player);
                    break;

                case AttackQuake:
                    UpdateQuake(player);
                    break;

                case AttackFissure:
                    UpdateFissure(player);
                    break;

                default:
                    UpdateChase(player);
                    break;
            }
        }

        private void UpdateChase(Player player)
        {
            WalkToward(player, 2.7f, 150f, 0.2f);
            JumpIfBlocked(player, 9.6f);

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
                ? AttackStalactites
                : next == 1
                    ? AttackRoll
                    : next == 2
                        ? AttackQuake
                        : AttackFissure;
        }

        // ------------------------------------------------------------------
        // Poder 1: chuva de estalactites armadilha
        // ------------------------------------------------------------------

        private void UpdateStalactites(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.8f;

            if (AttackTimer == 14f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

                int count = 7;

                for (int i = 0; i < count; i++)
                {
                    float offset = (i - count / 2f) * 58f + Main.rand.NextFloat(-12f, 12f);
                    float worldX = player.Center.X + offset;
                    float worldY = player.Center.Y - 190f - Main.rand.Next(0, 70);
                    SpawnStalactite(worldX, worldY, i * 6f);
                }
            }

            if (AttackTimer >= 56f)
            {
                BackToChase();
            }
        }

        private void SpawnStalactite(float worldX, float worldY, float delay)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                new Vector2(worldX, worldY),
                Vector2.Zero,
                ModContent.ProjectileType<Stalactite>(),
                22,
                2f,
                ai0: delay
            );
        }

        // ------------------------------------------------------------------
        // Poder 2: pedra que rola
        // ------------------------------------------------------------------

        private void UpdateRoll(Player player)
        {
            const int windup = 22;
            const int roll = 60;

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
                    SpawnDust(3);
                }

                return;
            }

            if (AttackTimer == windup + 1f)
            {
                ScratchA = player.Center.X >= NPC.Center.X ? 1f : -1f;
            }

            NPC.velocity.X = ScratchA * 13.5f;

            if (AttackTimer % 4f == 0f)
            {
                SpawnDust(2, true);
            }

            if (NPC.collideX || AttackTimer >= windup + roll)
            {
                NPC.velocity.X *= 0.2f;
                SpawnDust(8, true);
                BackToChase();
            }
        }

        // ------------------------------------------------------------------
        // Poder 3: salto + ondas de choque que passam por paredes
        // ------------------------------------------------------------------

        private void UpdateQuake(Player player)
        {
            AttackTimer += 1f;

            if (AttackTimer == 1f)
            {
                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                NPC.velocity = new Vector2(dir * 2.2f, -12f);
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer > 12f && NPC.velocity.Y == 0f)
            {
                SpawnDust(18, true);
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SpawnShockwave(1f);
                SpawnShockwave(-1f);
                BackToChase();
                return;
            }

            if (AttackTimer > 160f)
            {
                BackToChase();
            }
        }

        private void SpawnShockwave(float dir)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                new Vector2(NPC.Center.X + dir * 30f, NPC.Bottom.Y - 30f),
                new Vector2(dir * 8f, 0f),
                ModContent.ProjectileType<GroundShockwave>(),
                22,
                6f
            );
        }

        // ------------------------------------------------------------------
        // Poder 4: rachadura de pilares de pedra seguindo o jogador
        // ------------------------------------------------------------------

        private void UpdateFissure(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.8f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer == 14f)
            {
                SpawnFissure(player);
            }

            if (AttackTimer >= 52f)
            {
                BackToChase();
            }
        }

        private void SpawnFissure(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
            int playerTileY = (int)(player.Bottom.Y / 16f);
            int startTileX = (int)(NPC.Center.X / 16f) + (int)dir * 2;
            int count = 8;

            for (int i = 0; i < count; i++)
            {
                int tileX = startTileX + (int)dir * i * 4;

                if (tileX < 20 || tileX > Main.maxTilesX - 21)
                {
                    continue;
                }

                int tileY = FindFloorTileY(tileX, playerTileY);

                if (tileY < 0)
                {
                    continue;
                }

                Vector2 position = new Vector2(tileX * 16f + 8f, tileY * 16f - 26f);

                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    position,
                    Vector2.Zero,
                    ModContent.ProjectileType<RockPillar>(),
                    22,
                    2f,
                    ai0: i * 5f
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

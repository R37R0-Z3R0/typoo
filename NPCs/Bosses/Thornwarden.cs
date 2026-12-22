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
    // Warden da selva. Servo e tranca da runa de Thyra.
    // Identidade: louva-a-deus de planta. Solta espinhos em linha, da saltos
    // com foices e solta esporos que deixam o jogador lento.
    // Se o jogador esta lento por esporo, o Thornwarden toma +25% de dano.
    // Vida: 2700. Fase 2: 1350.
    public class Thornwarden : VirelithBoss
    {
        private const int AttackSpikes = 1;
        private const int AttackLeap = 2;
        private const int AttackSpores = 3;

        private const int Cooldown = 100;
        private const int PhaseTwoCooldown = 70;
        private const float SporeRadius = 380f;

        public override string Texture => "Terraria/Images/NPC_" + NPCID.ManEater;

        protected override Vector3 LightColor => new Vector3(0.1f, 0.3f, 0.05f);
        protected override int DustType => DustID.Grass;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.ManEater];
        }

        public override void SetDefaults()
        {
            NPC.scale = 2.0f;
            NPC.width = 70;
            NPC.height = 100;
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

                case AttackLeap:
                    UpdateLeap(player);
                    break;

                case AttackSpores:
                    UpdateSpores(player);
                    break;

                default:
                    UpdateChase(player);
                    break;
            }
        }

        private void UpdateChase(Player player)
        {
            WalkToward(player, PhaseTwo ? 2.7f : 2.2f, 180f);
            JumpIfBlocked(player, 9.0f);

            ScratchA += 1f;

            if (ScratchA >= (PhaseTwo ? PhaseTwoCooldown : Cooldown))
            {
                StartNextAttack();
            }
        }

        private void StartNextAttack()
        {
            ScratchA = 0f;
            AttackTimer = 0f;

            int next = (int)ScratchB % 3;
            ScratchB += 1f;

            Attack = next == 0 ? AttackSpikes : (next == 1 ? AttackSpores : AttackLeap);
        }

        private void UpdateSpikes(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.8f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SpawnSpikeLine(player);
            }

            if (AttackTimer >= 45f)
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

            int count = PhaseTwo ? 7 : 5;
            int damage = PhaseTwo ? 24 : 18;
            int playerTileX = (int)(player.Center.X / 16f);
            int playerTileY = (int)(player.Bottom.Y / 16f);

            for (int i = 0; i < count; i++)
            {
                int tileX = playerTileX + (i - count / 2) * 3;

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
                    damage,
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

        private void UpdateSpores(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.8f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer <= 45f && AttackTimer % 4f == 0f)
            {
                SpawnDust(3, true);
            }

            if (AttackTimer == 45f)
            {
                SpawnDust(20, true);

                if (Vector2.Distance(player.Center, NPC.Center) < SporeRadius)
                {
                    player.AddBuff(BuffID.Slow, 240);
                }
            }

            if (AttackTimer >= 70f)
            {
                BackToChase();
            }
        }

        private void UpdateLeap(Player player)
        {
            AttackTimer += 1f;

            if (AttackTimer == 1f)
            {
                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                NPC.velocity = new Vector2(dir * 6f, -11f);
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
            }

            if (AttackTimer > 15f && NPC.velocity.Y == 0f)
            {
                SpawnDust(10, true);

                if (PhaseTwo && ScratchA < 1f)
                {
                    ScratchA = 1f;
                    float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                    NPC.velocity = new Vector2(dir * 6f, -10f);
                    AttackTimer = 16f;
                    return;
                }

                BackToChase();
                return;
            }

            if (AttackTimer > 180f)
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

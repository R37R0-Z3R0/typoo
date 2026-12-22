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
    // e pula para esmagar o chao.
    // Vida: 3800. Fase 2: 1900.
    public class Stonewarden : VirelithBoss
    {
        private const int AttackStalactites = 1;
        private const int AttackRoll = 2;
        private const int AttackSlam = 3;

        private const int Cooldown = 100;
        private const int PhaseTwoCooldown = 70;

        public override string Texture => "Terraria/Images/NPC_" + NPCID.RockGolem;

        protected override Vector3 LightColor => new Vector3(0.2f, 0.2f, 0.2f);
        protected override int DustType => DustID.Smoke;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.RockGolem];
        }

        public override void SetDefaults()
        {
            NPC.scale = 2.0f;
            NPC.width = 84;
            NPC.height = 96;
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

                case AttackSlam:
                    UpdateSlam(player);
                    break;

                default:
                    UpdateChase(player);
                    break;
            }
        }

        private void UpdateChase(Player player)
        {
            WalkToward(player, PhaseTwo ? 2.5f : 2.0f, 190f);
            JumpIfBlocked(player, 8.4f);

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

            Attack = next == 0 ? AttackStalactites : (next == 1 ? AttackRoll : AttackSlam);
        }

        private void UpdateStalactites(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.8f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

                int count = PhaseTwo ? 9 : 6;

                for (int i = 0; i < count; i++)
                {
                    float offset = (i - count / 2f) * 70f + Main.rand.NextFloat(-18f, 18f);
                    float worldX = player.Center.X + offset;
                    float worldY = player.Center.Y - 420f - Main.rand.Next(0, 80);
                    SpawnStalactite(worldX, worldY, i * 8f);
                }
            }

            if (AttackTimer >= 50f)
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
                PhaseTwo ? 30 : 24,
                2f,
                ai0: delay
            );
        }

        private void UpdateRoll(Player player)
        {
            const int windup = 30;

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

            NPC.velocity.X = ScratchA * (PhaseTwo ? 12.5f : 10.5f);

            if (AttackTimer % 6f == 0f)
            {
                SpawnDust(2, true);
            }

            if (NPC.collideX || AttackTimer >= windup + 90f)
            {
                NPC.velocity.X *= 0.3f;
                BackToChase();
            }
        }

        private void UpdateSlam(Player player)
        {
            AttackTimer += 1f;

            if (AttackTimer == 1f)
            {
                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                NPC.velocity = new Vector2(dir * 4f, -11f);
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (AttackTimer > 15f && NPC.velocity.Y == 0f)
            {
                SpawnDust(16, true);
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

                int count = PhaseTwo ? 6 : 4;

                for (int i = 0; i < count; i++)
                {
                    float offset = (i - count / 2f) * 64f;
                    SpawnStalactite(NPC.Center.X + offset, NPC.Center.Y - 300f, 0f);
                }

                BackToChase();
                return;
            }

            if (AttackTimer > 200f)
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

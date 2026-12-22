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
    // Identidade: caranguejo gigante com concha de coral. Fecha a concha para
    // aguentar dano, empurra o jogador com ondas e da saltos com as pinças.
    // Vida: 2200. Fase 2: 1100.
    public class Tidewarden : VirelithBoss
    {
        private const int AttackGuard = 1;
        private const int AttackWave = 2;
        private const int AttackLeap = 3;

        private const int Cooldown = 100;
        private const int PhaseTwoCooldown = 70;

        public override string Texture => "Terraria/Images/NPC_" + NPCID.Crab;

        protected override Vector3 LightColor => new Vector3(0.1f, 0.25f, 0.35f);
        protected override int DustType => DustID.Smoke;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.Crab];
        }

        public override void SetDefaults()
        {
            NPC.scale = 2.2f;
            NPC.width = 84;
            NPC.height = 60;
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
                case AttackGuard:
                    UpdateGuard(player);
                    break;

                case AttackWave:
                    UpdateWave(player);
                    break;

                case AttackLeap:
                    UpdateLeap(player);
                    break;

                default:
                    UpdateChase(player);
                    break;
            }
        }

        private void UpdateChase(Player player)
        {
            NPC.takenDamageMultiplier = 1f;
            WalkToward(player, PhaseTwo ? 3.0f : 2.4f, 170f);
            JumpIfBlocked(player, 8.2f);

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

            Attack = next == 0 ? AttackWave : (next == 1 ? AttackGuard : AttackLeap);
        }

        private void UpdateGuard(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.6f;

            // Concha fechada: toma so 25% do dano.
            NPC.takenDamageMultiplier = 0.25f;

            if (AttackTimer % 4f == 0f)
            {
                SpawnDust(2);
            }

            if (AttackTimer >= 150f)
            {
                NPC.takenDamageMultiplier = 1f;

                if (PhaseTwo)
                {
                    SpawnWave(player, -1);
                    SpawnWave(player, 1);
                }

                BackToChase();
            }
        }

        private void UpdateWave(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.8f;

            if (AttackTimer == 1f)
            {
                SpawnWave(player, -1);
                SpawnWave(player, 1);

                if (PhaseTwo)
                {
                    SpawnWave(player, 0);
                }
            }

            if (AttackTimer >= 40f)
            {
                BackToChase();
            }
        }

        private void SpawnWave(Player player, int side)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            float dir = side == 0
                ? (player.Center.X >= NPC.Center.X ? 1f : -1f)
                : side;
            Vector2 spawn = new Vector2(NPC.Center.X + dir * NPC.width * 0.5f, NPC.Bottom.Y - 18f);
            int damage = PhaseTwo ? 24 : 18;

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                spawn,
                new Vector2(dir * 6.5f, 0f),
                ModContent.ProjectileType<TideWave>(),
                damage,
                6f
            );
        }

        private void UpdateLeap(Player player)
        {
            AttackTimer += 1f;

            if (AttackTimer == 1f)
            {
                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                NPC.velocity = new Vector2(dir * 5.5f, -10.5f);
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
            }

            if (AttackTimer > 15f && NPC.velocity.Y == 0f)
            {
                SpawnDust(8, true);

                if (PhaseTwo && ScratchA < 1f)
                {
                    ScratchA = 1f;
                    float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                    NPC.velocity = new Vector2(dir * 5.5f, -9.5f);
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

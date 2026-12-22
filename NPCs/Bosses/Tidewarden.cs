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
    // Identidade: caranguejo gigante com concha de coral. Chama mini tsunamis
    // que empurram, solta bolhas que atravessam paredes, rola na concha como
    // uma bola de pinball (e fica tonto depois) e da saltos com as pinças.
    // Uma fase so.
    public class Tidewarden : VirelithBoss
    {
        private const int AttackWave = 1;
        private const int AttackBubbles = 2;
        private const int AttackShell = 3;
        private const int AttackLeap = 4;

        private const int Cooldown = 54;

        protected override bool HasPhaseTwo => false;

        public override string Texture => "Pelolelo/Assets/NPCs/Bosses/Tidewarden";

        protected override Vector3 LightColor => new Vector3(0.1f, 0.25f, 0.35f);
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
            NPC.height = 84;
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
                case AttackWave:
                    UpdateWave(player);
                    break;

                case AttackBubbles:
                    UpdateBubbles(player);
                    break;

                case AttackShell:
                    UpdateShell(player);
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
            WalkToward(player, 3.0f, 140f, 0.22f);
            JumpIfBlocked(player, 9.0f);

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
                ? AttackWave
                : next == 1
                    ? AttackShell
                    : next == 2
                        ? AttackBubbles
                        : AttackLeap;
        }

        // ------------------------------------------------------------------
        // Poder 1: mini tsunami que empurra o jogador
        // ------------------------------------------------------------------

        private void UpdateWave(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.75f;

            if (AttackTimer == 12f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SpawnDust(5, true);
            }

            if (AttackTimer == 24f)
            {
                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                SpawnWave(new Vector2(NPC.Center.X + dir * 30f, NPC.Bottom.Y - 34f), dir);
            }

            // Segunda onda vem de tras do jogador e o empurra de volta.
            if (AttackTimer == 50f)
            {
                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                SpawnWave(new Vector2(player.Center.X - dir * 520f, player.Bottom.Y - 34f), dir);
            }

            if (AttackTimer >= 72f)
            {
                BackToChase();
            }
        }

        private void SpawnWave(Vector2 spawn, float dir)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                spawn,
                new Vector2(dir * 7.5f, 0f),
                ModContent.ProjectileType<TideWave>(),
                18,
                8f
            );
        }

        // ------------------------------------------------------------------
        // Poder 2: bolhas de salmoura que atravessam paredes
        // ------------------------------------------------------------------

        private void UpdateBubbles(Player player)
        {
            AttackTimer += 1f;
            NPC.velocity.X *= 0.8f;

            if (AttackTimer == 12f || AttackTimer == 24f || AttackTimer == 36f)
            {
                if (AttackTimer == 12f)
                {
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                }

                SpawnBubbleVolley(player);
            }

            if (AttackTimer >= 62f)
            {
                BackToChase();
            }
        }

        private void SpawnBubbleVolley(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
            Vector2 origin = NPC.Center + new Vector2(dir * 30f, -10f);
            Vector2 aim = (player.Center - origin).SafeNormalize(new Vector2(dir, 0f));

            for (int i = 0; i < 3; i++)
            {
                float angle = (i - 1) * 0.26f;

                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    origin,
                    aim.RotatedBy(angle) * 4.6f,
                    ModContent.ProjectileType<BrineBubble>(),
                    15,
                    2f
                );
            }
        }

        // ------------------------------------------------------------------
        // Poder 3: bola de pinball na concha, depois fica tonto
        // ------------------------------------------------------------------

        private void UpdateShell(Player player)
        {
            const int windup = 14;
            const int roll = 82;

            AttackTimer += 1f;

            if (AttackTimer <= windup)
            {
                NPC.velocity.X *= 0.7f;
                NPC.takenDamageMultiplier = 0.55f;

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

            if (AttackTimer <= windup + roll)
            {
                NPC.takenDamageMultiplier = 0.55f;

                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, dir * 10.5f, 0.14f);

                bool needHop = NPC.velocity.Y == 0f
                    && (NPC.collideX || AttackTimer % 16f == 0f || player.Center.Y < NPC.Center.Y - 70f);

                if (needHop)
                {
                    NPC.velocity.Y = -8.8f;
                }

                if (AttackTimer % 2f == 0f)
                {
                    SpawnDust(1, true);
                }

                return;
            }

            if (AttackTimer <= windup + roll + 38)
            {
                // Tonto: concha aberta, toma mais dano.
                NPC.velocity.X *= 0.75f;
                NPC.takenDamageMultiplier = 1.35f;

                if (AttackTimer == windup + roll + 1f)
                {
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                }

                if (AttackTimer % 5f == 0f)
                {
                    SpawnDust(2);
                }

                return;
            }

            BackToChase();
        }

        // ------------------------------------------------------------------
        // Poder 4: dois saltos com as pinças
        // ------------------------------------------------------------------

        private void UpdateLeap(Player player)
        {
            AttackTimer += 1f;

            if (AttackTimer == 1f)
            {
                float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                NPC.velocity = new Vector2(dir * 6.0f, -10.5f);
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
            }

            if (AttackTimer > 12f && NPC.velocity.Y == 0f)
            {
                SpawnDust(10, true);
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

                if (ScratchA < 1f)
                {
                    ScratchA = 1f;
                    float dir = player.Center.X >= NPC.Center.X ? 1f : -1f;
                    NPC.velocity = new Vector2(dir * 6.5f, -9f);
                    AttackTimer = 13f;
                    return;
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

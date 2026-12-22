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
    // Identidade: cervo de gelo. Prepara a cabeca, investe com chifres de estaca,
    // deixa estacas no caminho e fica preso na parede quando erra.
    // Vida: 3200. Fase 2: 1600.
    public class Frostwarden : VirelithBoss
    {
        private const int AttackCharge = 1;
        private const int AttackLeap = 2;
        private const int AttackStunned = 3;

        private const int Cooldown = 100;
        private const int PhaseTwoCooldown = 70;

        public override string Texture => "Terraria/Images/NPC_" + NPCID.IceElemental;

        protected override Vector3 LightColor => new Vector3(0.2f, 0.3f, 0.45f);
        protected override int DustType => DustID.Smoke;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.IceElemental];
        }

        public override void SetDefaults()
        {
            NPC.scale = 2.0f;
            NPC.width = 80;
            NPC.height = 70;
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

                default:
                    UpdateChase(player);
                    break;
            }
        }

        private void UpdateChase(Player player)
        {
            WalkToward(player, PhaseTwo ? 3.2f : 2.6f, 190f);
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

            int next = (int)ScratchB % 2;
            ScratchB += 1f;

            Attack = next == 0 ? AttackCharge : AttackLeap;
        }

        private void UpdateCharge(Player player)
        {
            const int windup = 34;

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

            NPC.velocity.X = ScratchA * (PhaseTwo ? 13f : 11f);

            // Deixa estacas de gelo no caminho.
            if (AttackTimer % 10f == 0f)
            {
                SpawnIceShard(new Vector2(NPC.Center.X, NPC.Bottom.Y - 20f));
            }

            if (NPC.collideX || AttackTimer >= windup + 60f)
            {
                // Bateu na parede ou terminou a investida: para e fica aberto.
                Attack = AttackStunned;
                AttackTimer = 0f;
                NPC.velocity = Vector2.Zero;
                SpawnDust(8, true);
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

            if (AttackTimer >= (PhaseTwo ? 50f : 70f))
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
                NPC.velocity = new Vector2(dir * 3.5f, -12f);
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
            }

            if (AttackTimer > 15f && NPC.velocity.Y == 0f)
            {
                SpawnDust(10, true);
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

                Vector2 feet = new Vector2(NPC.Center.X, NPC.Bottom.Y - 20f);
                SpawnIceShard(feet + new Vector2(-90f, 0f));
                SpawnIceShard(feet + new Vector2(-45f, 0f));
                SpawnIceShard(feet + new Vector2(45f, 0f));
                SpawnIceShard(feet + new Vector2(90f, 0f));

                if (PhaseTwo)
                {
                    SpawnIceShard(feet + new Vector2(-135f, 0f));
                    SpawnIceShard(feet + new Vector2(135f, 0f));
                }

                BackToChase();
                return;
            }

            if (AttackTimer > 200f)
            {
                BackToChase();
            }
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
                PhaseTwo ? 20 : 16,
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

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
    // Identidade: escaravelho que rola uma bola de areia, cava e da investidas.
    // Vida: 1800. Fase 2: 900.
    public class Dunewarden : VirelithBoss
    {
        private const int AttackBoulder = 1;
        private const int AttackBurrow = 2;
        private const int AttackCharge = 3;

        private const int Cooldown = 100;
        private const int PhaseTwoCooldown = 70;

        public override string Texture => "Terraria/Images/NPC_" + NPCID.Antlion;

        protected override Vector3 LightColor => new Vector3(0.28f, 0.22f, 0.1f);
        protected override int DustType => DustID.Dirt;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.Antlion];
        }

        public override void SetDefaults()
        {
            NPC.scale = 1.8f;
            NPC.width = 74;
            NPC.height = 62;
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

                case AttackCharge:
                    UpdateCharge(player);
                    break;

                default:
                    UpdateChase(player);
                    break;
            }
        }

        private void UpdateChase(Player player)
        {
            WalkToward(player, PhaseTwo ? 2.8f : 2.2f, 170f);
            JumpIfBlocked(player, 8.6f);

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

            Attack = next == 0 ? AttackBoulder : (next == 1 ? AttackBurrow : AttackCharge);
        }

        private void UpdateBoulder(Player player)
        {
            NPC.velocity.X *= 0.8f;
            AttackTimer += 1f;

            if (AttackTimer == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                SpawnBoulder(player, 0f);

                if (PhaseTwo)
                {
                    SpawnBoulder(player, 0.3f);
                }
            }

            if (AttackTimer >= 45f)
            {
                BackToChase();
            }
        }

        private void SpawnBoulder(Player player, float angle)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            float fallback = NPC.spriteDirection == 0 ? 1f : NPC.spriteDirection;
            Vector2 toPlayer = player.Center - NPC.Center;
            Vector2 direction = toPlayer.Length() > 8f
                ? toPlayer.SafeNormalize(Vector2.UnitX * fallback)
                : new Vector2(fallback, 0f);

            direction = direction.RotatedBy(angle);

            int damage = PhaseTwo ? 26 : 20;
            float speed = PhaseTwo ? 8f : 7f;

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                NPC.Center + new Vector2(0f, NPC.height * 0.3f),
                direction * speed,
                ModContent.ProjectileType<SandBoulder>(),
                damage,
                1.5f
            );
        }

        private void UpdateBurrow(Player player)
        {
            const int sink = 24;
            const int hidden = 14;
            const int rise = 28;

            NPC.velocity = Vector2.Zero;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            AttackTimer += 1f;

            if (AttackTimer <= sink)
            {
                NPC.alpha = (int)MathHelper.Lerp(0f, 255f, AttackTimer / sink);
                SpawnDust(3);
            }
            else if (AttackTimer <= sink + hidden)
            {
                if (AttackTimer == sink + 1f)
                {
                    NPC.Center = FindGroundNearPlayer(player, 5);
                    NPC.alpha = 255;
                    SpawnDust(16, true);
                    NPC.netUpdate = true;
                }

                if (AttackTimer % 4f == 0f)
                {
                    SpawnDust(3, true);
                }
            }
            else
            {
                float elapsed = AttackTimer - sink - hidden;
                NPC.alpha = (int)MathHelper.Lerp(255f, 0f, MathHelper.Clamp(elapsed / rise, 0f, 1f));
                SpawnDust(3);
            }

            if (AttackTimer >= sink + hidden + rise)
            {
                NPC.alpha = 0;
                NPC.dontTakeDamage = false;
                NPC.noGravity = false;
                NPC.noTileCollide = false;
                BackToChase();
            }
        }

        private void UpdateCharge(Player player)
        {
            const int windup = 32;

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

            NPC.velocity.X = ScratchA * (PhaseTwo ? 11.5f : 9.5f);

            if (AttackTimer >= windup + 50f || NPC.collideX)
            {
                NPC.velocity.X *= 0.3f;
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

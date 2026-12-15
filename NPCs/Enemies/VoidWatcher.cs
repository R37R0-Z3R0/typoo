using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Items.Materials;

namespace Pelolelo.NPCs.Enemies
{
    public class VoidWatcher : ModNPC
    {
        private const int FrameCount = 6;
        private const int FrameWidth = 36;
        private const int FrameHeight = 50;
        private const int DashCooldown = 150;
        private const int DashInterval = 28;
        private const int DashRecovery = 38;

        private const float ChaseSpeed = 4.8f;
        private const float ChaseInertia = 34f;
        private const float DashSpeed = 15.5f;

        private const float StateChase = 0f;
        private const float StateDash = 1f;

        // Sprite temporario: usa a silhueta do FleshWatcher enquanto o VoidWatcher nao tem arte propria.
        // O PreDraw muda cor, luz e rastro para diferenciar a criatura no jogo.
        public override string Texture =>
            "Pelolelo/Assets/NPCs/Enemies/FleshWatcher";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = FrameCount;
            NPCID.Sets.TrailCacheLength[NPC.type] = 8;
            NPCID.Sets.TrailingMode[NPC.type] = 0;
        }

        public override void SetDefaults()
        {
            NPC.width = FrameWidth;
            NPC.height = FrameHeight;
            NPC.scale = 1.05f;

            NPC.damage = 34;
            NPC.defense = 14;
            NPC.lifeMax = 240;

            NPC.knockBackResist = 0.25f;
            NPC.value = 600f;

            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;

            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath6;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;
            bool isUndergroundOrCavern =
                player.ZoneDirtLayerHeight ||
                player.ZoneRockLayerHeight;

            if (Main.hardMode && player.ZoneCorrupt && isUndergroundOrCavern)
            {
                // Um pouco mais raro que antes para nao sufocar os inimigos vanilla da Corruption.
                return 0.09f;
            }

            return 0f;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (!player.active || player.dead)
            {
                NPC.velocity.Y -= 0.12f;
                NPC.timeLeft = 10;
                return;
            }

            Lighting.AddLight(NPC.Center, 0.2f, 0.03f, 0.42f);

            NPC.spriteDirection = player.Center.X > NPC.Center.X ? 1 : -1;

            if (NPC.ai[0] == StateDash)
            {
                DashAI(player);
            }
            else
            {
                ChaseAI(player);
            }
        }

        private void ChaseAI(Player player)
        {
            Vector2 direction = SafeDirection(player.Center - NPC.Center);

            // O VoidWatcher e menos carnal que o FleshWatcher.
            // Ele persegue de forma mais flutuante e irregular para vender a ideia de vazio mental.
            Vector2 desiredVelocity = direction * ChaseSpeed;
            desiredVelocity += new Vector2(
                (float)System.Math.Sin(Main.GameUpdateCount * 0.045f + NPC.whoAmI) * 0.75f,
                (float)System.Math.Cos(Main.GameUpdateCount * 0.038f + NPC.whoAmI) * 0.55f
            );

            NPC.velocity =
                (NPC.velocity * (ChaseInertia - 1f) + desiredVelocity) /
                ChaseInertia;

            NPC.rotation = NPC.velocity.X * 0.045f;
            NPC.ai[1]++;

            if (NPC.ai[1] >= DashCooldown)
            {
                StartDashSequence();
            }
        }

        private void StartDashSequence()
        {
            NPC.ai[0] = StateDash;
            NPC.ai[1] = DashInterval;
            NPC.ai[2] = 0f;

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.ai[3] = Main.rand.Next(1, 3);
                NPC.netUpdate = true;
            }

            if (NPC.ai[3] < 1f)
            {
                NPC.ai[3] = 1f;
            }
        }

        private void DashAI(Player player)
        {
            NPC.ai[1]++;

            if (NPC.ai[1] >= DashInterval && NPC.ai[2] < NPC.ai[3])
            {
                NPC.ai[1] = 0f;
                NPC.ai[2]++;

                Vector2 dashDirection = SafeDirection(player.Center - NPC.Center);
                NPC.velocity = dashDirection.RotatedBy(Main.rand.NextFloat(-0.12f, 0.12f)) * DashSpeed;
                NPC.rotation = NPC.velocity.ToRotation();

                for (int i = 0; i < 10; i++)
                {
                    Dust dust = Dust.NewDustDirect(
                        NPC.position,
                        NPC.width,
                        NPC.height,
                        DustID.Dirt,
                        -NPC.velocity.X * 0.16f,
                        -NPC.velocity.Y * 0.16f,
                        140,
                        new Color(90, 35, 160),
                        1.15f
                    );

                    dust.noGravity = true;
                }

                NPC.netUpdate = true;
            }

            NPC.velocity *= 0.982f;

            if (NPC.velocity.Length() > 1f)
            {
                NPC.rotation = NPC.velocity.ToRotation();
            }

            if (NPC.ai[2] >= NPC.ai[3] && NPC.ai[1] >= DashRecovery)
            {
                NPC.ai[0] = StateChase;
                NPC.ai[1] = 0f;
                NPC.ai[2] = 0f;
                NPC.ai[3] = 0f;
                NPC.rotation = 0f;
                NPC.netUpdate = true;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frame.X = 0;
            NPC.frame.Width = FrameWidth;
            NPC.frame.Height = frameHeight;
            NPC.frameCounter++;

            if (NPC.frameCounter >= 6)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;

                if (NPC.frame.Y >= frameHeight * FrameCount)
                {
                    NPC.frame.Y = 0;
                }
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            // Debuff leve e curto: comunica "podridao mental" sem ser injusto.
            target.AddBuff(BuffID.Weak, 180);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }

            int dustCount = NPC.life <= 0 ? 22 : 5;

            for (int i = 0; i < dustCount; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    NPC.position,
                    NPC.width,
                    NPC.height,
                    DustID.Dirt,
                    Main.rand.NextFloat(-2.2f, 2.2f),
                    Main.rand.NextFloat(-2.6f, 1.2f),
                    130,
                    new Color(90, 35, 160),
                    1.1f
                );

                dust.noGravity = Main.rand.NextBool(2);
            }
        }

        public override void OnKill()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            // 40% de chance real, igual ao FleshWatcher, para manter os dois caminhos balanceados.
            if (Main.rand.NextFloat() < 0.4f)
            {
                Item.NewItem(NPC.GetSource_Loot(), NPC.getRect(), ModContent.ItemType<VoidTissue>(), Main.rand.Next(1, 3));
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            SpriteEffects effects = NPC.spriteDirection == 1
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;
            Vector2 origin = new Vector2(
                NPC.frame.Width / 2f,
                NPC.frame.Height / 2f
            );

            spriteBatch.Draw(
                texture,
                NPC.Center - screenPos,
                NPC.frame,
                new Color(80, 20, 165, 0) * 0.45f,
                NPC.rotation,
                origin,
                NPC.scale * 1.07f,
                effects,
                0f
            );

            if (NPC.ai[0] == StateDash)
            {
                for (int i = 0; i < NPC.oldPos.Length; i++)
                {
                    float strength =
                        (NPC.oldPos.Length - i) /
                        (float)NPC.oldPos.Length;

                    Color ghostColor = new Color(85, 25, 170, 0) *
                        (strength * 0.55f);

                    Vector2 drawPosition =
                        NPC.oldPos[i] + NPC.Size / 2f - screenPos;

                    spriteBatch.Draw(
                        texture,
                        drawPosition,
                        NPC.frame,
                        ghostColor,
                        NPC.rotation,
                        origin,
                        NPC.scale,
                        effects,
                        0f
                    );
                }
            }

            // Desenha o sprite base com tom roxo para diferenciar do FleshWatcher.
            spriteBatch.Draw(
                texture,
                NPC.Center - screenPos,
                NPC.frame,
                Color.Lerp(drawColor, new Color(95, 55, 150), 0.45f),
                NPC.rotation,
                origin,
                NPC.scale,
                effects,
                0f
            );

            return false;
        }

        private static Vector2 SafeDirection(Vector2 vector)
        {
            if (vector == Vector2.Zero)
            {
                return Vector2.UnitY;
            }

            vector.Normalize();
            return vector;
        }
    }
}

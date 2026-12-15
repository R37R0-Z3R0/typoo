using Microsoft.Xna.Framework;
using Pelolelo.Items.Materials;
using Pelolelo.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.NPCs.Enemies
{
    public class Rootcrawler : ModNPC
    {
        private const int FrameCount = 4;
        private const int FrameWidth = 40;
        private const int FrameHeight = 24;

        private const float WalkSpeed = 1.55f;
        private const float Acceleration = 0.08f;
        private const float JumpSpeed = -4.6f;

        public override string Texture =>
            "Pelolelo/Assets/NPCs/Enemies/Rootcrawler";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = FrameCount;
        }

        public override void SetDefaults()
        {
            NPC.width = FrameWidth;
            NPC.height = FrameHeight;

            NPC.damage = 12;
            NPC.defense = 2;
            NPC.lifeMax = 38;

            NPC.knockBackResist = 0.55f;
            NPC.value = 45f;

            // aiStyle -1 significa: vamos controlar o comportamento manualmente no AI().
            NPC.aiStyle = -1;
            NPC.noGravity = false;
            NPC.noTileCollide = false;

            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath6;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;
            bool normalSurfaceForest = IsNormalSurfaceForest(player);
            bool normalUndergroundCave = IsNormalUndergroundCave(player);
            float awakeningMultiplier = VirelithWorldSystem.DownedGrovewarden ? 1.45f : 1f;

            if (normalSurfaceForest)
            {
                return 0.095f * awakeningMultiplier;
            }

            if (normalUndergroundCave)
            {
                return 0.055f * awakeningMultiplier;
            }

            return 0f;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (!player.active || player.dead)
            {
                NPC.velocity.X *= 0.92f;
                return;
            }

            // direction e spriteDirection trabalham juntos:
            // direction controla o lado para onde ele anda, spriteDirection controla para onde o sprite olha.
            NPC.direction = player.Center.X > NPC.Center.X ? 1 : -1;
            NPC.spriteDirection = NPC.direction;

            float desiredVelocityX = NPC.direction * WalkSpeed;
            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, desiredVelocityX, Acceleration);

            // Quando ele bate em uma parede ou degrau, tenta um pulinho curto.
            // Isso imita inimigos terrestres simples sem precisar copiar a IA inteira do zumbi.
            if (NPC.collideX && NPC.velocity.Y == 0f)
            {
                NPC.velocity.Y = JumpSpeed;
            }

            Lighting.AddLight(NPC.Center, 0.05f, 0.13f, 0.03f);
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frame.Width = FrameWidth;
            NPC.frame.Height = frameHeight;

            NPC.frameCounter++;

            // Quanto menor esse numero, mais rapida a animacao.
            if (NPC.frameCounter >= 7)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;

                if (NPC.frame.Y >= frameHeight * FrameCount)
                {
                    NPC.frame.Y = 0;
                }
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }

            int dustCount = NPC.life <= 0 ? 16 : 4;

            for (int i = 0; i < dustCount; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    NPC.position,
                    NPC.width,
                    NPC.height,
                    DustID.Grass,
                    Main.rand.NextFloat(-1.6f, 1.6f),
                    Main.rand.NextFloat(-1.8f, 0.8f),
                    100,
                    new Color(95, 68, 38),
                    0.9f
                );

                dust.noGravity = Main.rand.NextBool(3);
            }
        }

        public override void OnKill()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            // 40% de chance: NextFloat() gera um numero entre 0 e 1.
            // Se for menor que 0.4, o drop acontece.
            if (Main.rand.NextFloat() < 0.4f)
            {
                Item.NewItem(NPC.GetSource_Loot(), NPC.getRect(), ModContent.ItemType<RootFiber>(), Main.rand.Next(1, 3));
            }
        }

        private static bool IsNormalSurfaceForest(Player player)
        {
            return player.ZoneOverworldHeight &&
                !player.ZoneDesert &&
                !player.ZoneSnow &&
                !player.ZoneJungle &&
                !player.ZoneCorrupt &&
                !player.ZoneCrimson &&
                !player.ZoneHallow &&
                !player.ZoneDungeon;
        }

        private static bool IsNormalUndergroundCave(Player player)
        {
            bool undergroundOrCavern =
                player.ZoneDirtLayerHeight ||
                player.ZoneRockLayerHeight;

            return undergroundOrCavern &&
                !player.ZoneDesert &&
                !player.ZoneSnow &&
                !player.ZoneJungle &&
                !player.ZoneCorrupt &&
                !player.ZoneCrimson &&
                !player.ZoneHallow &&
                !player.ZoneDungeon;
        }
    }
}

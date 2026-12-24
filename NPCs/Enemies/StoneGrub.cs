using Microsoft.Xna.Framework;
using Pelolelo.Common.GlobalNPCs;
using Pelolelo.Items.Materials;
using Pelolelo.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.NPCs.Enemies
{
    // Larva blindada da caverna. Aparece depois do Stonewarden; lenta e dura.
    public class StoneGrub : ModNPC
    {
        public override string Texture => "Pelolelo/Assets/NPCs/Enemies/StoneGrub";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.width = 34;
            NPC.height = 22;
            NPC.damage = 18;
            NPC.defense = 14;
            NPC.lifeMax = 160;
            NPC.knockBackResist = 0.9f;
            NPC.value = 220f;
            NPC.aiStyle = -1;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath6;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (!VirelithWorldSystem.DownedStonewarden)
            {
                return 0f;
            }

            bool cavern = player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight;
            bool normalCave = cavern
                && !player.ZoneJungle
                && !player.ZoneSnow
                && !player.ZoneDesert
                && !player.ZoneHallow
                && !player.ZoneDungeon;

            if (normalCave)
            {
                return 0.085f;
            }

            return 0f;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (!player.active || player.dead)
            {
                NPC.velocity.X *= 0.9f;
                return;
            }

            NPC.direction = player.Center.X > NPC.Center.X ? 1 : -1;
            NPC.spriteDirection = NPC.direction;

            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, NPC.direction * 1.1f, 0.05f);

            NPC.ai[0] += 1f;

            // Pula devagar quando encosta em parede ou quando o jogador esta logo acima.
            if (NPC.velocity.Y == 0f)
            {
                bool blocked = NPC.collideX;
                bool nearAbove = NPC.ai[0] % 110f == 0f && System.Math.Abs(player.Center.X - NPC.Center.X) < 160f;

                if (blocked || nearAbove)
                {
                    NPC.velocity.Y = -4.6f;
                }
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }

            int count = NPC.life <= 0 ? 18 : 4;

            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Stone, Main.rand.NextFloat(-1.4f, 1.4f), Main.rand.NextFloat(-1.6f, 0.6f), 100, default, 1f);
                dust.noGravity = Main.rand.NextBool(3);
            }
        }

        public override void OnKill()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            // Eco dos Mortos nao solta item.
            if (EchoGlobalNPC.Check(NPC))
            {
                return;
            }

            if (Main.rand.NextFloat() < 0.5f)
            {
                Item.NewItem(NPC.GetSource_Loot(), NPC.getRect(), ModContent.ItemType<RootFiber>(), Main.rand.Next(1, 3));
            }

            if (Main.rand.NextFloat() < 0.25f)
            {
                Item.NewItem(NPC.GetSource_Loot(), NPC.getRect(), ModContent.ItemType<StoneCore>(), 1);
            }

            if (Main.rand.NextFloat() < 0.25f)
            {
                Item.NewItem(NPC.GetSource_Loot(), NPC.getRect(), ModContent.ItemType<LivingBark>(), 1);
            }
        }
    }
}

using Microsoft.Xna.Framework;
using Pelolelo.Common.GlobalNPCs;
using Pelolelo.Items.Materials;
using Pelolelo.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.NPCs.Enemies
{
    // Escaravelho do deserto. Aparece depois do Dunewarden, na superficie do deserto.
    public class DuneScarab : ModNPC
    {
        public override string Texture => "Pelolelo/Assets/NPCs/Enemies/DuneScarab";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.width = 30;
            NPC.height = 22;
            NPC.damage = 12;
            NPC.defense = 4;
            NPC.lifeMax = 70;
            NPC.knockBackResist = 0.45f;
            NPC.value = 90f;
            NPC.aiStyle = -1;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (!VirelithWorldSystem.DownedDunewarden)
            {
                return 0f;
            }

            if (player.ZoneDesert && player.ZoneOverworldHeight)
            {
                return 0.11f;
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

            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, NPC.direction * 2.6f, 0.12f);

            NPC.ai[0] += 1f;

            if (NPC.velocity.Y == 0f)
            {
                bool blocked = NPC.collideX;
                bool wantsHop = NPC.ai[0] % 70f == 0f && System.Math.Abs(player.Center.X - NPC.Center.X) < 200f;

                if (blocked || wantsHop)
                {
                    NPC.velocity.Y = -5.6f;
                    NPC.velocity.X = NPC.direction * 3.4f;
                }
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }

            int count = NPC.life <= 0 ? 14 : 4;

            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Sand, Main.rand.NextFloat(-1.4f, 1.4f), Main.rand.NextFloat(-1.6f, 0.6f), 100, default, 0.9f);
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
                Item.NewItem(NPC.GetSource_Loot(), NPC.getRect(), ModContent.ItemType<DuneCore>(), 1);
            }
        }
    }
}

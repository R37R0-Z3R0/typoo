using Microsoft.Xna.Framework;
using Pelolelo.Common.GlobalNPCs;
using Pelolelo.Items.Materials;
using Pelolelo.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.NPCs.Enemies
{
    // Luz gelada que flutua na neve. Aparece depois do Frostwarden.
    public class FrostWisp : ModNPC
    {
        public override string Texture => "Pelolelo/Assets/NPCs/Enemies/FrostWisp";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.width = 24;
            NPC.height = 24;
            NPC.damage = 12;
            NPC.defense = 2;
            NPC.lifeMax = 50;
            NPC.knockBackResist = 0.3f;
            NPC.value = 100f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = false;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath7;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (!VirelithWorldSystem.DownedFrostwarden)
            {
                return 0f;
            }

            bool suitableHeight = player.ZoneOverworldHeight || player.ZoneDirtLayerHeight;

            if (player.ZoneSnow && suitableHeight)
            {
                return 0.1f;
            }

            return 0f;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (!player.active || player.dead)
            {
                NPC.velocity.Y -= 0.08f;
                NPC.timeLeft = 10;
                return;
            }

            Lighting.AddLight(NPC.Center, 0.2f, 0.35f, 0.5f);

            NPC.spriteDirection = player.Center.X > NPC.Center.X ? 1 : -1;

            Vector2 to = player.Center - NPC.Center;
            Vector2 desired = to.SafeNormalize(Vector2.UnitX) * 2.6f;
            desired.Y += (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 2.6f + NPC.whoAmI) * 0.7f;

            // Nao atravessa chao nem parede: quica quando bate.
            if (NPC.collideX)
            {
                desired.X = -desired.X;
            }

            if (NPC.collideY)
            {
                desired.Y = -desired.Y;
            }

            NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.05f);

            if (NPC.collideX && NPC.velocity.X * NPC.oldVelocity.X > 0f)
            {
                NPC.velocity.X = -NPC.oldVelocity.X * 0.5f;
            }

            if (NPC.collideY && NPC.velocity.Y * NPC.oldVelocity.Y > 0f)
            {
                NPC.velocity.Y = -System.Math.Max(1.2f, System.Math.Abs(NPC.oldVelocity.Y) * 0.5f);
            }

            if (Main.rand.NextBool(8))
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Snow, 0f, 0.6f, 120, default, 0.8f);
                dust.noGravity = true;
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
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Snow, Main.rand.NextFloat(-1.4f, 1.4f), Main.rand.NextFloat(-1.6f, 0.6f), 100, default, 0.9f);
                dust.noGravity = true;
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
                Item.NewItem(NPC.GetSource_Loot(), NPC.getRect(), ModContent.ItemType<FrostCore>(), 1);
            }
        }
    }
}

using Pelolelo.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Common.GlobalNPCs
{
    // Ecos dos Mortos: cada inimigo morto pode virar um eco transparente dele mesmo.
    public class EchoSpawnGlobalNPC : GlobalNPC
    {
        public override void OnKill(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            if (npc.GetGlobalNPC<EchoGlobalNPC>().IsEcho)
            {
                return;
            }

            // Chefe nao vira eco. A primeira morte dele aumenta a chance dos ecos.
            if (npc.boss)
            {
                VirelithWorldSystem.MarkBossFirstKilled(npc.type, npc.Center);
                return;
            }

            // So criaturas hostis viram eco: nada de cidade, critter ou bicho muito fraco.
            if (npc.friendly || npc.townNPC || npc.lifeMax <= 5 || NPCID.Sets.CountsAsCritter[npc.type])
            {
                return;
            }

            if (Main.rand.NextFloat() >= VirelithWorldSystem.EchoChance)
            {
                return;
            }

            SpawnEcho(npc);
        }

        private static void SpawnEcho(NPC dead)
        {
            int index = NPC.NewNPC(dead.GetSource_Death(), (int)dead.Center.X, (int)dead.Center.Y, dead.type);

            if (index < 0 || index >= Main.maxNPCs)
            {
                return;
            }

            NPC echo = Main.npc[index];
            echo.GetGlobalNPC<EchoGlobalNPC>().IsEcho = true;
            echo.alpha = 130;
            echo.value = 0f;
            echo.netUpdate = true;

            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, index);
            }
        }
    }
}

using System.Collections.Generic;
using Pelolelo.Systems;
using Terraria;
using Terraria.ModLoader;

namespace Pelolelo.Common.GlobalNPCs
{
    public class DevNPCBanGlobalNPC : GlobalNPC
    {
        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if (!DevNPCBanSystem.HasBannedNPCs)
            {
                return;
            }

            // O spawn pool e a lista de NPCs que o Terraria pode escolher para nascer agora.
            // Remover o tipo daqui impede o spawn natural do NPC banido.
            foreach (int npcType in DevNPCBanSystem.BannedNpcTypes)
            {
                pool.Remove(npcType);
            }
        }

        public override bool PreAI(NPC npc)
        {
            if (!DevNPCBanSystem.IsBanned(npc.type))
            {
                return true;
            }

            // Este segundo bloqueio cobre NPCs que nasceram por codigo especial,
            // statue, evento ou algum caminho que nao passou pelo spawn pool normal.
            npc.active = false;
            return false;
        }
    }
}

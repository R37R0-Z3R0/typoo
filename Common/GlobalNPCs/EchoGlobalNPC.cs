using Terraria;
using Terraria.ModLoader;

namespace Pelolelo.Common.GlobalNPCs
{
    // Marca os NPCs que sao Ecos dos Mortos.
    public class EchoGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public bool IsEcho { get; set; }

        public static bool Check(NPC npc)
        {
            return npc.GetGlobalNPC<EchoGlobalNPC>().IsEcho;
        }

        public override void PostAI(NPC npc)
        {
            // Mantem o eco transparente mesmo depois que a IA do NPC original roda.
            if (IsEcho)
            {
                npc.alpha = 130;
            }
        }
    }
}

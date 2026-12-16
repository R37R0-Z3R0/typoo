using Pelolelo.Items.Lore;
using Pelolelo.NPCs.Bosses;
using Pelolelo.Systems;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Common.GlobalNPCs
{
    public class RootSealProgressGlobalNPC : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            return entity.type == ModContent.NPCType<Grovewarden>();
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            // Este drop fica separado do arquivo do boss.
            // Assim o Grovewarden continua cuidando da luta, e este GlobalNPC cuida da progressao do mundo.
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RootSealFragment>()));
        }

        public override void OnKill(NPC npc)
        {
            // Quando o Grovewarden morre, o mundo salva que o primeiro selo enfraqueceu.
            // A partir dessa flag, outros sistemas podem mudar spawns, efeitos e lore.
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                VirelithWorldSystem.MarkGrovewardenDefeated(npc.Center);
            }
        }
    }
}

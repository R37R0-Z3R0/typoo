using Pelolelo.Items.Lore;
using Pelolelo.Items.Materials;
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
            int type = entity.type;

            return type == ModContent.NPCType<Grovewarden>()
                || type == ModContent.NPCType<Dunewarden>()
                || type == ModContent.NPCType<Tidewarden>()
                || type == ModContent.NPCType<Thornwarden>()
                || type == ModContent.NPCType<Frostwarden>()
                || type == ModContent.NPCType<Stonewarden>();
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            // O fragmento do primeiro selo continua so no Grovewarden.
            if (npc.type == ModContent.NPCType<Grovewarden>())
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RootSealFragment>()));
            }

            // Cada Warden solta o proprio nucleo, material das armas do bioma dele.
            if (npc.type == ModContent.NPCType<Dunewarden>())
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<DuneCore>(), 1, 2, 4));
            }
            else if (npc.type == ModContent.NPCType<Tidewarden>())
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<BrineCore>(), 1, 2, 4));
            }
            else if (npc.type == ModContent.NPCType<Thornwarden>())
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ThornCore>(), 1, 2, 4));
            }
            else if (npc.type == ModContent.NPCType<Frostwarden>())
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrostCore>(), 1, 2, 4));
            }
            else if (npc.type == ModContent.NPCType<Stonewarden>())
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StoneCore>(), 1, 2, 4));
            }
        }

        public override void OnKill(NPC npc)
        {
            // Quando um Warden morre, o mundo salva a flag do bioma dele.
            // A partir dessa flag, os inimigos novos do bioma podem nascer.
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            int type = npc.type;

            if (type == ModContent.NPCType<Grovewarden>())
            {
                VirelithWorldSystem.MarkWardenDefeated(VirelithWorldSystem.WardenGrove, npc.Center);
            }
            else if (type == ModContent.NPCType<Dunewarden>())
            {
                VirelithWorldSystem.MarkWardenDefeated(VirelithWorldSystem.WardenDune, npc.Center);
            }
            else if (type == ModContent.NPCType<Tidewarden>())
            {
                VirelithWorldSystem.MarkWardenDefeated(VirelithWorldSystem.WardenTide, npc.Center);
            }
            else if (type == ModContent.NPCType<Thornwarden>())
            {
                VirelithWorldSystem.MarkWardenDefeated(VirelithWorldSystem.WardenThorn, npc.Center);
            }
            else if (type == ModContent.NPCType<Frostwarden>())
            {
                VirelithWorldSystem.MarkWardenDefeated(VirelithWorldSystem.WardenFrost, npc.Center);
            }
            else if (type == ModContent.NPCType<Stonewarden>())
            {
                VirelithWorldSystem.MarkWardenDefeated(VirelithWorldSystem.WardenStone, npc.Center);
            }
        }
    }
}

using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Pelolelo.Systems
{
    public class VirelithWorldSystem : ModSystem
    {
        private const string DownedGrovewardenKey = "DownedGrovewarden";

        public static bool DownedGrovewarden { get; private set; }

        public override void ClearWorld()
        {
            // Static guarda valor enquanto o jogo esta aberto.
            // ClearWorld evita que o progresso de um mundo vaze para outro.
            DownedGrovewarden = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            // So salvamos true. Se for false, nao precisa ocupar espaco no save.
            if (DownedGrovewarden)
            {
                tag[DownedGrovewardenKey] = true;
            }
        }

        public override void LoadWorldData(TagCompound tag)
        {
            DownedGrovewarden = tag.ContainsKey(DownedGrovewardenKey);
        }

        public override void NetSend(BinaryWriter writer)
        {
            // Multiplayer: servidor envia o estado do mundo para os clientes.
            writer.Write(DownedGrovewarden);
        }

        public override void NetReceive(BinaryReader reader)
        {
            DownedGrovewarden = reader.ReadBoolean();
        }

        public static void MarkGrovewardenDefeated(Vector2 position)
        {
            if (DownedGrovewarden)
            {
                return;
            }

            DownedGrovewarden = true;
            Color messageColor = new Color(118, 195, 78);
            string message = "The Root Seal weakens. The forest begins to remember you.";

            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Main.NewText(message, messageColor.R, messageColor.G, messageColor.B);
            }
            else if (Main.netMode == NetmodeID.Server)
            {
                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(message), messageColor);
                NetMessage.SendData(MessageID.WorldData);
            }

            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }

            for (int i = 0; i < 45; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    position - new Vector2(36f, 36f),
                    72,
                    72,
                    DustID.Grass,
                    Main.rand.NextFloat(-3f, 3f),
                    Main.rand.NextFloat(-4f, 1f),
                    120,
                    default,
                    1.6f
                );

                dust.noGravity = true;
            }
        }
    }
}

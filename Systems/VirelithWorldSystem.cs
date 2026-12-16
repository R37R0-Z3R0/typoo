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
        private const string LivingGroveKey = "LivingGroveDome";
        private const string LivingGroveXKey = "LivingGroveDomeX";
        private const string LivingGroveYKey = "LivingGroveDomeY";

        // Tamanho aproximado do bioma da Clareira Viva em volta do centro do domo.
        private const int LivingGroveHalfWidth = 86;
        private const int LivingGroveHalfHeightUp = 90;
        private const int LivingGroveHalfHeightDown = 12;

        public static bool DownedGrovewarden { get; private set; }

        // Onde o domo da Clareira Viva nasceu ou foi summonado (coordenadas de tile).
        public static bool HasLivingGroveDome { get; private set; }
        public static Point LivingGroveCenter { get; private set; }

        public override void ClearWorld()
        {
            // Static guarda valor enquanto o jogo esta aberto.
            // ClearWorld evita que o progresso de um mundo vaze para outro.
            DownedGrovewarden = false;
            HasLivingGroveDome = false;
            LivingGroveCenter = Point.Zero;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            // So salvamos true. Se for false, nao precisa ocupar espaco no save.
            if (DownedGrovewarden)
            {
                tag[DownedGrovewardenKey] = true;
            }

            if (HasLivingGroveDome)
            {
                tag[LivingGroveKey] = true;
                tag[LivingGroveXKey] = LivingGroveCenter.X;
                tag[LivingGroveYKey] = LivingGroveCenter.Y;
            }
        }

        public override void LoadWorldData(TagCompound tag)
        {
            DownedGrovewarden = tag.ContainsKey(DownedGrovewardenKey);
            HasLivingGroveDome = tag.ContainsKey(LivingGroveKey);

            if (HasLivingGroveDome)
            {
                int centerX = tag.GetInt(LivingGroveXKey);
                int centerY = tag.GetInt(LivingGroveYKey);
                LivingGroveCenter = new Point(centerX, centerY);
            }
            else
            {
                LivingGroveCenter = Point.Zero;
            }
        }

        public override void NetSend(BinaryWriter writer)
        {
            // Multiplayer: servidor envia o estado do mundo para os clientes.
            writer.Write(DownedGrovewarden);
            writer.Write(HasLivingGroveDome);
            writer.Write(LivingGroveCenter.X);
            writer.Write(LivingGroveCenter.Y);
        }

        public override void NetReceive(BinaryReader reader)
        {
            DownedGrovewarden = reader.ReadBoolean();
            HasLivingGroveDome = reader.ReadBoolean();
            int centerX = reader.ReadInt32();
            int centerY = reader.ReadInt32();
            LivingGroveCenter = HasLivingGroveDome ? new Point(centerX, centerY) : Point.Zero;
        }

        // Chamado quando o domo da Clareira Viva e construido (mundo novo ou item de teste).
        public static void SetLivingGroveDome(int centerX, int floorY)
        {
            HasLivingGroveDome = true;
            LivingGroveCenter = new Point(centerX, floorY);

            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.WorldData);
            }
        }

        public static bool IsInsideLivingGrove(int tileX, int tileY)
        {
            if (!HasLivingGroveDome)
            {
                return false;
            }

            int offsetX = tileX - LivingGroveCenter.X;
            int offsetY = tileY - LivingGroveCenter.Y;

            return System.Math.Abs(offsetX) <= LivingGroveHalfWidth
                && offsetY >= -LivingGroveHalfHeightUp
                && offsetY <= LivingGroveHalfHeightDown;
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

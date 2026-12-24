using System.Collections.Generic;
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
        private const string DownedDunewardenKey = "DownedDunewarden";
        private const string DownedTidewardenKey = "DownedTidewarden";
        private const string DownedThornwardenKey = "DownedThornwarden";
        private const string DownedFrostwardenKey = "DownedFrostwarden";
        private const string DownedStonewardenKey = "DownedStonewarden";
        private const string LivingGroveKey = "LivingGroveDome";
        private const string LivingGroveXKey = "LivingGroveDomeX";
        private const string LivingGroveYKey = "LivingGroveDomeY";
        private const string EchoBossTypesKey = "EchoBossTypes";

        // Ecos dos Mortos: 1% de chance por criatura morta + 0,25% por chefe morto a primeira vez.
        public const float EchoBaseChance = 0.01f;
        public const float EchoBossBonus = 0.0025f;

        // Tamanho aproximado do bioma da Clareira Viva em volta do centro do domo.
        private const int LivingGroveHalfWidth = 86;
        private const int LivingGroveHalfHeightUp = 90;
        private const int LivingGroveHalfHeightDown = 12;

        // Indices usados por MarkWardenDefeated. Mantem a chamada simples no GlobalNPC.
        public const int WardenGrove = 0;
        public const int WardenDune = 1;
        public const int WardenTide = 2;
        public const int WardenThorn = 3;
        public const int WardenFrost = 4;
        public const int WardenStone = 5;

        public static bool DownedGrovewarden { get; private set; }
        public static bool DownedDunewarden { get; private set; }
        public static bool DownedTidewarden { get; private set; }
        public static bool DownedThornwarden { get; private set; }
        public static bool DownedFrostwarden { get; private set; }
        public static bool DownedStonewarden { get; private set; }

        // Tipos de chefe que ja morreram pelo menos uma vez neste mundo.
        private static readonly HashSet<int> echoBossTypes = new HashSet<int>();

        public static float EchoChance => EchoBaseChance + EchoBossBonus * echoBossTypes.Count;

        // Onde o domo da Clareira Viva nasceu ou foi summonado (coordenadas de tile).
        public static bool HasLivingGroveDome { get; private set; }
        public static Point LivingGroveCenter { get; private set; }

        public override void ClearWorld()
        {
            // Static guarda valor enquanto o jogo esta aberto.
            // ClearWorld evita que o progresso de um mundo vaze para outro.
            DownedGrovewarden = false;
            DownedDunewarden = false;
            DownedTidewarden = false;
            DownedThornwarden = false;
            DownedFrostwarden = false;
            DownedStonewarden = false;
            echoBossTypes.Clear();
            HasLivingGroveDome = false;
            LivingGroveCenter = Point.Zero;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            // So salvamos true. Se for false, nao precisa ocupar espaco no save.
            if (DownedGrovewarden) tag[DownedGrovewardenKey] = true;
            if (DownedDunewarden) tag[DownedDunewardenKey] = true;
            if (DownedTidewarden) tag[DownedTidewardenKey] = true;
            if (DownedThornwarden) tag[DownedThornwardenKey] = true;
            if (DownedFrostwarden) tag[DownedFrostwardenKey] = true;
            if (DownedStonewarden) tag[DownedStonewardenKey] = true;

            if (echoBossTypes.Count > 0)
            {
                tag[EchoBossTypesKey] = new List<int>(echoBossTypes);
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
            DownedDunewarden = tag.ContainsKey(DownedDunewardenKey);
            DownedTidewarden = tag.ContainsKey(DownedTidewardenKey);
            DownedThornwarden = tag.ContainsKey(DownedThornwardenKey);
            DownedFrostwarden = tag.ContainsKey(DownedFrostwardenKey);
            DownedStonewarden = tag.ContainsKey(DownedStonewardenKey);
            echoBossTypes.Clear();

            if (tag.ContainsKey(EchoBossTypesKey))
            {
                foreach (int npcType in tag.GetList<int>(EchoBossTypesKey))
                {
                    echoBossTypes.Add(npcType);
                }
            }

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
            writer.Write(DownedDunewarden);
            writer.Write(DownedTidewarden);
            writer.Write(DownedThornwarden);
            writer.Write(DownedFrostwarden);
            writer.Write(DownedStonewarden);
            writer.Write(echoBossTypes.Count);
            writer.Write(HasLivingGroveDome);
            writer.Write(LivingGroveCenter.X);
            writer.Write(LivingGroveCenter.Y);
        }

        public override void NetReceive(BinaryReader reader)
        {
            DownedGrovewarden = reader.ReadBoolean();
            DownedDunewarden = reader.ReadBoolean();
            DownedTidewarden = reader.ReadBoolean();
            DownedThornwarden = reader.ReadBoolean();
            DownedFrostwarden = reader.ReadBoolean();
            DownedStonewarden = reader.ReadBoolean();
            reader.ReadInt32();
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
            MarkWardenDefeated(WardenGrove, position);
        }

        // A primeira morte de um chefe aumenta a chance dos Ecos dos Mortos e avisa no chat.
        public static void MarkBossFirstKilled(int npcType, Vector2 position)
        {
            if (echoBossTypes.Contains(npcType))
            {
                return;
            }

            echoBossTypes.Add(npcType);

            string text = "The echoes resonate louder and louder.";
            Color color = new Color(196, 208, 255);

            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Main.NewText(text, color.R, color.G, color.B);
            }
            else if (Main.netMode == NetmodeID.Server)
            {
                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), color);
                NetMessage.SendData(MessageID.WorldData);
            }

            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }

            for (int i = 0; i < 30; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    position - new Vector2(30f, 30f),
                    60,
                    60,
                    DustID.Smoke,
                    Main.rand.NextFloat(-2.5f, 2.5f),
                    Main.rand.NextFloat(-3.5f, 0.5f),
                    120,
                    default,
                    1.4f
                );

                dust.noGravity = true;
            }
        }

        // Cada Warden morto abre o bioma dele para os inimigos novos do pre-Hardmode.
        public static void MarkWardenDefeated(int warden, Vector2 position)
        {
            string message;
            Color color;
            int dustType;

            switch (warden)
            {
                case WardenGrove:
                    if (DownedGrovewarden) return;
                    DownedGrovewarden = true;
                    message = "The Root Seal weakens. The forest begins to remember you.";
                    color = new Color(118, 195, 78);
                    dustType = DustID.Grass;
                    break;

                case WardenDune:
                    if (DownedDunewarden) return;
                    DownedDunewarden = true;
                    message = "The pyramid sleeps. Sand stirs beneath the dunes.";
                    color = new Color(226, 190, 108);
                    dustType = DustID.Sand;
                    break;

                case WardenTide:
                    if (DownedTidewarden) return;
                    DownedTidewarden = true;
                    message = "The shell closes for good. The tide calls new shells to shore.";
                    color = new Color(104, 190, 214);
                    dustType = DustID.Water;
                    break;

                case WardenThorn:
                    if (DownedThornwarden) return;
                    DownedThornwarden = true;
                    message = "The hunter falls. Tiny jaws wake up in the jungle.";
                    color = new Color(120, 194, 96);
                    dustType = DustID.Grass;
                    break;

                case WardenFrost:
                    if (DownedFrostwarden) return;
                    DownedFrostwarden = true;
                    message = "The antlers crack. Cold lights drift over the snow.";
                    color = new Color(168, 216, 240);
                    dustType = DustID.Snow;
                    break;

                case WardenStone:
                    if (DownedStonewarden) return;
                    DownedStonewarden = true;
                    message = "The mountain is silent. Something armored moves in the caves.";
                    color = new Color(196, 176, 146);
                    dustType = DustID.Stone;
                    break;

                default:
                    return;
            }

            string text = message;

            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Main.NewText(text, color.R, color.G, color.B);
            }
            else if (Main.netMode == NetmodeID.Server)
            {
                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), color);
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
                    dustType,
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

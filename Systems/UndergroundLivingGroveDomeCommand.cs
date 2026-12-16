using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Systems
{
    public class UndergroundLivingGroveDomeCommand : ModCommand
    {
        public override CommandType Type => CommandType.Chat;

        public override string Command => "grovedome";

        public override string Usage => "/grovedome";

        public override string Description => "Places an Underground Living Grove Dome near your current underground position for testing.";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            Player player = caller.Player;
            int playerTileX = (int)(player.Center.X / 16f);
            int playerTileY = (int)(player.Center.Y / 16f);
            int preferredFloorY = playerTileY + 36;

            // Se o jogador estiver na superficie, joga a busca para uma profundidade subterranea.
            if (preferredFloorY < Main.worldSurface + 90)
            {
                preferredFloorY = (int)Main.worldSurface + 140;
            }

            if (UndergroundLivingGroveDomeSystem.TryPlaceDomeNear(playerTileX, preferredFloorY, 240, out Point placedAt))
            {
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendTileSquare(-1, placedAt.X, placedAt.Y - 38, 240);
                }

                caller.Reply($"Underground Living Grove Dome placed near tile X:{placedAt.X}, Y:{placedAt.Y}.");
            }
            else
            {
                caller.Reply("Could not find enough underground stone/dirt nearby for the dome.");
            }
        }
    }
}

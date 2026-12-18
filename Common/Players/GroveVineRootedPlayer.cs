using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace Pelolelo.Common.Players
{
    public class GroveVineRootedPlayer : ModPlayer
    {
        public bool Rooted;

        // Contado pelo projetil da vinha enquanto ele puxa o jogador.
        // Nao e zerado em ResetEffects: o projetil roda depois do player.
        public int VinePullTicks;
        public float VinePullX;

        public override void ResetEffects()
        {
            Rooted = false;
        }

        public override void PreUpdateMovement()
        {
            if (VinePullTicks > 0)
            {
                // A vinha do boss esta puxando: o jogador nao consegue se mexer.
                VinePullTicks--;

                Player.controlLeft = false;
                Player.controlRight = false;
                Player.controlUp = false;
                Player.controlDown = false;
                Player.controlJump = false;
                Player.controlHook = false;
                Player.controlMount = false;

                // A velocidade vem do projetil da vinha.
                Player.velocity.X = VinePullX;
                return;
            }

            if (!Rooted)
            {
                return;
            }

            // Preso pela raiz por pouco tempo: sem andar e sem pular.
            Player.controlLeft = false;
            Player.controlRight = false;
            Player.controlJump = false;
            Player.velocity.X *= 0.08f;

            if (Player.velocity.Y < 0f)
            {
                Player.velocity.Y *= 0.15f;
            }

            Player.velocity.Y = MathHelper.Clamp(Player.velocity.Y + 0.55f, -2f, 7f);
        }
    }
}

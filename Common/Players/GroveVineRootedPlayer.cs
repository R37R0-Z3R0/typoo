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

        public override void ResetEffects()
        {
            Rooted = false;
        }

        public override void PreUpdateMovement()
        {
            if (VinePullTicks > 0)
            {
                // A vinha do boss esta puxando: tira o controle do jogador
                // e deixa a velocidade que o projetil definiu.
                VinePullTicks--;
                Player.controlLeft = false;
                Player.controlRight = false;
                Player.controlJump = false;
                return;
            }

            if (!Rooted)
            {
                return;
            }

            // Bloqueia movimento horizontal e pulo por pouco tempo.
            // A velocidade vertical para baixo continua, para nao deixar o jogador flutuando.
            Player.controlLeft = false;
            Player.controlRight = false;
            Player.controlJump = false;
            Player.velocity.X *= 0.08f;

            if (Player.velocity.Y < 0f)
            {
                Player.velocity.Y *= 0.15f;
            }

            // A vinha vem do chao, entao ela tambem puxa o player para baixo.
            // Isso impede que o jogador fique "preso no ar" durante o efeito.
            Player.velocity.Y = MathHelper.Clamp(Player.velocity.Y + 0.55f, -2f, 7f);
        }
    }
}

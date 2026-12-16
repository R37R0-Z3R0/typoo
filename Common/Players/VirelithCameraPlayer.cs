using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Common.Players
{
    public class VirelithCameraPlayer : ModPlayer
    {
        private Vector2 focusCenter;
        private int focusTimer;
        private int focusDuration;
        private float shakeStrength;
        private bool hardFocus;

        public void FocusOn(
            Vector2 worldCenter,
            int remainingTicks,
            int totalTicks,
            float screenShake = 0f,
            bool forceExactFocus = false)
        {
            if (Main.netMode == NetmodeID.Server || remainingTicks <= 0)
            {
                return;
            }

            focusCenter = worldCenter;
            focusTimer = remainingTicks;
            focusDuration = System.Math.Max(1, totalTicks);
            shakeStrength = System.Math.Max(shakeStrength, screenShake);
            hardFocus = hardFocus || forceExactFocus;
        }

        public override void ModifyScreenPosition()
        {
            if (focusTimer <= 0)
            {
                hardFocus = false;
                shakeStrength = 0f;
                return;
            }

            // ModifyScreenPosition roda depois do calculo normal da camera.
            // Por isso este e o lugar certo para fazer cutscene de camera.
            Vector2 screenCenter = new Vector2(
                Main.screenWidth * 0.5f,
                Main.screenHeight * 0.5f
            );

            Vector2 desiredScreenPosition = focusCenter - screenCenter;

            // Um pequeno deslocamento para cima deixa o boss mais imponente,
            // em vez de exatamente grudado no centro geometrico da tela.
            desiredScreenPosition.Y -= 56f;

            if (hardFocus)
            {
                Main.screenPosition = desiredScreenPosition;
            }
            else
            {
                float remainingRatio = focusTimer / (float)focusDuration;
                float focusStrength = MathHelper.Clamp(remainingRatio * 1.35f, 0f, 1f);
                float cameraSpeed = MathHelper.Lerp(0.04f, 0.18f, focusStrength);

                Main.screenPosition = Vector2.Lerp(
                    Main.screenPosition,
                    desiredScreenPosition,
                    cameraSpeed
                );
            }

            if (shakeStrength > 0f)
            {
                Main.screenPosition += new Vector2(
                    Main.rand.NextFloat(-shakeStrength, shakeStrength),
                    Main.rand.NextFloat(-shakeStrength, shakeStrength)
                );

                shakeStrength *= 0.88f;
            }

            focusTimer--;
        }
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Systems;

namespace Pelolelo.Common.Players
{
    public class RootSealAwakeningPlayer : ModPlayer
    {
        public override void PostUpdate()
        {
            if (!VirelithWorldSystem.DownedGrovewarden || Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            if (!IsRootAwakeningArea() || !Main.rand.NextBool(70))
            {
                return;
            }

            // Efeito apenas visual: pequenas particulas verdes dizem que a floresta acordou.
            // Isso nao muda dano, inventario ou mundo. E atmosfera.
            Vector2 position = Player.Center + new Vector2(
                Main.rand.NextFloat(-420f, 420f),
                Main.rand.NextFloat(-260f, 160f)
            );

            Dust dust = Dust.NewDustDirect(
                position,
                8,
                8,
                DustID.Grass,
                Main.rand.NextFloat(-0.5f, 0.5f),
                Main.rand.NextFloat(-1.1f, -0.2f),
                130,
                new Color(86, 170, 65),
                Main.rand.NextFloat(0.7f, 1.15f)
            );

            dust.noGravity = true;
            dust.fadeIn = 0.8f;
        }

        private bool IsRootAwakeningArea()
        {
            bool surfaceForest = Player.ZoneOverworldHeight &&
                !Player.ZoneDesert &&
                !Player.ZoneSnow &&
                !Player.ZoneJungle &&
                !Player.ZoneCorrupt &&
                !Player.ZoneCrimson &&
                !Player.ZoneHallow &&
                !Player.ZoneDungeon;

            bool normalCave = (Player.ZoneDirtLayerHeight || Player.ZoneRockLayerHeight) &&
                !Player.ZoneDesert &&
                !Player.ZoneSnow &&
                !Player.ZoneJungle &&
                !Player.ZoneCorrupt &&
                !Player.ZoneCrimson &&
                !Player.ZoneHallow &&
                !Player.ZoneDungeon;

            return surfaceForest || normalCave;
        }
    }
}

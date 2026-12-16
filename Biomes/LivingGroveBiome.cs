using Pelolelo.Systems;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Pelolelo.Biomes
{
    // Bioma da Clareira Viva: conta como bioma de superficie, mas ativa perto do domo em qualquer camada.
    public class LivingGroveBiome : ModBiome
    {
        // Nome que aparece no bestiario.
        public override LocalizedText DisplayName =>
            Language.GetOrRegister("Mods.Pelolelo.Biomes.LivingGroveBiome.DisplayName", () => "Living Grove");

        // Sem musica propria por enquanto; -1 mantem a musica normal do lugar.
        public override int Music => -1;

        // Icone e fundo do bestiario usando imagens que ja existem no mod.
        public override string BestiaryIcon => "Pelolelo/Assets/Items/Placeable/ForestGodTotem";
        public override string BackgroundPath => "Pelolelo/Assets/NPCs/Bosses/GrovewardenIntro";

        public override bool IsBiomeActive(Player player)
        {
            // Nao checa a altura: o domo fica no subterraneo, mas o bioma conta como superficie.
            int tileX = (int)(player.Center.X / 16f);
            int tileY = (int)(player.Center.Y / 16f);

            return VirelithWorldSystem.IsInsideLivingGrove(tileX, tileY);
        }
    }
}

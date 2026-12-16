using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Materials
{
    public class LivingBark : ModItem
    {
        public override string Texture =>
            "Pelolelo/Assets/Items/Materials/LivingBark";

        public override void SetDefaults()
        {
            // Quantos itens podem ficar juntos no mesmo slot.
            Item.maxStack = 9999;

            // Valor de venda. Aqui vale 1 moeda de cobre.
            Item.value = Item.sellPrice(copper: 1);

            // Raridade branca, comum de comeco de jogo.
            Item.rare = ItemRarityID.White;
        }
    }
}

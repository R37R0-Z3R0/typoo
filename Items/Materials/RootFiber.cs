using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Materials
{
    public class RootFiber : ModItem
    {
        public override string Texture =>
            "Pelolelo/Assets/Items/Materials/RootFiber";

        public override void SetDefaults()
        {
            // Material simples: serve como base para crafts de raiz no capitulo Living Grove.
            Item.maxStack = 9999;
            Item.value = Item.sellPrice(copper: 2);
            Item.rare = ItemRarityID.White;
        }
    }
}

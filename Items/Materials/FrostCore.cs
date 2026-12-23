using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Materials
{
    // Material do Frostwarden. Gelo antigo que nao derrete.
    public class FrostCore : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Materials/FrostCore";

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = 9999;
            Item.value = Item.sellPrice(silver: 2);
            Item.rare = ItemRarityID.Blue;
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Materials
{
    // Material do Dunewarden. A areia compactada guarda parte do que a runa de Sanblo ainda lembra.
    public class DuneCore : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Materials/DuneCore";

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

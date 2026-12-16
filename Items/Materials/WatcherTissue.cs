using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Materials
{
    public class WatcherTissue : ModItem
    {
        public override string Texture =>
            "Terraria/Images/Item_" + ItemID.TissueSample;

        public override void SetDefaults()
        {
            // Material base da rota Crimson Hollow.
            // Por enquanto usa textura vanilla para evitar erro de asset faltando.
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = 9999;
            Item.value = Item.sellPrice(silver: 1);
            Item.rare = ItemRarityID.LightRed;
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Materials
{
    public class VoidTissue : ModItem
    {
        public override string Texture =>
            "Terraria/Images/Item_" + ItemID.ShadowScale;

        public override void SetDefaults()
        {
            // Material base da rota Corrupt Hollow.
            // O sprite temporario evita quebrar o mod enquanto o visual definitivo nao existe.
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = 9999;
            Item.value = Item.sellPrice(silver: 1);
            Item.rare = ItemRarityID.LightRed;
        }
    }
}

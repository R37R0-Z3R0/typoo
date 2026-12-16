using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Placeable
{
    public class InkWood : ModItem
    {
        public override string Texture =>
            "Pelolelo/Assets/Tiles/Blocks/InkWood";

        public override void SetDefaults()
        {
            // Tamanho do sprite no inventario.
            Item.width = 16;
            Item.height = 16;

            // Quantidade maxima que pode ficar no mesmo slot.
            Item.maxStack = Item.CommonMaxStack;

            // O item e consumido quando colocado no mundo.
            Item.consumable = true;

            // Estilo de uso de bloco: o personagem balanca o item para colocar.
            Item.useStyle = ItemUseStyleID.Swing;

            // Velocidade para colocar o bloco.
            Item.useTime = 10;
            Item.useAnimation = 15;

            // Permite usar segurando o botao do mouse.
            Item.autoReuse = true;

            // Permite o personagem virar para colocar o bloco.
            Item.useTurn = true;

            // Define qual tile este item coloca no mundo.
            Item.createTile = ModContent.TileType<global::Pelolelo.Tiles.InkWoodTile>();

            // Valor e raridade do item.
            Item.value = Item.sellPrice(copper: 5);
            Item.rare = ItemRarityID.White;
        }
    }
}

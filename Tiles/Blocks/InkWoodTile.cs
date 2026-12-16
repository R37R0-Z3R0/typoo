using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Tiles
{
    public class InkWoodTile : ModTile
    {
        public override string Texture =>
            "Pelolelo/Assets/Tiles/Blocks/InkWoodTile";

        public override void SetStaticDefaults()
        {
            // Faz o bloco ser solido.
            Main.tileSolid[Type] = true;

            // Faz o bloco impedir a passagem de luz.
            Main.tileBlockLight[Type] = true;

            // Permite misturar visualmente com terra/pedra de forma basica.
            Main.tileMergeDirt[Type] = true;

            // Define o efeito de poeira e o som quando o bloco e quebrado.
            DustType = DustID.WoodFurniture;
            HitSound = SoundID.Dig;

            // Define qual item cai quando o jogador quebra este bloco.
            RegisterItemDrop(ModContent.ItemType<global::Pelolelo.Items.Placeable.InkWood>());

            // Cor que aparece no mapa quando o bloco e revelado.
            AddMapEntry(new Color(35, 25, 50));
        }
    }
}

using Microsoft.Xna.Framework;
using Pelolelo.Items.Placeable;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Pelolelo.Tiles.Furniture
{
    public class ForestGodTotemTile : ModTile
    {
        public override string Texture =>
            "Pelolelo/Assets/Tiles/Furniture/ForestGodTotem";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileLighted[Type] = true;

            // Um multitile 2x3: dois blocos de largura, tres de altura.
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
            TileObjectData.newTile.Width = 2;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.Origin = new Point16(0, 2);
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16 };
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, 2, 0);
            TileObjectData.addTile(Type);

            DustType = DustID.WoodFurniture;
            HitSound = SoundID.Dig;

            RegisterItemDrop(ModContent.ItemType<ForestGodTotem>());
            AddMapEntry(new Color(72, 132, 55));
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            // Brilho fraco para parecer sagrado sem iluminar a caverna inteira.
            r = 0.12f;
            g = 0.30f;
            b = 0.08f;
        }
    }
}

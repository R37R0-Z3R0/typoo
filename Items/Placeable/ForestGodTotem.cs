using Pelolelo.Tiles.Furniture;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Placeable
{
    public class ForestGodTotem : ModItem
    {
        public override string Texture =>
            "Pelolelo/Assets/Items/Placeable/ForestGodTotem";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 36;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 8);
            Item.rare = ItemRarityID.Green;

            // Estes campos fazem o item funcionar como um bloco/movel colocavel.
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.createTile = ModContent.TileType<ForestGodTotemTile>();
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            // Receita simples para permitir testar a estacao sem depender da geracao de mundo.
            recipe.AddRecipeGroup("Pelolelo:AnyWood", 30);
            recipe.AddIngredient(ItemID.Acorn, 8);
            recipe.AddIngredient(ItemID.VineRope, 15);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

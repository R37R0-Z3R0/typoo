using Pelolelo.Tiles.Furniture;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Summons
{
    public class ForestGodOffering : ModItem
    {
        public override string Texture =>
            "Terraria/Images/Item_" + ItemID.LifeFruit;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = Item.CommonMaxStack;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 2);

            // Ainda nao consumimos o item porque o boss Deus das Florestas sera criado depois.
            Item.consumable = false;
        }

        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI)
            {
                Main.NewText("The Forest God is not ready to awaken yet.", 82, 180, 82);
            }

            return true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            // Receita pesada de Hardmode para deixar claro que este e um boss maior que o Grovewarden.
            recipe.AddIngredient(ItemID.Acorn, 50);
            recipe.AddRecipeGroup("Pelolelo:AnyWood", 99);
            recipe.AddRecipeGroup("Pelolelo:AnyCobaltPalladiumBar", 8);
            recipe.AddRecipeGroup("Pelolelo:AnyMythrilOrichalcumBar", 8);
            recipe.AddRecipeGroup("Pelolelo:AnyAdamantiteTitaniumBar", 8);
            recipe.AddIngredient(ItemID.SoulofFright, 10);
            recipe.AddTile(ModContent.TileType<ForestGodTotemTile>());
            recipe.Register();
        }
    }
}

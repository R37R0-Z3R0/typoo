using Pelolelo.Tiles.Furniture;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Lore
{
    public class ForestGodLoreFragment : LoreFragmentItem
    {
        // Escreva o titulo que deve aparecer no pergaminho aqui.
        protected override string LoreTitle => "";

        // Escreva o texto da lore aqui. Enquanto estiver vazio, a pagina abre em branco.
        protected override string LoreText => @"";

        public override string Texture =>
            "Terraria/Images/Item_" + ItemID.Book;

        public override void SetDefaults()
        {
            // Item de lore: por enquanto ele existe para contar historia e marcar progresso.
            Item.width = 20;
            Item.height = 20;
            SetReusableLoreDefaults();
            Item.value = Item.sellPrice(silver: 2);
            Item.rare = ItemRarityID.Green;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddRecipeGroup("Pelolelo:AnyWood", 10);
            recipe.AddTile(ModContent.TileType<ForestGodTotemTile>());
            recipe.Register();
        }
    }
}

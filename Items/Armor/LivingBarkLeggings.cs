using Pelolelo.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Armor
{
    [AutoloadEquip(EquipType.Legs)]
    public class LivingBarkLeggings : ModItem
    {
        public override string Texture =>
            "Pelolelo/Assets/Items/Armor/LivingBarkLeggings";

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.defense = 2;

            Item.value = Item.sellPrice(silver: 15);
            Item.rare = ItemRarityID.White;
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.05f;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient<LivingBark>(10);
            recipe.AddIngredient(ItemID.Acorn, 2);
            recipe.AddIngredient(ItemID.Gel, 2);
            recipe.AddIngredient(ItemID.VineRope, 4);

            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

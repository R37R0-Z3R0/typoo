using Pelolelo.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Armor
{
    [AutoloadEquip(EquipType.Body)]
    public class LivingBarkChestplate : ModItem
    {
        public override string Texture =>
            "Pelolelo/Assets/Items/Armor/LivingBarkChestplate";

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 20;
            Item.defense = 3;

            Item.value = Item.sellPrice(silver: 18);
            Item.rare = ItemRarityID.White;
        }

        public override void UpdateEquip(Player player)
        {
            // lifeRegen e somado continuamente pelo Terraria enquanto o item esta equipado.
            player.lifeRegen += 1;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient<LivingBark>(12);
            recipe.AddIngredient(ItemID.Wood, 6);
            recipe.AddIngredient(ItemID.Gel, 3);
            recipe.AddIngredient(ItemID.VineRope, 6);

            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

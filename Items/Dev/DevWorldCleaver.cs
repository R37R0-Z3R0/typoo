using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Dev
{
    public class DevWorldCleaver : ModItem
    {
        private const int DevDamage = 1_000_000_000;

        public override string Texture =>
            "Terraria/Images/Item_" + ItemID.Zenith;

        public override void SetDefaults()
        {
            // int.MaxValue existe, mas bonus de dano podem passar disso e causar overflow.
            // Um bilhao de dano ja mata praticamente qualquer coisa e ainda e mais seguro.
            Item.damage = DevDamage;
            Item.DamageType = DamageClass.Melee;

            Item.width = 96;
            Item.height = 96;
            Item.scale = 4f;

            Item.useTime = 1;
            Item.useAnimation = 1;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 20f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            Item.value = 0;
            Item.rare = ItemRarityID.Red;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            // Receita de teste: facil de fazer, mas claramente item de desenvolvimento.
            recipe.AddIngredient(ItemID.DirtBlock, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

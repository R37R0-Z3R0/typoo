using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Summon;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Summon
{
    // Chicote do oceano. Mais longo e mais lento; cada acerto deixa o alvo lento.
    public class BrineLash : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Summon/BrineLash";

        public override void SetDefaults()
        {
            Item.DefaultToWhip(ModContent.ProjectileType<BrineLashProj>(), 16, 2.5f, 8f);
            Item.width = 36;
            Item.height = 24;
            Item.value = Item.sellPrice(silver: 1);
            Item.rare = ItemRarityID.Green;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<BrineCore>(4);
            recipe.AddIngredient<LivingBark>(10);
            recipe.AddIngredient(ItemID.Coral, 10);
            recipe.AddIngredient(ItemID.Gel, 10);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

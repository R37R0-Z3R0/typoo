using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Summon;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Summon
{
    // Chicote da selva. Acertos envenenam e mandam os summons focarem o alvo.
    public class ThornWhip : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Summon/ThornWhip";

        public override void SetDefaults()
        {
            Item.DefaultToWhip(ModContent.ProjectileType<ThornWhipProj>(), 14, 2f, 9f);
            Item.width = 36;
            Item.height = 24;
            Item.value = Item.sellPrice(silver: 1);
            Item.rare = ItemRarityID.Green;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<ThornCore>(4);
            recipe.AddIngredient<LivingBark>(10);
            recipe.AddIngredient(ItemID.VineRope, 10);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

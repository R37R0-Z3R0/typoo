using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Magic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Magic
{
    // Livro do oceano. O orbe atravessa inimigos e deixa eles lentos.
    public class BrineTome : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Magic/BrineTome";

        public override void SetDefaults()
        {
            Item.damage = 24;
            Item.DamageType = DamageClass.Magic;
            Item.width = 26;
            Item.height = 26;
            Item.useTime = 30;
            Item.useAnimation = 32;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.mana = 12;
            Item.shoot = ModContent.ProjectileType<BrineOrbProj>();
            Item.shootSpeed = 7f;
            Item.knockBack = 5f;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.value = Item.sellPrice(silver: 1);
            Item.rare = ItemRarityID.Green;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<BrineCore>(3);
            recipe.AddIngredient(ItemID.Book, 1);
            recipe.AddIngredient(ItemID.Coral, 8);
            recipe.AddIngredient(ItemID.Gel, 10);
            recipe.AddTile(TileID.Bookcases);
            recipe.Register();
        }
    }
}

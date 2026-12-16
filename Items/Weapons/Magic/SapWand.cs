using Pelolelo.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Magic
{
    public class SapWand : ModItem
    {
        public override string Texture =>
            "Pelolelo/Assets/Items/Weapons/Magic/SapWand";

        public override void SetStaticDefaults()
        {
            // Faz o jogador segurar o item como cajado, nao como uma arma comum.
            Item.staff[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 10;
            Item.DamageType = DamageClass.Magic;

            Item.width = 32;
            Item.height = 32;

            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;

            Item.noMelee = true;
            Item.mana = 4;

            // Usa textura vanilla por enquanto, mas o projetil ja tem codigo proprio do Virelith.
            Item.shoot = ModContent.ProjectileType<global::Pelolelo.Projectiles.Magic.SapSeed>();
            Item.shootSpeed = 7f;

            Item.knockBack = 3f;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;

            Item.value = Item.sellPrice(silver: 20);
            Item.rare = ItemRarityID.White;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient<LivingBark>(12);
            recipe.AddIngredient(ItemID.Acorn, 3);
            recipe.AddIngredient(ItemID.Gel, 5);
            recipe.AddIngredient(ItemID.FallenStar, 1);

            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

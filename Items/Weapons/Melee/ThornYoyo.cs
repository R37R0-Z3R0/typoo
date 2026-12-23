using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Melee;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    // Ioio da selva. Envenena e marca o alvo para os summons atacarem primeiro.
    public class ThornYoyo : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Melee/ThornYoyo";

        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.WoodYoyo);

            Item.damage = 15;
            Item.DamageType = DamageClass.Melee;
            Item.width = 24;
            Item.height = 24;
            Item.shoot = ModContent.ProjectileType<ThornYoyoProj>();
            Item.shootSpeed = 9.5f;
            Item.knockBack = 3.5f;
            Item.value = Item.sellPrice(silver: 70);
            Item.rare = ItemRarityID.Green;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<ThornCore>(3);
            recipe.AddIngredient<LivingBark>(8);
            recipe.AddIngredient(ItemID.JungleSpores, 6);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

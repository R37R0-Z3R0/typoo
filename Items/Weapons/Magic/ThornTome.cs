using Microsoft.Xna.Framework;
using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Magic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Magic
{
    // Livro da selva. Solta tres espinhos por vez; cada um envenena.
    public class ThornTome : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Magic/ThornTome";

        public override void SetDefaults()
        {
            Item.damage = 11;
            Item.DamageType = DamageClass.Magic;
            Item.width = 26;
            Item.height = 26;
            Item.useTime = 32;
            Item.useAnimation = 34;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.mana = 12;
            Item.shoot = ModContent.ProjectileType<ThornSpikeProj>();
            Item.shootSpeed = 10f;
            Item.knockBack = 2f;
            Item.UseSound = SoundID.Item8;
            Item.autoReuse = true;
            Item.value = Item.sellPrice(silver: 1);
            Item.rare = ItemRarityID.Green;
        }

        public override bool Shoot(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            for (int i = -1; i <= 1; i++)
            {
                Projectile.NewProjectile(
                    source,
                    position,
                    velocity.RotatedBy(0.13f * i),
                    type,
                    damage,
                    knockback,
                    player.whoAmI);
            }

            return false;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<ThornCore>(3);
            recipe.AddIngredient(ItemID.Book, 1);
            recipe.AddIngredient<LivingBark>(10);
            recipe.AddTile(TileID.Bookcases);
            recipe.Register();
        }
    }
}

using Microsoft.Xna.Framework;
using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Ranged;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Ranged
{
    // Arma de bolhas do oceano. Dispara duas bolhas sem gastar municao.
    public class BrineBlaster : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Ranged/BrineBlaster";

        public override void SetDefaults()
        {
            Item.damage = 11;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 36;
            Item.height = 24;
            Item.useTime = 24;
            Item.useAnimation = 26;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<BrineShot>();
            Item.shootSpeed = 11f;
            Item.knockBack = 1.5f;
            Item.UseSound = SoundID.Item11;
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
            for (int i = -1; i <= 1; i += 2)
            {
                Vector2 shotVelocity = velocity.RotatedBy(0.09f * i) * Main.rand.NextFloat(0.94f, 1.06f);

                Projectile.NewProjectile(
                    source,
                    position,
                    shotVelocity,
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
            recipe.AddIngredient<BrineCore>(4);
            recipe.AddIngredient<LivingBark>(10);
            recipe.AddIngredient(ItemID.Coral, 10);
            recipe.AddIngredient(ItemID.Gel, 15);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

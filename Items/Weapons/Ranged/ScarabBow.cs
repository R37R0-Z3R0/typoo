using Microsoft.Xna.Framework;
using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Ranged;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Ranged
{
    // Arco do deserto. Dispara a flecha escolhida e as vezes solta uma pelota que quica.
    public class ScarabBow : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Ranged/ScarabBow";

        public override void SetDefaults()
        {
            Item.damage = 14;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 28;
            Item.height = 36;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 9.5f;
            Item.knockBack = 2.5f;
            Item.UseSound = SoundID.Item5;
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
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);

            if (Main.rand.NextFloat() < 0.35f)
            {
                Vector2 pelletVelocity = velocity.RotatedByRandom(0.12f) * 0.9f;

                Projectile.NewProjectile(
                    source,
                    position,
                    pelletVelocity,
                    ModContent.ProjectileType<SandPelletProj>(),
                    System.Math.Max(1, damage * 3 / 5),
                    knockback * 0.5f,
                    player.whoAmI);
            }

            return false;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<DuneCore>(3);
            recipe.AddIngredient<LivingBark>(10);
            recipe.AddIngredient(ItemID.AntlionMandible, 3);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

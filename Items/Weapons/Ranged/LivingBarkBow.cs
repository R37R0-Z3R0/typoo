using Microsoft.Xna.Framework;
using Pelolelo.Common.GlobalProjectiles;
using Pelolelo.Items.Materials;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Ranged
{
    public class LivingBarkBow : ModItem
    {
        public override string Texture =>
            "Pelolelo/Assets/Items/Weapons/Ranged/LivingBarkBow";

        public override void SetDefaults()
        {
            Item.damage = 9;
            Item.DamageType = DamageClass.Ranged;

            Item.width = 18;
            Item.height = 32;

            Item.useTime = 28;
            Item.useAnimation = 28;
            Item.useStyle = ItemUseStyleID.Shoot;

            // Arcos usam municao. ProjectileID.WoodenArrowFriendly e so o projetil padrao
            // quando a flecha usada nao troca o tipo automaticamente.
            Item.noMelee = true;
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 6.5f;

            Item.knockBack = 2f;
            Item.UseSound = SoundID.Item5;
            Item.autoReuse = false;

            Item.value = Item.sellPrice(silver: 16);
            Item.rare = ItemRarityID.White;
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
            // type e o projetil escolhido pela municao. Se voce usar Flaming Arrow,
            // por exemplo, type vira a flecha flamejante. Antes o arco ignorava isso
            // e sempre criava LivingBarkArrow, que parecia flecha de madeira.
            int projectileIndex = Projectile.NewProjectile(
                source,
                position,
                velocity,
                type,
                damage,
                knockback,
                player.whoAmI
            );

            if (projectileIndex >= 0 && projectileIndex < Main.maxProjectiles)
            {
                Projectile projectile = Main.projectile[projectileIndex];

                // Marcamos esta flecha como disparada pelo LivingBarkBow.
                // Assim ela mantem o tipo original da municao e ainda ganha o efeito vivo.
                projectile.GetGlobalProjectile<LivingBarkProjectileTracker>()
                    .FromLivingBarkWeapon = true;
            }

            // false impede o tModLoader de criar uma segunda flecha automaticamente.
            return false;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient<LivingBark>(10);
            recipe.AddIngredient(ItemID.Wood, 8);
            recipe.AddIngredient(ItemID.Gel, 2);
            recipe.AddIngredient(ItemID.VineRope, 5);

            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

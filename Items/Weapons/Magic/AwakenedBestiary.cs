using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Magic
{
    public class AwakenedBestiary : ModItem
    {
        public override string Texture =>
            "Pelolelo/Assets/Items/Weapons/Magic/AwakenedBestiary";

        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 32;

            Item.DamageType = DamageClass.Summon;

            Item.width = 44;
            Item.height = 44;

            Item.useTime = 35;
            Item.useAnimation = 35;

            Item.useStyle = ItemUseStyleID.Shoot;

            Item.noMelee = true;

            Item.knockBack = 3f;

            Item.value = Item.sellPrice(gold: 2);

            Item.rare = ItemRarityID.Orange;

            Item.UseSound = SoundID.Item20;

            Item.autoReuse = true;

            Item.mana = 15;

            Item.shoot =
                ModContent.ProjectileType<global::Pelolelo.Projectiles.InkSkeleton>();

            Item.shootSpeed = 0f;
        }

        public override bool CanUseItem(Player player)
        {
            int maxSummons = 2;

            int count = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile proj = Main.projectile[i];

                if (proj.active &&
                    proj.owner == player.whoAmI &&
                    proj.type ==
                    ModContent.ProjectileType<global::Pelolelo.Projectiles.InkSkeleton>())
                {
                    count++;
                }
            }

            return count < maxSummons;
        }

        public override bool Shoot(
            Player player,
            Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source,
            Microsoft.Xna.Framework.Vector2 position,
            Microsoft.Xna.Framework.Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            Projectile.NewProjectile(
                source,
                player.Center,
                Microsoft.Xna.Framework.Vector2.Zero,
                type,
                damage,
                knockback,
                player.whoAmI
            );

            return false;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            // livro anterior
            recipe.AddIngredient<BestiaryOfLivingInk>();

            // pos-Skeletron
            recipe.AddIngredient(ItemID.Bone, 40);
            recipe.AddIngredient(ItemID.Book, 5);
            recipe.AddIngredient(ItemID.BlackInk, 10);

            recipe.AddTile(TileID.Bookcases);

            recipe.Register();
        }
    }
}

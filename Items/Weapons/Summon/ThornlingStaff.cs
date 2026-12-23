using Microsoft.Xna.Framework;
using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Summon;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Summon
{
    // Cajado que chama um Thornling. Ele voa atras do inimigo mais perto e morde.
    public class ThornlingStaff : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Summon/ThornlingStaff";

        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 12;
            Item.DamageType = DamageClass.Summon;
            Item.width = 36;
            Item.height = 36;
            Item.useTime = 32;
            Item.useAnimation = 32;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.mana = 10;
            Item.shoot = ModContent.ProjectileType<ThornlingMinion>();
            Item.shootSpeed = 0f;
            Item.knockBack = 2f;
            Item.UseSound = SoundID.Item8;
            Item.autoReuse = true;
            Item.value = Item.sellPrice(silver: 1, gold: 1);
            Item.rare = ItemRarityID.Green;
        }

        public override bool CanUseItem(Player player)
        {
            int type = ModContent.ProjectileType<ThornlingMinion>();
            int count = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile proj = Main.projectile[i];

                if (proj.active && proj.owner == player.whoAmI && proj.type == type)
                {
                    count++;
                }
            }

            return count < System.Math.Max(1, player.maxMinions);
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
            Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, damage, knockback, player.whoAmI);
            return false;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<ThornCore>(4);
            recipe.AddIngredient<LivingBark>(10);
            recipe.AddIngredient(ItemID.JungleSpores, 6);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

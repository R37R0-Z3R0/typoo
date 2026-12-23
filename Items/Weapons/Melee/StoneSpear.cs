using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Melee;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    // Lanca de pedra. Alcance maior que o da espada e empurrao forte.
    public class StoneSpear : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Melee/StoneSpear";

        public override void SetDefaults()
        {
            Item.damage = 20;
            Item.DamageType = DamageClass.Melee;
            Item.width = 40;
            Item.height = 14;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<StoneSpearProj>();
            Item.shootSpeed = 1f;
            Item.knockBack = 7f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = false;
            Item.value = Item.sellPrice(silver: 80);
            Item.rare = ItemRarityID.Green;
        }

        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] == 0;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<StoneCore>(3);
            recipe.AddIngredient<LivingBark>(12);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

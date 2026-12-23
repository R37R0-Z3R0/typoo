using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Melee;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    // Bumerangue do deserto. Quica e volta para a mao; acertos as vezes deixam o inimigo lento.
    public class DuneBoomerang : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Melee/DuneBoomerang";

        public override void SetDefaults()
        {
            Item.damage = 18;
            Item.DamageType = DamageClass.Melee;
            Item.width = 28;
            Item.height = 28;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<DuneBoomerangProj>();
            Item.shootSpeed = 11f;
            Item.knockBack = 4.5f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = false;
            Item.value = Item.sellPrice(silver: 60);
            Item.rare = ItemRarityID.Green;
        }

        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] == 0;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<DuneCore>(3);
            recipe.AddIngredient<LivingBark>(8);
            recipe.AddIngredient(ItemID.SandBlock, 25);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

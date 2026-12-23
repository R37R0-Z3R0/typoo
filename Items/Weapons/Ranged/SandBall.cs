using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Ranged;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Ranged
{
    // Bola de areia arremessada. Consumivel, quica e serve de arma ranged barata.
    public class SandBall : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Ranged/SandBall";

        public override void SetDefaults()
        {
            Item.damage = 18;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 16;
            Item.height = 16;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.consumable = true;
            Item.maxStack = 999;
            Item.shoot = ModContent.ProjectileType<SandBallProj>();
            Item.shootSpeed = 10f;
            Item.knockBack = 3f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = false;
            Item.value = Item.sellPrice(copper: 10);
            Item.rare = ItemRarityID.White;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe(40);
            recipe.AddIngredient<DuneCore>(2);
            recipe.AddIngredient(ItemID.SandBlock, 30);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

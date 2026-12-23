using Pelolelo.Items.Materials;
using Pelolelo.Projectiles.Magic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Magic
{
    // Cajado do deserto. O raio de areia quica nos blocos e acerta um inimigo.
    public class DuneStaff : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Magic/DuneStaff";

        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 18;
            Item.DamageType = DamageClass.Magic;
            Item.width = 36;
            Item.height = 36;
            Item.useTime = 24;
            Item.useAnimation = 26;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.mana = 10;
            Item.shoot = ModContent.ProjectileType<SandBoltProj>();
            Item.shootSpeed = 9f;
            Item.knockBack = 3f;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.value = Item.sellPrice(silver: 1);
            Item.rare = ItemRarityID.Green;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<DuneCore>(4);
            recipe.AddIngredient<LivingBark>(10);
            recipe.AddIngredient(ItemID.FallenStar, 2);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

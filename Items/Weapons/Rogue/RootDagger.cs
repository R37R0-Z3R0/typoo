using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common;
using Pelolelo.Common.DamageClasses;
using Pelolelo.Items.Materials;

namespace Pelolelo.Items.Weapons.Rogue
{
    public class RootDagger : ModItem
    {
        public override string Texture =>
            "Pelolelo/Assets/Items/Weapons/Rogue/RootDagger";

        public override void SetDefaults()
        {
            // A Root Dagger usa a classe propria do Virelith.
            // Por isso ela fica na pasta Rogue, nao na pasta Melee.
            Item.damage = VirelithBalance.RootDaggerDamage;
            Item.DamageType = ModContent.GetInstance<VirelithRogueDamageClass>();

            Item.width = 24;
            Item.height = 24;

            // Shoot cria o projetil arremessado. noUseGraphic esconde o item na mao.
            // Como a mesma adaga volta para o jogador, ela nao pode ser spamada.
            Item.useTime = VirelithBalance.RootDaggerUseTime;
            Item.useAnimation = VirelithBalance.RootDaggerUseTime;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<global::Pelolelo.Projectiles.Rogue.RootDaggerProjectile>();
            Item.shootSpeed = VirelithBalance.RootDaggerShootSpeed;

            Item.knockBack = VirelithBalance.RootDaggerKnockBack;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = false;

            Item.value = Item.sellPrice(silver: 10);
            Item.rare = ItemRarityID.White;
        }

        public override bool CanUseItem(Player player)
        {
            // Existe uma adaga fisica voltando para o jogador. Enquanto ela esta fora,
            // nao deixamos criar outra copia, igual a ideia de um arremesso unico.
            return player.ownedProjectileCounts[Item.shoot] == 0;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient<LivingBark>(6);
            recipe.AddIngredient(ItemID.Wood, 4);

            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

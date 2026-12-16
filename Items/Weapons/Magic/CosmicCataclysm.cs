using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;

namespace Pelolelo.Items.Weapons.Magic
{
    public class CosmicCataclysm : ModItem
    {
        public override string Texture =>
            "Pelolelo/Assets/Items/Weapons/Magic/CosmicCataclysm";

        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 1850;
            Item.DamageType = DamageClass.Magic;

            Item.width = 60;
            Item.height = 60;

            Item.useTime = 14;
            Item.useAnimation = 14;

            Item.useStyle = ItemUseStyleID.Shoot;

            Item.noMelee = true;
            Item.autoReuse = true;

            Item.mana = 6;

            Item.knockBack = 6f;

            Item.UseSound = SoundID.Item92;

            Item.shoot =
                ModContent.ProjectileType<global::Pelolelo.Projectiles.CosmicBolt>();

            Item.shootSpeed = 18f;

            Item.value = Item.sellPrice(gold: 99);

            Item.rare = ItemRarityID.Red;
        
            Item.scale = 1.8f;
        }

        public override void PostUpdate()
        {
            // PostUpdate roda quando o item existe no mundo, por exemplo quando esta dropado no chao.
            // Aqui a gente cria uma luz roxa forte, parecida com o brilho chamativo da Fallen Star.
            Lighting.AddLight(Item.Center, 0.45f, 0.18f, 0.75f);

            // A cada poucos frames, criamos uma particula pequena para dar sensacao de energia cosmica.
            // NextBool(5) significa: em media, 1 vez a cada 5 ticks.
            if (Main.rand.NextBool(5))
            {
                Dust dust = Dust.NewDustDirect(
                    Item.position,
                    Item.width,
                    Item.height,
                    DustID.PurpleTorch,
                    0f,
                    -0.6f,
                    120,
                    default,
                    1.15f
                );

                // noGravity faz a particula flutuar em vez de cair como poeira comum.
                dust.noGravity = true;
            }

            // Segunda particula, mais amarela, para lembrar o brilho de estrela.
            if (Main.rand.NextBool(8))
            {
                Dust dust = Dust.NewDustDirect(
                    Item.position,
                    Item.width,
                    Item.height,
                    DustID.YellowTorch,
                    0f,
                    -0.4f,
                    150,
                    default,
                    0.9f
                );

                dust.noGravity = true;
            }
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
            // Guarda a posicao atual do mouse no mundo.
            Vector2 mousePos = Main.MouseWorld;

            // Cria o projetil acima do mouse para parecer que ele cai do ceu.
            Vector2 spawnPos = new Vector2(
                mousePos.X + Main.rand.Next(-120, 121),
                mousePos.Y - 600f
            );

            // Calcula a direcao do ponto de spawn ate o mouse.
            Vector2 direction = mousePos - spawnPos;
            direction.Normalize();
            direction *= Item.shootSpeed;

            // Cria o projetil manualmente com a direcao calculada acima.
            Projectile.NewProjectile(
                source,
                spawnPos,
                direction,
                type,
                damage,
                knockback,
                player.whoAmI
            );

            // Retornar false impede o tModLoader de criar outro projetil automatico.
            return false;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(ItemID.FallenStar, 100);
            recipe.AddIngredient(ItemID.ManaCrystal, 25);
            recipe.AddIngredient(ItemID.Amethyst, 50);
            recipe.AddIngredient(ItemID.Diamond, 50);
            recipe.AddIngredient(ItemID.LunarBar, 45);
            recipe.AddIngredient(ItemID.FragmentNebula, 30);

            recipe.AddTile(TileID.LunarCraftingStation);

            recipe.Register();
        }
    }
}

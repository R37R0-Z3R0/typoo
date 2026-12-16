using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    public class AmethystGoldenReaper: ModItem
    {
    
    public override string Texture =>
    "Pelolelo/Assets/Items/Weapons/Melee/AmethystGoldenReaper";
    
        public override void SetDefaults()
        {
            // Dano e tipo
            Item.damage = 20;
            Item.DamageType = DamageClass.Melee;

            // Tamanho do sprite / hitbox
            Item.width = 80;
            Item.height = 80;

            // Velocidade do ataque
            Item.useTime = 25;
            Item.useAnimation = 25;

            // Estilo de uso (espada balançando)
            Item.useStyle = ItemUseStyleID.Swing;

            // Força do empurrão
            Item.knockBack = 4.8f;

            // Porcentagem do crítico
            Item.crit = 1;

            // Som ao atacar
            Item.UseSound = SoundID.Item1;

            // Pode segurar o botão para atacar
            Item.autoReuse = false;

            // Valor de venda
            Item.value = Item.sellPrice(gold: 1, silver: 60);

            // Raridade (vermelha = endgame)
            Item.rare = ItemRarityID.Blue;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(ModContent.ItemType<GoldenReaper>());
            recipe.AddIngredient(ItemID.Amethyst, 8);

            // bigornas
            recipe.AddTile(TileID.Anvils);
            }
        }
    }

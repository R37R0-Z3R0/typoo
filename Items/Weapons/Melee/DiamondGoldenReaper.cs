using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    public class DiamondGoldenReaper: ModItem
    {
    
    public override string Texture =>
    "Pelolelo/Assets/Items/Weapons/Melee/DiamondGoldenReaper";
    
        public override void SetDefaults()
        {
            // Dano e tipo
            Item.damage = 25;
            Item.DamageType = DamageClass.Melee;

            // Tamanho do sprite / hitbox
            Item.width = 80;
            Item.height = 80;

            // Velocidade do ataque
            Item.useTime = 21;
            Item.useAnimation = 21;

            // Estilo de uso (espada balançando)
            Item.useStyle = ItemUseStyleID.Swing;

            // Força do empurrão
            Item.knockBack = 5.9f;

            // Porcentagem do crítico
            Item.crit = 6;

            // Som ao atacar
            Item.UseSound = SoundID.Item1;

            // Pode segurar o botão para atacar
            Item.autoReuse = true;

            // Valor de venda
            Item.value = Item.sellPrice(gold: 3, silver: 35);

            // Raridade (vermelha = endgame)
            Item.rare = ItemRarityID.Orange;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(ModContent.ItemType<GoldenReaper>());
            recipe.AddIngredient(ItemID.Diamond, 8);

            // bigornas
            recipe.AddTile(TileID.Anvils);
            }
        }
    }

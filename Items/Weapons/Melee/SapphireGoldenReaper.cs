using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    public class SapphireGoldenReaper: ModItem
    {
    
    public override string Texture =>
    "Pelolelo/Assets/Items/Weapons/Melee/SapphireGoldenReaper";
    
        public override void SetDefaults()
        {
            // Dano e tipo
            Item.damage = 22;
            Item.DamageType = DamageClass.Melee;

            // Tamanho do sprite / hitbox
            Item.width = 80;
            Item.height = 80;

            // Velocidade do ataque
            Item.useTime = 24;
            Item.useAnimation = 24;

            // Estilo de uso (espada balançando)
            Item.useStyle = ItemUseStyleID.Swing;

            // Força do empurrão
            Item.knockBack = 5.2f;

            // Porcentagem do crítico
            Item.crit = 3;

            // Som ao atacar
            Item.UseSound = SoundID.Item1;

            // Pode segurar o botão para atacar
            Item.autoReuse = true;

            // Valor de venda
            Item.value = Item.sellPrice(gold: 2, silver: 30);

            // Raridade (vermelha = endgame)
            Item.rare = ItemRarityID.Green;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(ModContent.ItemType<GoldenReaper>());
            recipe.AddIngredient(ItemID.Sapphire, 8);

            // bigornas
            recipe.AddTile(TileID.Anvils);
            }
        }
    }

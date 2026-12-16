using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    public class EmeraldGoldenReaper: ModItem
    {
    
    public override string Texture =>
    "Pelolelo/Assets/Items/Weapons/Melee/EmeraldGoldenReaper";
    
        public override void SetDefaults()
        {
            // Dano e tipo
            Item.damage = 23;
            Item.DamageType = DamageClass.Melee;

            // Tamanho do sprite / hitbox
            Item.width = 80;
            Item.height = 80;

            // Velocidade do ataque
            Item.useTime = 23;
            Item.useAnimation = 23;

            // Estilo de uso (espada balançando)
            Item.useStyle = ItemUseStyleID.Swing;

            // Força do empurrão
            Item.knockBack = 5.4f;

            // Porcentagem do crítico
            Item.crit = 4;

            // Som ao atacar
            Item.UseSound = SoundID.Item1;

            // Pode segurar o botão para atacar
            Item.autoReuse = true;

            // Valor de venda
            Item.value = Item.sellPrice(gold: 2, silver: 60);

            // Raridade (vermelha = endgame)
            Item.rare = ItemRarityID.Green;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(ModContent.ItemType<GoldenReaper>());
            recipe.AddIngredient(ItemID.Emerald, 8);

            // bigornas
            recipe.AddTile(TileID.Anvils);
            }
        }
    }

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    public class AmethystPlatinumSickle : ModItem
    {
    
    public override string Texture =>
    "Pelolelo/Assets/Items/Weapons/Melee/AmethystPlatinumSickle";
    
         public override void SetDefaults()
        {
            // Dano e tipo
            Item.damage = 19;
            Item.DamageType = DamageClass.Melee;

            // Tamanho do sprite / hitbox
            Item.width = 80;
            Item.height = 80;

            // Velocidade do ataque
            Item.useTime = 22;
            Item.useAnimation = 22;

            // Estilo de uso (espada balançando)
            Item.useStyle = ItemUseStyleID.Swing;

            // Força do empurrão
            Item.knockBack = 5.1f;

            // Porcentagem do crítico
            Item.crit = 2;

            // Som ao atacar
            Item.UseSound = SoundID.Item1;

            // Pode segurar o botão para atacar
            Item.autoReuse = false;

            // Valor de venda
            Item.value = Item.sellPrice(gold: 2, silver: 10);

            // Raridade (vermelha = endgame)
            Item.rare = ItemRarityID.Green;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

             recipe.AddIngredient(ModContent.ItemType<PlatinumSickle>());
             recipe.AddIngredient(ItemID.Amethyst, 8);

            // Altar dos biomas malignos
            recipe.AddTile(TileID.Anvils);

            recipe.Register();
        }
    }
}

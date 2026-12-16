using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    public class WoodSickle : ModItem
    {

    public override string Texture =>
    "Pelolelo/Assets/Items/Weapons/Melee/WoodSickle";
    
        public override void SetDefaults()
        {
            // Dano e tipo
            Item.damage = 8;
            Item.DamageType = DamageClass.Melee;

            // Tamanho do sprite / hitbox
            Item.width = 40;
            Item.height = 40;

            // Velocidade do ataque
            Item.useTime = 29;
            Item.useAnimation = 25;

            // Estilo de uso (espada balançando)
            Item.useStyle = ItemUseStyleID.Swing;

            // Força do empurrão
            Item.knockBack = 6f;

            // Som ao atacar
            Item.UseSound = SoundID.Item1;

            // Pode segurar o botão para atacar
            Item.autoReuse = false;

            // Valor de venda
            Item.value = Item.sellPrice(copper: 50);

            // Raridade (vermelha = endgame)
            Item.rare = ItemRarityID.White;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(ItemID.Wood, 20 );

            // coisa de fazer o item
            recipe.AddTile(TileID.WorkBenches);

            recipe.Register();
        }
    }
}

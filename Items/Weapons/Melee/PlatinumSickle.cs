using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    public class PlatinumSickle : ModItem
    {
    
    public override string Texture =>
    "Pelolelo/Assets/Items/Weapons/Melee/PlatinumSickle";
    
        public override void SetDefaults()
        {
            // Dano e tipo
            Item.damage = 17;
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
            Item.knockBack = 4.8f;

            // Porcentagem do crítico
            Item.crit = 0;

            // Som ao atacar
            Item.UseSound = SoundID.Item1;

            // Pode segurar o botão para atacar
            Item.autoReuse = false;

            // Valor de venda
            Item.value = Item.sellPrice(gold: 1, silver: 50);

            // Raridade (vermelha = endgame)
            Item.rare = ItemRarityID.Blue;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(ItemID.PlatinumBar, 10);

            // Altar dos biomas malignos
            recipe.AddTile(TileID.Anvils);

            recipe.Register();
        }
    }
}

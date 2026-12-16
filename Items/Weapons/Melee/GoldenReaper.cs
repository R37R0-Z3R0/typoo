using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    public class GoldenReaper: ModItem
    {
    
    public override string Texture =>
    "Pelolelo/Assets/Items/Weapons/Melee/GoldenReaper";
    
        public override void SetDefaults()
        {
            // Dano e tipo
            Item.damage = 18;
            Item.DamageType = DamageClass.Melee;

            // Tamanho do sprite / hitbox
            Item.width = 80;
            Item.height = 80;

            // Velocidade do ataque
            Item.useTime = 26;
            Item.useAnimation = 26;

            // Estilo de uso (espada balançando)
            Item.useStyle = ItemUseStyleID.Swing;

            // Força do empurrão
            Item.knockBack = 4.5f;

            // Porcentagem do crítico
            Item.crit = -1;

            // Som ao atacar
            Item.UseSound = SoundID.Item1;

            // Pode segurar o botão para atacar
            Item.autoReuse = false;

            // Valor de venda
            Item.value = Item.sellPrice(gold: 1);

            // Raridade (vermelha = endgame)
            Item.rare = ItemRarityID.White;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(ItemID.GoldBar, 10);

            // Bigornas
            recipe.AddTile(TileID.Anvils);

            recipe.Register();
        }
    }
}

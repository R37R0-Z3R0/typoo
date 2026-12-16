using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    public class SapphirePlatinumSickle : ModItem
    {
    
    public override string Texture =>
    "Pelolelo/Assets/Items/Weapons/Melee/SapphirePlatinumSickle";
    
        public override void SetDefaults()
        {
            // Dano e tipo
            Item.damage = 21;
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
            Item.knockBack = 5.5f;

            // Porcentagem do crítico
            Item.crit = 4;

            // Som ao atacar
            Item.UseSound = SoundID.Item1;

            // Pode segurar o botão para atacar
            Item.autoReuse = true;

            // Valor de venda
            Item.value = Item.sellPrice(gold: 2, silver: 30);

            // Raridade (vermelha = endgame)
            Item.rare = ItemRarityID.Orange;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(ModContent.ItemType<PlatinumSickle>());
            recipe.AddIngredient(ItemID.Sapphire, 8);

            // Altar dos biomas malignos
            recipe.AddTile(TileID.Anvils);

            recipe.Register();
        }
    }
}

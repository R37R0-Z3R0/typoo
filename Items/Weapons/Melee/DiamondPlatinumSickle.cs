using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    public class DiamondPlatinumSickle : ModItem
    {
    
    public override string Texture =>
    "Pelolelo/Assets/Items/Weapons/Melee/DiamondPlatinumSickle";
    
        public override void SetDefaults()
        {
            // Dano e tipo
            Item.damage = 24;
            Item.DamageType = DamageClass.Melee;

            // Tamanho do sprite / hitbox
            Item.width = 80;
            Item.height = 80;

            // Velocidade do ataque
            Item.useTime = 19;
            Item.useAnimation = 19;

            // Estilo de uso (espada balançando)
            Item.useStyle = ItemUseStyleID.Swing;

            // Força do empurrão
            Item.knockBack = 6.1f;

            // Porcentagem do crítico
            Item.crit = 7;

            // Som ao atacar
            Item.UseSound = SoundID.Item1;

            // Pode segurar o botão para atacar
            Item.autoReuse = true;

            // Valor de venda
            Item.value = Item.sellPrice(gold: 2, silver: 80);

            // Raridade (vermelha = endgame)
            Item.rare = ItemRarityID.LightRed;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

             recipe.AddIngredient(ModContent.ItemType<PlatinumSickle>());
            recipe.AddIngredient(ItemID.Diamond, 10);

            // Altar dos biomas malignos
            recipe.AddTile(TileID.Anvils);

            recipe.Register();
        }
    }
}

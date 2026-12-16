using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Lore
{
    public class ForgottenRootTablet : LoreFragmentItem
    {
        // Escreva o titulo que deve aparecer no pergaminho aqui.
        protected override string LoreTitle => "";

        // Escreva o texto da lore aqui. Enquanto estiver vazio, a pagina abre em branco.
        protected override string LoreText => @"";

        public override string Texture =>
            "Terraria/Images/Item_" + ItemID.ClayBlock;

        public override void SetDefaults()
        {
            // Este item ainda nao e material de craft.
            // A funcao dele e ensinar lore e marcar que o jogador achou um santuario antigo.
            Item.width = 20;
            Item.height = 20;
            SetReusableLoreDefaults();
            Item.value = Item.sellPrice(silver: 1);
            Item.rare = ItemRarityID.Blue;
        }
    }
}

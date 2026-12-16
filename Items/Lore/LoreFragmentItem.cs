using Pelolelo.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Lore
{
    public abstract class LoreFragmentItem : ModItem
    {
        // Escreva o titulo da pagina de lore aqui nas classes filhas.
        protected virtual string LoreTitle => "";

        // Escreva o texto da lore aqui nas classes filhas.
        // Enquanto ficar vazio, o pergaminho abre em branco.
        protected virtual string LoreText => "";

        protected void SetReusableLoreDefaults()
        {
            // O item vira uma pagina reutilizavel: clique esquerdo usa, mas nao consome.
            Item.maxStack = 1;
            Item.consumable = false;
            Item.noMelee = true;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useAnimation = 20;
            Item.useTime = 20;
        }

        public override bool? UseItem(Player player)
        {
            LorePageSystem.Open(LoreTitle, LoreText);
            return true;
        }
    }
}

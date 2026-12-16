using Terraria;
using Terraria.ID;

namespace Pelolelo.Items.Lore
{
    public class RootSealFragment : LoreFragmentItem
    {
        protected override string LoreTitle => "The First Seal Weakens";

        protected override string LoreText => @"
The Grovewarden was not the forest god.

It was a lock given bark, claws, and hunger.

When it fell, the roots did not die. They listened.

Something deeper under the Living Grove has learned your name. The first seal is damaged, but not broken. Vyr-Ath still sleeps below older roots, and every step you take teaches the forest how to follow.

If stone begins to hum beneath the dirt, do not mistake it for safety. Other seals are answering.";

        public override string Texture =>
            "Terraria/Images/Item_" + ItemID.Book;

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            SetReusableLoreDefaults();
            Item.value = Item.sellPrice(silver: 4);
            Item.rare = ItemRarityID.Orange;
        }
    }
}

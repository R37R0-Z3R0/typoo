using Pelolelo.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Dev
{
    public class DevSpawnBanRemote : ModItem
    {
        public override string Texture =>
            "Terraria/Images/Item_" + ItemID.LifeformAnalyzer;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;

            Item.useTime = 12;
            Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.UseSound = SoundID.MenuOpen;

            Item.value = 0;
            Item.rare = ItemRarityID.Red;
        }

        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI && Main.netMode != NetmodeID.Server)
            {
                ModContent.GetInstance<DevNPCBanSystem>().ToggleInterface();
            }

            return true;
        }
    }
}

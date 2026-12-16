using Microsoft.Xna.Framework;
using Pelolelo.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Dev
{
    public class DevLivingGroveDomeRemote : ModItem
    {
        public override string Texture =>
            "Terraria/Images/Item_" + ItemID.LivingWoodWand;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;

            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.UseSound = SoundID.Item4;

            Item.value = 0;
            Item.rare = ItemRarityID.Red;
        }

        public override bool? UseItem(Player player)
        {
            // No multiplayer o servidor cuida da construcao e manda os tiles para todos.
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return true;
            }

            int centerX = (int)(player.Center.X / 16f) + player.direction * 12;
            int floorY = (int)(player.Bottom.Y / 16f);

            if (UndergroundLivingGroveDomeSystem.TrySummonDomeAt(centerX, floorY, out Point placedAt))
            {
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendTileSquare(
                        -1,
                        placedAt.X - 77,
                        placedAt.Y - 77,
                        155,
                        92
                    );
                }

                if (Main.netMode != NetmodeID.Server)
                {
                    Main.NewText("Living Grove Dome summoned.", 120, 220, 120);
                }
            }
            else if (Main.netMode != NetmodeID.Server)
            {
                Main.NewText("Could not summon the Living Grove Dome here.", 220, 120, 120);
            }

            return true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            // Receita de teste: facilita pegar o item sem depender de Cheat Sheet.
            recipe.AddIngredient(ItemID.DirtBlock, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

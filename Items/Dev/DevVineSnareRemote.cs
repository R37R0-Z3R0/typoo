using Microsoft.Xna.Framework;
using Pelolelo.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Dev
{
    public class DevVineSnareRemote : ModItem
    {
        private const int DevSnareDuration = 300;

        public override string Texture =>
            "Terraria/Images/Item_" + ItemID.VineRope;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;

            Item.useTime = 15;
            Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.UseSound = SoundID.Item4;

            Item.value = 0;
            Item.rare = ItemRarityID.Red;
        }

        public override bool? UseItem(Player player)
        {
            Rectangle screenArea = new Rectangle(
                (int)Main.screenPosition.X,
                (int)Main.screenPosition.Y,
                Main.screenWidth,
                Main.screenHeight
            );

            int snaredTargets = 0;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC target = Main.npc[i];

                if (!target.active || target.friendly || target.dontTakeDamage)
                {
                    continue;
                }

                if (!target.Hitbox.Intersects(screenArea))
                {
                    continue;
                }

                LivingBarkCombatHelper.CreateVineSnare(player, target, DevSnareDuration, 0);
                snaredTargets++;
            }

            if (Main.netMode != NetmodeID.Server)
            {
                Main.NewText($"Dev Vine Snare applied to {snaredTargets} NPC(s) on screen.");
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

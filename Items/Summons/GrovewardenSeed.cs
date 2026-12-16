using Pelolelo.NPCs.Bosses;
using Pelolelo.Tiles.Furniture;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Summons
{
    public class GrovewardenSeed : ModItem
    {
        public override string Texture =>
            "Terraria/Images/Item_" + ItemID.Acorn;

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 5);
        }

        public override bool CanUseItem(Player player)
        {
            return IsSurfaceForest(player) && !NPC.AnyNPCs(ModContent.NPCType<Grovewarden>());
        }

        public override bool? UseItem(Player player)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<Grovewarden>());
            }
            else
            {
                NetMessage.SendData(
                    MessageID.SpawnBossUseLicenseStartEvent,
                    number: player.whoAmI,
                    number2: ModContent.NPCType<Grovewarden>()
                );
            }

            return true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            // A receita usa ingredientes de floresta para ensinar o jogador:
            // este e um boss da natureza viva, nao uma invocacao aleatoria.
            recipe.AddIngredient(ItemID.Acorn, 3);
            recipe.AddRecipeGroup("Pelolelo:AnyWood", 20);
            recipe.AddRecipeGroup("Pelolelo:ForestCritter", 5);
            recipe.AddTile(ModContent.TileType<ForestGodTotemTile>());
            recipe.Register();
        }

        private static bool IsSurfaceForest(Player player)
        {
            return player.ZoneOverworldHeight &&
                !player.ZoneDesert &&
                !player.ZoneSnow &&
                !player.ZoneJungle &&
                !player.ZoneCorrupt &&
                !player.ZoneCrimson &&
                !player.ZoneHallow &&
                !player.ZoneDungeon;
        }
    }
}

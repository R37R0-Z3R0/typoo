using Pelolelo.Items.Materials;
using Pelolelo.NPCs.Bosses;
using Pelolelo.Tiles.Furniture;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Summons
{
    // Selos que invocam os Wardens. Sprites provisorios: itens vanilla.
    // Cada selo so funciona no bioma do Warden e some ao usar.

    public class DuneSeal : ModItem
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.AntlionMandible;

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
            Item.value = Item.sellPrice(silver: 20);
        }

        public override bool CanUseItem(Player player)
        {
            return player.ZoneDesert
                && player.ZoneOverworldHeight
                && !NPC.AnyNPCs(ModContent.NPCType<Dunewarden>());
        }

        public override bool? UseItem(Player player)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<Dunewarden>());
            }
            else
            {
                NetMessage.SendData(
                    MessageID.SpawnBossUseLicenseStartEvent,
                    number: player.whoAmI,
                    number2: ModContent.NPCType<Dunewarden>()
                );
            }

            return true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.AntlionMandible, 3);
            recipe.AddIngredient(ModContent.ItemType<LivingBark>(), 4);
            recipe.AddTile(ModContent.TileType<ForestGodTotemTile>());
            recipe.Register();
        }
    }

    public class TideSeal : ModItem
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Seashell;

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
            Item.value = Item.sellPrice(silver: 20);
        }

        public override bool CanUseItem(Player player)
        {
            return player.ZoneBeach
                && !NPC.AnyNPCs(ModContent.NPCType<Tidewarden>());
        }

        public override bool? UseItem(Player player)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<Tidewarden>());
            }
            else
            {
                NetMessage.SendData(
                    MessageID.SpawnBossUseLicenseStartEvent,
                    number: player.whoAmI,
                    number2: ModContent.NPCType<Tidewarden>()
                );
            }

            return true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Seashell, 3);
            recipe.AddIngredient(ModContent.ItemType<LivingBark>(), 4);
            recipe.AddTile(ModContent.TileType<ForestGodTotemTile>());
            recipe.Register();
        }
    }

    public class ThornSeal : ModItem
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.JungleSpores;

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
            Item.value = Item.sellPrice(silver: 20);
        }

        public override bool CanUseItem(Player player)
        {
            return player.ZoneJungle
                && !NPC.AnyNPCs(ModContent.NPCType<Thornwarden>());
        }

        public override bool? UseItem(Player player)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<Thornwarden>());
            }
            else
            {
                NetMessage.SendData(
                    MessageID.SpawnBossUseLicenseStartEvent,
                    number: player.whoAmI,
                    number2: ModContent.NPCType<Thornwarden>()
                );
            }

            return true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.JungleSpores, 3);
            recipe.AddIngredient(ModContent.ItemType<LivingBark>(), 4);
            recipe.AddTile(ModContent.TileType<ForestGodTotemTile>());
            recipe.Register();
        }
    }

    public class FrostSeal : ModItem
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Snowball;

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
            Item.value = Item.sellPrice(silver: 20);
        }

        public override bool CanUseItem(Player player)
        {
            return player.ZoneSnow
                && !NPC.AnyNPCs(ModContent.NPCType<Frostwarden>());
        }

        public override bool? UseItem(Player player)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<Frostwarden>());
            }
            else
            {
                NetMessage.SendData(
                    MessageID.SpawnBossUseLicenseStartEvent,
                    number: player.whoAmI,
                    number2: ModContent.NPCType<Frostwarden>()
                );
            }

            return true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Snowball, 10);
            recipe.AddIngredient(ModContent.ItemType<LivingBark>(), 5);
            recipe.AddTile(ModContent.TileType<ForestGodTotemTile>());
            recipe.Register();
        }
    }

    public class StoneSeal : ModItem
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.StoneBlock;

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
            Item.value = Item.sellPrice(silver: 20);
        }

        public override bool CanUseItem(Player player)
        {
            return (player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight)
                && !NPC.AnyNPCs(ModContent.NPCType<Stonewarden>());
        }

        public override bool? UseItem(Player player)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<Stonewarden>());
            }
            else
            {
                NetMessage.SendData(
                    MessageID.SpawnBossUseLicenseStartEvent,
                    number: player.whoAmI,
                    number2: ModContent.NPCType<Stonewarden>()
                );
            }

            return true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.StoneBlock, 10);
            recipe.AddIngredient(ModContent.ItemType<LivingBark>(), 5);
            recipe.AddTile(ModContent.TileType<ForestGodTotemTile>());
            recipe.Register();
        }
    }
}

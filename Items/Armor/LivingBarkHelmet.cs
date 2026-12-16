using Pelolelo.Items.Materials;
using Pelolelo.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Armor
{
    [AutoloadEquip(EquipType.Head)]
    public class LivingBarkHelmet : ModItem
    {
        public override string Texture =>
            "Pelolelo/Assets/Items/Armor/LivingBarkHelmet";

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.defense = 2;

            Item.value = Item.sellPrice(silver: 12);
            Item.rare = ItemRarityID.White;
        }

        public override void UpdateEquip(Player player)
        {
            // Versao simples do bonus de natureza: aumenta todo dano em 4%.
            player.GetDamage(DamageClass.Generic) += 0.04f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<LivingBarkChestplate>() &&
                legs.type == ModContent.ItemType<LivingBarkLeggings>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Living Growth: every 4 Living Bark hits grows damaging roots on the target";
            player.GetModPlayer<LivingBarkPlayer>().HasLivingBarkSet = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient<LivingBark>(8);
            recipe.AddIngredient(ItemID.Acorn, 2);
            recipe.AddIngredient(ItemID.VineRope, 3);

            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

using Pelolelo.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    // Espada do gelo. Cada golpe queima com geada e as vezes deixa o inimigo lento.
    public class FrostbiteSaber : ModItem
    {
        public override string Texture => "Pelolelo/Assets/Items/Weapons/Melee/FrostbiteSaber";

        public override void SetDefaults()
        {
            Item.damage = 26;
            Item.DamageType = DamageClass.Melee;
            Item.width = 40;
            Item.height = 40;
            Item.useTime = 26;
            Item.useAnimation = 26;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.scale = 1.1f;
            Item.value = Item.sellPrice(silver: 1, gold: 1);
            Item.rare = ItemRarityID.Green;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Frostburn, 180);

            if (Main.rand.NextBool(4))
            {
                target.AddBuff(BuffID.Slow, 120);
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<FrostCore>(3);
            recipe.AddIngredient<LivingBark>(12);
            recipe.AddIngredient(ItemID.IceBlock, 25);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}

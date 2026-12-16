using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.Players;

namespace Pelolelo.Items.Weapons.Magic
{
    public class BestiaryOfLivingInk : ModItem
    {
        public override string Texture =>
            "Pelolelo/Assets/Items/Weapons/Magic/BestiaryOfLivingInk";

        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 16;

            Item.DamageType = DamageClass.Summon;

            Item.width = 40;
            Item.height = 40;

            Item.useTime = 30;
            Item.useAnimation = 30;

            Item.useStyle = ItemUseStyleID.Shoot;

            Item.noMelee = true;

            Item.knockBack = 2f;

            Item.value = Item.sellPrice(silver: 80);

            Item.rare = ItemRarityID.Green;

            Item.UseSound = SoundID.Item8;

            Item.autoReuse = true;

            Item.mana = 10;

            Item.shoot =
                ModContent.ProjectileType<global::Pelolelo.Projectiles.InkZombie>();

            Item.shootSpeed = 0f;
        }

        public override bool CanUseItem(Player player)
        {
            // O limite cresce quando o Bestiary amadurece. Esse tipo de regra deixa
            // o item acompanhar o jogador sem precisar criar varias versoes repetidas.
            int maxSummons =
                player.GetModPlayer<LivingInkBestiaryPlayer>()
                    .GetLivingInkBestiaryMaxMinions();

            int count = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile proj = Main.projectile[i];

                if (proj.active &&
                    proj.owner == player.whoAmI &&
                    proj.type ==
                    ModContent.ProjectileType<global::Pelolelo.Projectiles.InkZombie>())
                {
                    count++;
                }
            }

            return count < maxSummons;
        }

        public override bool Shoot(
            Player player,
            Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source,
            Microsoft.Xna.Framework.Vector2 position,
            Microsoft.Xna.Framework.Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            int level =
                player.GetModPlayer<LivingInkBestiaryPlayer>()
                    .GetLivingInkBestiaryLevel();

            // Cada nivel soma um pouco de dano ao summon criado. O projetil recebe esse
            // valor no nascimento, entao os zombies antigos nao mudam ate serem recriados.
            int scaledDamage = damage + (level - 1) * 3;

            Projectile.NewProjectile(
                source,
                player.Center,
                Microsoft.Xna.Framework.Vector2.Zero,
                type,
                scaledDamage,
                knockback,
                player.whoAmI
            );

            return false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            LivingInkBestiaryPlayer bestiaryPlayer =
                Main.LocalPlayer.GetModPlayer<LivingInkBestiaryPlayer>();

            int level = bestiaryPlayer.GetLivingInkBestiaryLevel();
            int minutes = bestiaryPlayer.LivingInkStudySeconds / 60;

            tooltips.Add(new TooltipLine(
                Mod,
                "LivingInkLevel",
                $"Living Ink level: {level}"
            ));

            tooltips.Add(new TooltipLine(
                Mod,
                "LivingInkStudy",
                $"Study time: {minutes} min"
            ));
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(ItemID.Book, 1);
            recipe.AddIngredient(ItemID.BlackInk, 5);
            recipe.AddIngredient(ItemID.RottenChunk, 10);

            recipe.AddTile(TileID.Bookcases);

            recipe.Register();
        }
    }
}

using Microsoft.Xna.Framework;
using Pelolelo.Items.Materials;
using Pelolelo.Systems;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    public class LivingBarkBlade : ModItem
    {
        public override string Texture =>
            "Pelolelo/Assets/Items/Weapons/Melee/LivingBarkBlade";

        public override void SetDefaults()
        {
            Item.damage = 12;
            Item.DamageType = DamageClass.Melee;

            Item.width = 36;
            Item.height = 36;

            // A espada continua sendo uma espada simples de inicio de jogo.
            // O cooldown maior evita que o ataque normal e a folha somem dano rapido demais.
            Item.useTime = 34;
            Item.useAnimation = 34;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noUseGraphic = false;
            Item.noMelee = false;

            // A folha e um bonus da arma, nao a fonte principal de dano.
            // Por isso ela tem chance de sair em vez de aparecer em todo golpe.
            Item.shoot = ModContent.ProjectileType<global::Pelolelo.Projectiles.Melee.LivingLeaf>();
            Item.shootSpeed = 7.5f;

            Item.knockBack = 5.5f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = false;

            Item.value = Item.sellPrice(silver: 18);
            Item.rare = ItemRarityID.White;
        }

        public override bool Shoot(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            // 45% dos ataques soltam a folha. Isso mantem a identidade da arma,
            // mas impede que ela vire uma metralhadora de projeteis.
            if (Main.rand.NextFloat() >= 0.45f)
            {
                return false;
            }

            Vector2 direction = Main.MouseWorld - player.MountedCenter;

            if (direction.LengthSquared() < 0.001f)
            {
                direction = new Vector2(player.direction, 0f);
            }

            direction.Normalize();

            Projectile.NewProjectile(
                source,
                player.MountedCenter + direction * 20f,
                direction * Item.shootSpeed,
                type,
                damage / 2,
                knockback * 0.35f,
                player.whoAmI
            );

            return false;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            LivingBarkCombatHelper.MarkTarget(player, target);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient<LivingBark>(10);
            recipe.AddIngredient(ItemID.Wood, 6);

            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}

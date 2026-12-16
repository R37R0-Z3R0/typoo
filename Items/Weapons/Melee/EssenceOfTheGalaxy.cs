using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Items.Weapons.Melee
{
    public class EssenceOfTheGalaxy : ModItem
    {
        private const float GalaxyCleaveRadius = 420f;
        private bool resolvingGalaxyCleave;

        public override string Texture =>
            "Pelolelo/Assets/Items/Weapons/Melee/EssenceOfTheGalaxy";
    
        public override void SetDefaults()
        {
            // Dano e tipo de dano da arma.
            Item.damage = 11987;
            Item.DamageType = DamageClass.Melee;

            // Tamanho usado pela hitbox do item.
            Item.width = 90;
            Item.height = 130;

            // useTime e useAnimation controlam a velocidade do ataque.
            Item.useTime = 25;
            Item.useAnimation = 25;

            // Swing faz a arma balancar como espada/foice.
            Item.useStyle = ItemUseStyleID.Swing;

            Item.knockBack = 16f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            Item.value = Item.sellPrice(platinum: 99);
            Item.rare = ItemRarityID.Expert;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (resolvingGalaxyCleave)
            {
                return;
            }

            resolvingGalaxyCleave = true;

            try
            {
                HitAllEnemiesInReach(player, target, hit);
                CreateGalaxyCleaveVisual(player);
            }
            finally
            {
                resolvingGalaxyCleave = false;
            }
        }

        private static void HitAllEnemiesInReach(Player player, NPC originalTarget, NPC.HitInfo originalHit)
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                // Ignora o alvo que ja levou o golpe normal da espada.
                if (npc.whoAmI == originalTarget.whoAmI)
                {
                    continue;
                }

                if (!CanGalaxyCleaveHit(player, npc))
                {
                    continue;
                }

                int hitDirection = npc.Center.X >= player.Center.X ? 1 : -1;

                // ApplyDamageToNPC aplica dano e sincroniza no multiplayer.
                // Usamos o mesmo dano do golpe original para o ataque realmente atingir todos no alcance.
                player.ApplyDamageToNPC(
                    npc,
                    originalHit.Damage,
                    originalHit.Knockback * 0.65f,
                    hitDirection,
                    originalHit.Crit,
                    DamageClass.Melee,
                    false
                );
            }
        }

        private static bool CanGalaxyCleaveHit(Player player, NPC npc)
        {
            if (!npc.CanBeChasedBy())
            {
                return false;
            }

            return Vector2.Distance(player.Center, npc.Center) <= GalaxyCleaveRadius;
        }

        private static void CreateGalaxyCleaveVisual(Player player)
        {
            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }

            for (int i = 0; i < 42; i++)
            {
                float angle = (float)(Main.rand.NextDouble() * System.Math.PI * 2.0);
                Vector2 offset = new Vector2((float)System.Math.Cos(angle), (float)System.Math.Sin(angle)) * GalaxyCleaveRadius;

                Dust dust = Dust.NewDustDirect(
                    player.Center + offset,
                    4,
                    4,
                    Main.rand.NextBool() ? DustID.YellowTorch : DustID.PurpleTorch,
                    -offset.X * 0.015f,
                    -offset.Y * 0.015f,
                    140,
                    default,
                    1.25f
                );

                dust.noGravity = true;
            }
        }

        public override void PostUpdate()
        {
            // PostUpdate roda quando o item esta dropado no mundo.
            // Esta luz azul/roxa ajuda o item a parecer uma essencia cosmica brilhando no escuro.
            Lighting.AddLight(Item.Center, 0.35f, 0.25f, 0.85f);

            // Particulas amarelas lembram a Fallen Star; particulas roxas reforcam o tema galactico.
            if (Main.rand.NextBool(5))
            {
                Dust dust = Dust.NewDustDirect(
                    Item.position,
                    Item.width,
                    Item.height,
                    DustID.YellowTorch,
                    0f,
                    -0.7f,
                    140,
                    default,
                    1.1f
                );

                dust.noGravity = true;
            }

            if (Main.rand.NextBool(7))
            {
                Dust dust = Dust.NewDustDirect(
                    Item.position,
                    Item.width,
                    Item.height,
                    DustID.PurpleTorch,
                    0f,
                    -0.5f,
                    150,
                    default,
                    0.95f
                );

                dust.noGravity = true;
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(ItemID.LunarBar, 100);
            recipe.AddIngredient(ItemID.FallenStar, 75);
            recipe.AddIngredient(ItemID.ManaCrystal, 10);
            recipe.AddIngredient(ItemID.LifeCrystal, 5);
            recipe.AddIngredient(ItemID.FragmentSolar, 25);
            recipe.AddIngredient(ItemID.FragmentVortex, 25);
            recipe.AddIngredient(ItemID.FragmentNebula, 25);
            recipe.AddIngredient(ItemID.FragmentStardust, 25);
            recipe.AddIngredient(ItemID.Zenith, 1);

            // Altar dos biomas malignos.
            recipe.AddTile(TileID.DemonAltar);

            recipe.Register();
        }
    }
}

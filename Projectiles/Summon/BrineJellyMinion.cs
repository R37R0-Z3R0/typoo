using Microsoft.Xna.Framework;
using Pelolelo.Projectiles.Ranged;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Summon
{
    // Invocacao do Brine Lantern. Fica perto do jogador e atira bolhas no inimigo mais perto.
    public class BrineJellyMinion : ModProjectile
    {
        public override string Texture => "Pelolelo/Assets/Projectiles/Summon/BrineJellyMinion";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 28;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 3600;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            Projectile.minion = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            Vector2 home = player.Center + new Vector2(-player.direction * 40f, -58f);
            Vector2 to = home - Projectile.Center;
            float dist = to.Length();

            if (dist > 420f)
            {
                Projectile.Center = home;
                Projectile.velocity = Vector2.Zero;
            }
            else if (dist > 24f)
            {
                float speed = MathHelper.Clamp(dist * 0.05f, 1.5f, 9f);
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, to / dist * speed, 0.09f);
            }
            else
            {
                Projectile.velocity *= 0.85f;
            }

            Projectile.velocity.Y += (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 3f + Projectile.whoAmI) * 0.08f;

            Shooting(player);

            if (Main.rand.NextBool(9))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Water, 0f, 0.6f, 120, default, 0.8f);
                dust.noGravity = true;
            }
        }

        private void Shooting(Player player)
        {
            if (Projectile.ai[0] > 0f)
            {
                Projectile.ai[0] -= 1f;
                return;
            }

            NPC target = null;
            float bestDist = 520f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || !npc.CanBeChasedBy())
                {
                    continue;
                }

                float d = Vector2.Distance(Projectile.Center, npc.Center);

                if (d < bestDist)
                {
                    bestDist = d;
                    target = npc;
                }
            }

            if (target == null || Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Vector2 aim = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX);
            int damage = System.Math.Max(1, Projectile.damage / 2);

            Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                Projectile.Center,
                aim * 8f,
                ModContent.ProjectileType<BrineShot>(),
                damage,
                1f,
                Projectile.owner);

            Projectile.ai[0] = 48f;
        }
    }
}

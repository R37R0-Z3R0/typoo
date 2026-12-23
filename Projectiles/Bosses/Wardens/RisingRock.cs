using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Ruptura do Stonewarden. Avisa no chao, sobe de uma vez e fica parada
    // como obstaculo temporario antes de afundar de novo.
    public class RisingRock : ModProjectile
    {
        private const int WarnTicks = 28;
        private const int RiseTicks = 12;
        private const int StayTicks = 95;
        private const int SinkTicks = 14;

        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Bosses/Wardens/StonePillar";

        public override void SetDefaults()
        {
            Projectile.width = 46;
            Projectile.height = 112;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 400;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 5f;
            Projectile.aiStyle = -1;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Projectile.localAI[1] = Projectile.damage; // dano real
                Projectile.localAI[2] = Projectile.position.Y; // Y de repouso
                Projectile.damage = 0;
            }

            float restY = Projectile.localAI[2];
            Projectile.ai[0] += 1f;
            float t = Projectile.ai[0];

            if (t <= WarnTicks)
            {
                Projectile.alpha = 255;
                Projectile.damage = 0;
                Projectile.position.Y = restY + Projectile.height - 8f;

                if (t % 4f == 0f)
                {
                    Vector2 mark = new Vector2(
                        Projectile.Center.X + Main.rand.NextFloat(-20f, 20f),
                        restY + Projectile.height - 2f);
                    Dust dust = Dust.NewDustDirect(mark, 4, 4, DustID.Stone, Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-2.5f, -0.8f), 110, default, 1.4f);
                    dust.noGravity = true;
                }

                return;
            }

            Projectile.alpha = 0;

            if (t <= WarnTicks + RiseTicks)
            {
                float rise = (t - WarnTicks) / RiseTicks;
                Projectile.position.Y = restY + (1f - rise) * (Projectile.height - 8f);
                Projectile.damage = (int)Projectile.localAI[1];

                if (t == WarnTicks + 1f)
                {
                    SoundEngine.PlaySound(SoundID.Item14, Projectile.Bottom);
                }

                return;
            }

            if (t <= WarnTicks + RiseTicks + StayTicks)
            {
                Projectile.position.Y = restY;
                Projectile.damage = (int)Projectile.localAI[1];
                return;
            }

            float sink = MathHelper.Clamp((t - WarnTicks - RiseTicks - StayTicks) / SinkTicks, 0f, 1f);
            Projectile.position.Y = restY + sink * (Projectile.height - 8f);
            Projectile.damage = 0;

            if (sink >= 1f)
            {
                Projectile.Kill();
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Dust.NewDust(
                    new Vector2(Projectile.Center.X - 22f, Projectile.localAI[2] + Projectile.height - 12f),
                    44,
                    8,
                    DustID.Stone,
                    Main.rand.NextFloat(-2.4f, 2.4f),
                    Main.rand.NextFloat(-3f, 0f));
            }
        }
    }
}

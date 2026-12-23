using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Placa do Stonewarden (Deslocamento Geologico). Marca o ponto, cai,
    // fica um tempo no chao e volta voando para o corpo do boss.
    // ai[0] = aviso antes de cair; ai[1] = indice do boss.
    public class GeologyPlate : ModProjectile
    {
        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Bosses/Wardens/StonePlate";

        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 420;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 4f;
            Projectile.aiStyle = -1;
            Projectile.alpha = 255;
        }

        public override bool? CanDamage()
        {
            return Projectile.localAI[1] >= 2f && Projectile.localAI[1] < 3f;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Projectile.localAI[2] = Projectile.damage; // dano real
                Projectile.localAI[3] = Projectile.position.Y; // Y do chao
                Projectile.damage = 0;
            }

            float groundY = Projectile.localAI[3];

            // Aviso: poeira no ponto marcado.
            if (Projectile.ai[0] > 0f)
            {
                Projectile.ai[0] -= 1f;
                Projectile.alpha = 255;
                Projectile.rotation += 0.06f;

                if (Projectile.ai[0] % 3f == 0f)
                {
                    Vector2 mark = new Vector2(
                        Projectile.Center.X + Main.rand.NextFloat(-18f, 18f),
                        groundY + Projectile.height - 4f);
                    Dust dust = Dust.NewDustDirect(mark, 4, 4, DustID.Stone, Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-2.5f, -0.8f), 110, default, 1.3f);
                    dust.noGravity = true;
                }

                return;
            }

            if (Projectile.localAI[1] == 0f)
            {
                // Comeca a cair de cima.
                Projectile.localAI[1] = 1f;
                Projectile.position.Y = groundY - 320f;
                Projectile.velocity = Vector2.Zero;
            }

            if (Projectile.localAI[1] == 1f)
            {
                Projectile.alpha = 0;
                Projectile.damage = (int)Projectile.localAI[2];
                Projectile.rotation += 0.16f;
                Projectile.velocity.Y = MathHelper.Clamp(Projectile.velocity.Y + 0.72f, 0f, 17f);

                if (Projectile.position.Y >= groundY)
                {
                    Projectile.position.Y = groundY;
                    Projectile.velocity = Vector2.Zero;
                    Projectile.localAI[1] = 2f;
                    Projectile.localAI[3] = 0f; // vira o tempo parado

                    SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                    SpawnBurst(10);
                }

                return;
            }

            if (Projectile.localAI[1] == 2f)
            {
                Projectile.localAI[3] += 1f;
                Projectile.rotation *= 0.85f;

                if (Projectile.localAI[3] >= 46f)
                {
                    Projectile.localAI[1] = 3f;
                    Projectile.velocity = Vector2.Zero;
                }

                return;
            }

            // Volta para o corpo do boss.
            Projectile.alpha = 0;
            int bossIndex = (int)Projectile.ai[1];

            if (bossIndex < 0 || bossIndex >= Main.maxNPCs || !Main.npc[bossIndex].active)
            {
                Projectile.Kill();
                return;
            }

            Vector2 toBoss = Main.npc[bossIndex].Center - Projectile.Center;
            float dist = toBoss.Length();

            if (dist < 46f)
            {
                Projectile.Kill();
                return;
            }

            Projectile.velocity = Vector2.Lerp(Projectile.velocity, toBoss / dist * 15f, 0.25f);
            Projectile.rotation += 0.28f;

            if (Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Stone, 0f, 0f, 120, default, 1.1f);
                dust.noGravity = true;
                dust.velocity *= 0.3f;
            }
        }

        private void SpawnBurst(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Stone,
                    Main.rand.NextFloat(-2.6f, 2.6f),
                    Main.rand.NextFloat(-3.4f, 0f),
                    100,
                    default,
                    1.4f);
                dust.noGravity = true;
            }
        }

        public override void OnKill(int timeLeft)
        {
            SpawnBurst(6);
        }
    }
}

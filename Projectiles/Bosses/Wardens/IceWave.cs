using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Bosses.Wardens
{
    // Onda de gelo do Pisoteio Congelante do Frostwarden. Corre rente ao
    // chao, atravessa paredes e derruba quem esta no caminho.
    public class IceWave : ModProjectile
    {
        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Bosses/Wardens/IceWave";

        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 44;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 100;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.knockBack = 6f;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.velocity.Y = 0f;
            float dir = Projectile.velocity.X >= 0f ? 1f : -1f;

            if (Main.rand.NextBool(2))
            {
                Vector2 pos = Projectile.Center + new Vector2(
                    Main.rand.NextFloat(-Projectile.width * 0.5f, Projectile.width * 0.5f),
                    Main.rand.NextFloat(-4f, 14f));
                Dust dust = Dust.NewDustDirect(pos, 4, 4, DustID.Snow, dir * Main.rand.NextFloat(0.5f, 2f), -1.5f, 100, default, 1.3f);
                dust.noGravity = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.velocity.Y -= 4.5f;
            target.velocity.X += Math.Sign(Projectile.velocity.X) * 5f;
            target.AddBuff(BuffID.Slow, 80);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Snow,
                    Main.rand.NextFloat(-2f, 2f),
                    Main.rand.NextFloat(-2f, 0f));
            }
        }
    }
}

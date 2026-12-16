using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Systems;

namespace Pelolelo.Common.Players
{
    public class LivingBarkPlayer : ModPlayer
    {
        public bool HasLivingBarkSet;

        private int livingGrowthHits;

        public override void ResetEffects()
        {
            HasLivingBarkSet = false;
        }

        public override void PostUpdate()
        {
            if (!HasLivingBarkSet)
            {
                livingGrowthHits = 0;
            }
        }

        public void RecordLivingBarkHit(NPC target)
        {
            if (!HasLivingBarkSet || target.life <= 0)
            {
                return;
            }

            livingGrowthHits++;

            if (livingGrowthHits < 4)
            {
                return;
            }

            livingGrowthHits = 0;

            int duration = target.boss ? 60 : 150;
            int rootDamage = 5;

            LivingBarkCombatHelper.CreateVineSnare(Player, target, duration, rootDamage);

            for (int i = 0; i < 10; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    target.position,
                    target.width,
                    target.height,
                    DustID.Grass,
                    Main.rand.Next(-12, 13) * 0.1f,
                    Main.rand.Next(-18, -3) * 0.1f,
                    120,
                    new Color(120, 210, 95),
                    0.9f
                );

                dust.noGravity = true;
            }
        }
    }
}

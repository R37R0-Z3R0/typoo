using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Pelolelo.Items.Weapons.Magic;

namespace Pelolelo.Common.Players
{
    public class LivingInkBestiaryPlayer : ModPlayer
    {
        public int LivingInkStudySeconds;

        private int studyTimer;

        public override void PostUpdate()
        {
            if (!HasLivingInkBestiary())
            {
                return;
            }

            // PostUpdate roda 60 vezes por segundo. Guardamos o progresso em segundos
            // para ficar facil ajustar os niveis sem lidar com numeros gigantes.
            studyTimer++;

            if (studyTimer >= 60)
            {
                studyTimer = 0;

                if (LivingInkStudySeconds < 36000)
                {
                    LivingInkStudySeconds++;
                }
            }
        }

        public int GetLivingInkBestiaryLevel()
        {
            int level = 1;

            // O item evolui por tempo com o jogador, mas chefes tambem contam como marco
            // de progresso. Assim ele acompanha mundos rapidos sem virar forte cedo demais.
            if (LivingInkStudySeconds >= 600 || NPC.downedBoss1)
            {
                level = 2;
            }

            if (LivingInkStudySeconds >= 1500 || NPC.downedBoss2)
            {
                level = 3;
            }

            if (LivingInkStudySeconds >= 3000 || NPC.downedBoss3)
            {
                level = 4;
            }

            if (Main.hardMode)
            {
                level = 5;
            }

            return level;
        }

        public int GetLivingInkBestiaryMaxMinions()
        {
            return GetLivingInkBestiaryLevel() >= 4 ? 4 : 3;
        }

        public override void SaveData(TagCompound tag)
        {
            tag["LivingInkStudySeconds"] = LivingInkStudySeconds;
        }

        public override void LoadData(TagCompound tag)
        {
            LivingInkStudySeconds = tag.GetInt("LivingInkStudySeconds");
        }

        private bool HasLivingInkBestiary()
        {
            int bestiaryType = ModContent.ItemType<BestiaryOfLivingInk>();

            for (int i = 0; i < Player.inventory.Length; i++)
            {
                if (Player.inventory[i].type == bestiaryType)
                {
                    return true;
                }
            }

            return false;
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Buffs.Debuffs
{
    public class RootedEcho : ModBuff
    {
        public override string Texture =>
            "Terraria/Images/Buff_" + BuffID.Poisoned;

        public override void SetStaticDefaults()
        {
            // debuff marca que isto e ruim para o alvo, nao um bonus.
            Main.debuff[Type] = true;

            // buffNoSave evita que esse efeito temporario fique salvo no mundo/personagem.
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            // Este e o primeiro "sentimento mecanico" de Living Bark:
            // a raiz nao so causa dano, ela prende um pouco o inimigo marcado.
            if (!npc.boss)
            {
                npc.velocity *= 0.97f;
            }

            if (Main.rand.NextBool(6))
            {
                Dust dust = Dust.NewDustDirect(
                    npc.position,
                    npc.width,
                    npc.height,
                    DustID.Grass,
                    0f,
                    0f,
                    150,
                    default,
                    0.75f
                );

                dust.noGravity = true;
            }
        }
    }
}

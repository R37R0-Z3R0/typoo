using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Buffs.Debuffs
{
    public class LivingVineSnare : ModBuff
    {
        public override string Texture =>
            "Terraria/Images/Buff_" + BuffID.Poisoned;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            if (npc.boss)
            {
                // Bosses perdem bem menos velocidade para o efeito nao quebrar lutas.
                npc.velocity.X *= 0.985f;
                return;
            }

            // Inimigos comuns ficam quase presos no lugar.
            npc.velocity.X *= 0.05f;

            if (npc.velocity.Y < 0f)
            {
                npc.velocity.Y *= 0.2f;
            }

            if (Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustDirect(
                    npc.position,
                    npc.width,
                    npc.height,
                    DustID.Grass,
                    0f,
                    0f,
                    140,
                    default,
                    0.85f
                );

                dust.noGravity = true;
            }
        }
    }
}

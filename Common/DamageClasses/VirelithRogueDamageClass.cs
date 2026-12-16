using Terraria.ModLoader;

namespace Pelolelo.Common.DamageClasses
{
    public class VirelithRogueDamageClass : DamageClass
    {
        public override StatInheritanceData GetModifierInheritance(DamageClass damageClass)
        {
            // Generic representa bonus universais, como "aumenta todo dano".
            // Se nao herdarmos Generic, acessorios universais deixariam de funcionar aqui.
            if (damageClass == DamageClass.Generic)
            {
                return StatInheritanceData.Full;
            }

            // Throwing e a base vanilla mais proxima de facas, adagas e armas arremessaveis.
            // Herdar Throwing deixa a classe nova crescer sem quebrar compatibilidade basica.
            if (damageClass == DamageClass.Throwing)
            {
                return StatInheritanceData.Full;
            }

            return StatInheritanceData.None;
        }

        public override bool GetEffectInheritance(DamageClass damageClass)
        {
            // Efeitos especificos de arremesso tambem contam para armas Rogue do Virelith.
            return damageClass == DamageClass.Throwing;
        }

        public override bool GetPrefixInheritance(DamageClass damageClass)
        {
            // Prefixos de Throwing continuam validos ate criarmos prefixos proprios.
            return damageClass == DamageClass.Throwing;
        }
    }
}

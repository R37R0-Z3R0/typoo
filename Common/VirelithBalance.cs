namespace Pelolelo.Common
{
    public static class VirelithBalance
    {
        // Centralizar numeros importantes evita ter dano, velocidade e cooldown espalhados.
        // Quando algo ficar forte/fraco demais, ajustamos aqui primeiro.
        public const int RootDaggerDamage = 6;
        public const int RootDaggerUseTime = 32;
        public const float RootDaggerKnockBack = 1.5f;
        public const float RootDaggerShootSpeed = 7.5f;

        public const int RootDaggerProjectileSize = 14;
        public const int RootDaggerProjectileTimeLeft = 240;
        public const float RootDaggerProjectileScale = 0.85f;
    }
}

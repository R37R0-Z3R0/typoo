using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles.Melee
{
    public class LivingVineSnare : ModProjectile
    {
        private const int SnareDuration = 150;
        private const int FrameCount = 5;
        private const int TicksPerFrame = 5;
        private const int BaseWidth = 32;
        private const int BaseHeight = 48;
        private const float MinimumScale = 0.75f;
        private const float MaximumScale = 2.35f;

        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Melee/LivingVineSnare";

        public override void SetStaticDefaults()
        {
            // A textura da vinha e uma spritesheet vertical.
            // Exemplo: 5 frames de 32x48 viram uma imagem final de 32x240.
            Main.projFrames[Projectile.type] = FrameCount;
        }

        public override void SetDefaults()
        {
            Projectile.width = BaseWidth;
            Projectile.height = BaseHeight;

            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 999;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = SnareDuration;
        }

        public override bool? CanDamage()
        {
            if (Projectile.damage <= 0 || Projectile.ai[2] == 1f || Projectile.frame < FrameCount - 1)
            {
                return false;
            }

            return null;
        }

        public override void AI()
        {
            AnimateUntilFinalFrame();

            int npcIndex = (int)Projectile.ai[0];

            if (npcIndex < 0 || npcIndex >= Main.maxNPCs)
            {
                Projectile.Kill();
                return;
            }

            NPC target = Main.npc[npcIndex];

            if (!target.active || target.friendly || target.dontTakeDamage)
            {
                Projectile.Kill();
                return;
            }

            FitToTarget(target);

            // A vinha acompanha o pe do inimigo para parecer que saiu do chao e agarrou o alvo.
            // Bosses costumam ter hitboxes maiores/mais altas, entao deixamos a vinha um pouco mais baixa neles.
            float bottomOverlap = target.boss ? 18f * Projectile.scale : 6f * Projectile.scale;
            Projectile.Center = target.Bottom - new Vector2(0f, Projectile.height / 2f - bottomOverlap);
            Projectile.velocity = Vector2.Zero;

            // Renovamos o debuff em pequenos pulsos enquanto o projetil existe.
            target.AddBuff(ModContent.BuffType<global::Pelolelo.Buffs.Debuffs.LivingVineSnare>(), 3);

            if (Main.rand.NextBool(5))
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Grass,
                    0f,
                    -0.3f,
                    150,
                    default,
                    0.7f * Projectile.scale
                );

                dust.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // O dano pequeno da raiz do set acontece uma vez so.
            Projectile.ai[2] = 1f;
            Projectile.damage = 0;
        }

        private void FitToTarget(NPC target)
        {
            // A escala usa o maior valor entre largura e altura do inimigo.
            // Exemplo: inimigo largo aumenta pela largura; inimigo alto aumenta pela altura.
            float widthScale = target.width / (float)BaseWidth;
            float heightScale = target.height / (float)BaseHeight;
            float targetScale = MathHelper.Clamp(
                System.Math.Max(widthScale, heightScale),
                MinimumScale,
                MaximumScale
            );

            int targetWidth = (int)(BaseWidth * targetScale);
            int targetHeight = (int)(BaseHeight * targetScale);

            Projectile.scale = targetScale;

            // Resize mexe na hitbox do projetil. Evitar chamar todo frame reduz trabalho
            // dentro do AI e tambem evita micro-ajustes visuais desnecessarios.
            if (Projectile.width != targetWidth || Projectile.height != targetHeight)
            {
                Projectile.Resize(targetWidth, targetHeight);
            }
        }

        private void AnimateUntilFinalFrame()
        {
            // Quando chega no ultimo frame, paramos de aumentar Projectile.frame.
            // O resultado e: a vinha nasce, cresce, prende e fica travada no desenho final.
            if (Projectile.frame >= FrameCount - 1)
            {
                Projectile.frame = FrameCount - 1;
                return;
            }

            Projectile.frameCounter++;

            if (Projectile.frameCounter >= TicksPerFrame)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
            }
        }
    }
}



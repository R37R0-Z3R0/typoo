using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Projectiles
{
    public class InkZombie : ModProjectile
    {
        private const float WalkSpeed = 1.25f;
        private const float Gravity = 0.35f;
        private const float MaxFallSpeed = 10f;
        private const float JumpSpeed = 7.2f;
        private const float TallJumpSpeed = 8.8f;
        private const float VisualGroundLift = 4f;
        private const int StepHeight = 16;

        // Caminho da textura dentro de Assets.
        public override string Texture =>
            "Pelolelo/Assets/Projectiles/Summon/InkZombie";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
        }

        public override void SetDefaults()
        {
            // Cada frame do sprite tem 40x50 pixels, entao a hitbox acompanha esse tamanho.
            Projectile.width = 40;
            Projectile.height = 50;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.DamageType = DamageClass.Summon;

            Projectile.penetrate = -1;
            Projectile.timeLeft = 1200;

            // O proprio AI controla colisao e movimento. Isso evita que o projetil fique
            // preso meio dentro do bloco quando tentamos imitar um inimigo terrestre.
            Projectile.tileCollide = false;
            Projectile.ignoreWater = false;

            Projectile.aiStyle = -1;

            // Cooldown de dano por inimigo. Sem isso, um summon encostado poderia bater rapido demais.
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override bool ShouldUpdatePosition()
        {
            // Retornar false impede o tModLoader de mover o projetil automaticamente.
            // Assim o movimento acontece uma unica vez, dentro de ApplyGroundMovement().
            return false;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Player player = Main.player[Projectile.owner];

            Projectile.direction = player.direction;
            Projectile.spriteDirection = -Projectile.direction;

            // Nasce um pouco acima e depois o AI corrige qualquer sobreposicao com tiles.
            Projectile.position.Y -= 32f;
            ResolveTileOverlap();

            Projectile.velocity.X = Projectile.direction * WalkSpeed;
        }

        public override void AI()
        {
            if (Projectile.wet)
            {
                Projectile.Kill();
                return;
            }

            ResolveTileOverlap();
            AnimateWalking();

            NPC target = FindTarget();
            UpdateDirection(target);
            ApplyGroundMovement(target);
        }

        private void AnimateWalking()
        {
            Projectile.frameCounter++;

            if (Projectile.frameCounter >= 8)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;

                if (Projectile.frame >= Main.projFrames[Projectile.type])
                {
                    Projectile.frame = 0;
                }
            }
        }

        private NPC FindTarget()
        {
            NPC target = null;
            float closestDistance = 400f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || !npc.CanBeChasedBy())
                {
                    continue;
                }

                float distance = Vector2.Distance(Projectile.Center, npc.Center);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    target = npc;
                }
            }

            return target;
        }

        private void UpdateDirection(NPC target)
        {
            if (target != null)
            {
                Projectile.direction = target.Center.X > Projectile.Center.X ? 1 : -1;
            }

            Projectile.spriteDirection = -Projectile.direction;
        }

        private void ApplyGroundMovement(NPC target)
        {
            bool onGround = IsOnGround();

            Projectile.velocity.X = Projectile.direction * WalkSpeed;

            if (onGround)
            {
                Projectile.velocity.Y = 0f;
                HandleObstacle(target);
            }

            Projectile.velocity.Y += Gravity;

            if (Projectile.velocity.Y > MaxFallSpeed)
            {
                Projectile.velocity.Y = MaxFallSpeed;
            }

            // TileCollision devolve uma velocidade corrigida para nao atravessar blocos.
            // Como ShouldUpdatePosition() e false, somamos essa velocidade manualmente.
            Vector2 oldVelocity = Projectile.velocity;
            Vector2 safeVelocity = Collision.TileCollision(
                Projectile.position,
                Projectile.velocity,
                Projectile.width,
                Projectile.height,
                true,
                true
            );

            Projectile.position += safeVelocity;

            if (oldVelocity.Y > 0f && safeVelocity.Y == 0f)
            {
                Projectile.velocity.Y = 0f;
            }
            else
            {
                Projectile.velocity.Y = safeVelocity.Y;
            }

            Projectile.velocity.X = safeVelocity.X;
            ResolveTileOverlap();
        }

        private void HandleObstacle(NPC target)
        {
            bool footBlocked = IsSolidAt(FrontProbe(6f));
            bool bodyBlocked = IsSolidAt(FrontProbe(24f));
            bool headBlocked = IsSolidAt(FrontProbe(42f));
            bool targetIsHigher = target != null && target.Bottom.Y < Projectile.Bottom.Y - 20f;

            if (footBlocked && !bodyBlocked)
            {
                TryStepUp();
                return;
            }

            if (bodyBlocked || headBlocked || targetIsHigher)
            {
                Projectile.velocity.Y = headBlocked ? -TallJumpSpeed : -JumpSpeed;
            }
        }

        private bool TryStepUp()
        {
            Vector2 steppedPosition = Projectile.position - new Vector2(0f, StepHeight);

            if (Collision.SolidCollision(steppedPosition, Projectile.width, Projectile.height))
            {
                return false;
            }

            Projectile.position = steppedPosition;
            Projectile.velocity.Y = 0f;
            return true;
        }

        private bool IsOnGround()
        {
            Vector2 checkPosition = Projectile.position + new Vector2(0f, 2f);
            return Collision.SolidCollision(checkPosition, Projectile.width, Projectile.height);
        }

        private Vector2 FrontProbe(float heightFromBottom)
        {
            float x = Projectile.Center.X + Projectile.direction * (Projectile.width / 2f + 4f);
            float y = Projectile.Bottom.Y - heightFromBottom;
            return new Vector2(x, y);
        }

        private static bool IsSolidAt(Vector2 worldPosition)
        {
            Point tilePoint = worldPosition.ToTileCoordinates();
            Tile tile = Framing.GetTileSafely(tilePoint.X, tilePoint.Y);

            return tile.HasTile &&
                Main.tileSolid[tile.TileType] &&
                !Main.tileSolidTop[tile.TileType];
        }

        private void ResolveTileOverlap()
        {
            // Se o summon nascer ou ficar alguns pixels dentro do chao, subimos pixel por pixel.
            // Isso corrige o visual das pernas presas sem teletransportar o summon muito longe.
            for (int i = 0; i < 32; i++)
            {
                if (!Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                {
                    return;
                }

                Projectile.position.Y -= 1f;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            int frameHeight = texture.Height / Main.projFrames[Projectile.type];
            Rectangle frame = new Rectangle(
                0,
                frameHeight * Projectile.frame,
                texture.Width,
                frameHeight
            );

            SpriteEffects effects = Projectile.spriteDirection == -1
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;

            // A hitbox continua encostando no bloco, mas o sprite sobe alguns pixels.
            // Isso evita a sensacao de que os pes estao enterrados no chao.
            Vector2 drawPosition =
                Projectile.Center - Main.screenPosition - new Vector2(0f, VisualGroundLift);

            Main.EntitySpriteDraw(
                texture,
                drawPosition,
                frame,
                lightColor,
                Projectile.rotation,
                frame.Size() / 2f,
                Projectile.scale,
                effects,
                0f
            );

            return false;
        }
    }
}

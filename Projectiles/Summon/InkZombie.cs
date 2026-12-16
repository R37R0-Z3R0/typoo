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
        private const float JumpSpeed = 7.6f;      // pula um bloco
        private const float TallJumpSpeed = 9.4f;  // pula dois blocos ou mais
        private const float VisualGroundLift = 4f;
        private const int StepHeight = 16;
        private const int TileSize = 16;
        private const int MaxProbeTiles = 6;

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
            // Tinta some em qualquer liquido.
            if (Projectile.wet
                || Projectile.lavaWet
                || Projectile.honeyWet
                || Projectile.shimmerWet)
            {
                Evaporate();
                return;
            }

            // Tinta tambem evapora quando esta chovendo e ela esta exposta ao ceu.
            if (IsExposedToRain())
            {
                Evaporate();
                return;
            }

            ResolveTileOverlap();
            AnimateWalking();

            NPC target = FindTarget();
            UpdateDirection(target);
            ApplyGroundMovement();
        }

        private void Evaporate()
        {
            for (int i = 0; i < 8; i++)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Smoke,
                    Main.rand.NextFloat(-1.5f, 1.5f),
                    Main.rand.NextFloat(-2f, -0.5f),
                    120,
                    default,
                    1.1f
                );
            }

            Projectile.Kill();
        }

        private bool IsExposedToRain()
        {
            if (!Main.raining)
            {
                return false;
            }

            int tileX = (int)(Projectile.Center.X / TileSize);
            int tileY = (int)(Projectile.Top.Y / TileSize);

            if (!WorldGen.InWorld(tileX, tileY, 2))
            {
                return false;
            }

            // Sobe na mesma coluna. Se achar um bloco solido, tem teto: a chuva nao pega.
            while (tileY > 10)
            {
                Tile tile = Main.tile[tileX, tileY];

                if (tile.HasTile
                    && Main.tileSolid[tile.TileType]
                    && !Main.tileSolidTop[tile.TileType])
                {
                    return false;
                }

                tileY--;
            }

            return true;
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

        private void ApplyGroundMovement()
        {
            bool onGround = IsOnGround();

            Projectile.velocity.X = Projectile.direction * WalkSpeed;

            if (onGround)
            {
                if (Projectile.velocity.Y > 0f)
                {
                    Projectile.velocity.Y = 0f;
                }

                HandleObstacle();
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

        private void HandleObstacle()
        {
            // Olha a coluna de tiles logo a frente da hitbox.
            float frontX = Projectile.Center.X
                + Projectile.direction * (Projectile.width / 2f + 6f);
            int obstacleHeight = MeasureObstacleHeight(frontX);

            if (obstacleHeight <= 0)
            {
                return;
            }

            // Bloco de um tile: sobe direto, sem pulo.
            if (obstacleHeight <= StepHeight && TryStepUp())
            {
                return;
            }

            // Bloco mais alto: pula. Dois blocos ou mais exigem o pulo alto.
            Projectile.velocity.Y = obstacleHeight > StepHeight
                ? -TallJumpSpeed
                : -JumpSpeed;
        }

        // Conta quantos tiles solidos seguidos existem na coluna da frente,
        // comecando na altura dos pes do summon.
        private int MeasureObstacleHeight(float frontX)
        {
            int tileX = (int)(frontX / TileSize);
            int feetTileY = (int)((Projectile.Bottom.Y - 1f) / TileSize);

            if (!WorldGen.InWorld(tileX, feetTileY, 2))
            {
                return 0;
            }

            if (!IsSolidTile(tileX, feetTileY))
            {
                return 0;
            }

            int height = 0;

            for (int step = 0; step < MaxProbeTiles; step++)
            {
                int tileY = feetTileY - step;

                if (!WorldGen.InWorld(tileX, tileY, 2) || !IsSolidTile(tileX, tileY))
                {
                    break;
                }

                height += TileSize;
            }

            return height;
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

        private static bool IsSolidTile(int tileX, int tileY)
        {
            Tile tile = Framing.GetTileSafely(tileX, tileY);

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

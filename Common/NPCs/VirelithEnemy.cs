using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Common.NPCs
{
    // Base simples dos inimigos novos: textura padrao, stats e poeira de dano.
    public abstract class VirelithEnemy : ModNPC
    {
        public override string Texture => "Pelolelo/Assets/NPCs/Enemies/" + Name;

        protected int DustType = DustID.Smoke;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 1;
        }

        protected void SetStats(int width, int height, int damage, int defense, int life, float knockback, float value)
        {
            NPC.width = width;
            NPC.height = height;
            NPC.damage = damage;
            NPC.defense = defense;
            NPC.lifeMax = life;
            NPC.knockBackResist = knockback;
            NPC.value = value;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        protected static bool NormalCave(Player player)
        {
            bool cave = player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight;

            return cave
                && !player.ZoneJungle
                && !player.ZoneSnow
                && !player.ZoneDesert
                && !player.ZoneHallow
                && !player.ZoneDungeon
                && !player.ZoneCorrupt
                && !player.ZoneCrimson
                && !player.ZoneUnderworldHeight;
        }

        protected void FacePlayer(Player player)
        {
            NPC.direction = player.Center.X > NPC.Center.X ? 1 : -1;
            NPC.spriteDirection = NPC.direction;
        }

        // Anda no chao em direcao ao alvo.
        protected void WalkGround(Player player, float speed, float accel = 0.12f)
        {
            FacePlayer(player);
            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, NPC.direction * speed, accel);
        }

        // Zumbi simples: anda e pula parede ou buraco de vez em quando.
        protected void ZombieWalk(Player player, float speed)
        {
            WalkGround(player, speed);
            NPC.ai[0] += 1f;

            if (NPC.velocity.Y == 0f && (NPC.collideX || NPC.ai[0] % 80f == 0f))
            {
                NPC.velocity.Y = -5.8f;
                NPC.velocity.X = NPC.direction * speed * 1.3f;
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }

            int count = NPC.life <= 0 ? 14 : 4;

            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustType, Main.rand.NextFloat(-1.4f, 1.4f), Main.rand.NextFloat(-1.6f, 0.6f), 100, default, 0.9f);
                dust.noGravity = Main.rand.NextBool(3);
            }
        }
    }
}

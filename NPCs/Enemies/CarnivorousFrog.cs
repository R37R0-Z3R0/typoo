using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Ra carnivora. Fica perto da agua na selva e puxa o jogador com a lingua.
    public class CarnivorousFrog : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(30, 24, 26, 6, 130, 0.3f, 300f);
            DustType = DustID.Grass;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (spawnInfo.Player.ZoneJungle && spawnInfo.Water)
            {
                return 0.03f;
            }

            return 0f;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (!player.active || player.dead)
            {
                NPC.velocity.X *= 0.9f;
                return;
            }

            NPC.ai[0] += 1f;

            if (NPC.velocity.Y != 0f)
            {
                return;
            }

            float dx = player.Center.X - NPC.Center.X;
            float dy = player.Center.Y - NPC.Center.Y;

            if (NPC.ai[0] % 120f == 0f && Math.Abs(dx) < 240f && Math.Abs(dy) < 120f)
            {
                // Lingua: puxa o jogador na direcao da ra.
                FacePlayer(player);
                Vector2 pull = (NPC.Center - player.Center).SafeNormalize(Vector2.UnitX);
                player.velocity = pull * 9f;

                for (int i = 0; i < 14; i++)
                {
                    Vector2 pos = Vector2.Lerp(NPC.Center, player.Center, i / 13f);
                    Dust dust = Dust.NewDustDirect(pos - new Vector2(4f), 8, 8, DustID.Grass, 0f, 0f, 120, default, 0.9f);
                    dust.noGravity = true;
                }

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    player.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), NPC.damage, pull.X > 0f ? 1 : -1);
                }

                return;
            }

            WalkGround(player, 1f, 0.08f);
        }
    }
}

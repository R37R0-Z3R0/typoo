using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.NPCs;

namespace Pelolelo.NPCs.Enemies
{
    // Planta carnivora disfarcada de neve. Nao mostra o nome e morde quem pisa nela.
    public class SnowTrap : VirelithEnemy
    {
        public override void SetDefaults()
        {
            SetStats(32, 14, 40, 6, 50, 0.2f, 200f);
            DustType = DustID.Snow;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath7;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.ShowNameOnHover = false;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;

            if (player.ZoneSnow && player.ZoneOverworldHeight)
            {
                return 0.08f;
            }

            return 0f;
        }

        public override void AI()
        {
            // ai[0]: 0 = disfarcada, 1 = tremendo, 2 = mordendo.
            NPC.TargetClosest(false);
            Player player = Main.player[NPC.target];

            if (NPC.ai[0] == 0f)
            {
                NPC.damage = 0;
                NPC.velocity = Microsoft.Xna.Framework.Vector2.Zero;
                NPC.ShowNameOnHover = false;

                if (player.active && !player.dead && PlayerOnTop(player))
                {
                    NPC.ai[0] = 1f;
                    NPC.ai[1] = 40f;
                }

                return;
            }

            if (NPC.ai[0] == 1f)
            {
                // Trema um pouco antes de fechar a boca.
                NPC.ai[1] -= 1f;
                NPC.velocity.X = Main.rand.Next(-1, 2) * 0.5f;

                if (NPC.ai[1] <= 0f)
                {
                    NPC.velocity = Microsoft.Xna.Framework.Vector2.Zero;
                    NPC.ai[0] = 2f;
                    NPC.ai[1] = 70f;
                    NPC.damage = 40;
                    NPC.ShowNameOnHover = true;
                }

                return;
            }

            // Boca aberta: morde e depois volta a se esconder.
            NPC.ai[1] -= 1f;

            if (NPC.ai[1] <= 0f)
            {
                NPC.ai[0] = 0f;
                NPC.damage = 0;
                NPC.ShowNameOnHover = false;
            }
        }

        private bool PlayerOnTop(Player player)
        {
            bool above = player.Bottom.Y >= NPC.Top.Y - 14f && player.Bottom.Y <= NPC.Top.Y + 18f;
            bool overlap = player.Center.X + 10f > NPC.Center.X - NPC.width / 2f && player.Center.X - 10f < NPC.Center.X + NPC.width / 2f;

            return above && overlap;
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Pelolelo.Common.Players;

namespace Pelolelo.Buffs.Debuffs
{
    public class GroveVineRooted : ModBuff
    {
        public override string Texture =>
            "Terraria/Images/Buff_" + BuffID.Webbed;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<GroveVineRootedPlayer>().Rooted = true;
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Pelolelo.Systems
{
    public class VirelithRecipeGroups : ModSystem
    {
        public override void AddRecipeGroups()
        {
            // RecipeGroup deixa uma receita aceitar varios itens equivalentes.
            // Aqui, qualquer madeira vanilla conta como madeira para o invocador.
            RecipeGroup.RegisterGroup(
                "Pelolelo:AnyWood",
                new RecipeGroup(
                    () => "Any Wood",
                    ItemID.Wood,
                    ItemID.BorealWood,
                    ItemID.RichMahogany,
                    ItemID.Ebonwood,
                    ItemID.Shadewood,
                    ItemID.Pearlwood,
                    ItemID.PalmWood,
                    ItemID.DynastyWood,
                    ItemID.SpookyWood,
                    ItemID.AshWood
                )
            );

            // O segundo grupo deixa o jogador escolher entre passaros e borboletas.
            // Isso evita criar varias receitas quase iguais para o mesmo item.
            RecipeGroup.RegisterGroup(
                "Pelolelo:ForestCritter",
                new RecipeGroup(
                    () => "Any Bird or Butterfly",
                    ItemID.Bird,
                    ItemID.BlueJay,
                    ItemID.Cardinal,
                    ItemID.MonarchButterfly,
                    ItemID.SulphurButterfly,
                    ItemID.ZebraSwallowtailButterfly,
                    ItemID.JuliaButterfly,
                    ItemID.RedAdmiralButterfly,
                    ItemID.PurpleEmperorButterfly,
                    ItemID.TreeNymphButterfly,
                    ItemID.UlyssesButterfly
                )
            );

            // Grupos de barras hardmode. Assim uma receita aceita o par equivalente
            // de cada mundo: Cobalt ou Palladium, Mythril ou Orichalcum, etc.
            RecipeGroup.RegisterGroup(
                "Pelolelo:AnyCobaltPalladiumBar",
                new RecipeGroup(
                    () => "Any Cobalt or Palladium Bar",
                    ItemID.CobaltBar,
                    ItemID.PalladiumBar
                )
            );

            RecipeGroup.RegisterGroup(
                "Pelolelo:AnyMythrilOrichalcumBar",
                new RecipeGroup(
                    () => "Any Mythril or Orichalcum Bar",
                    ItemID.MythrilBar,
                    ItemID.OrichalcumBar
                )
            );

            RecipeGroup.RegisterGroup(
                "Pelolelo:AnyAdamantiteTitaniumBar",
                new RecipeGroup(
                    () => "Any Adamantite or Titanium Bar",
                    ItemID.AdamantiteBar,
                    ItemID.TitaniumBar
                )
            );
        }
    }
}

using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.Default;

namespace Pelolelo.Common.Players
{
    public class LegacyItemRecoveryPlayer : ModPlayer
    {
        private bool recoveredThisSession;

        public override void OnEnterWorld()
        {
            if (recoveredThisSession)
            {
                return;
            }

            recoveredThisSession = true;

            int recoveredCount = 0;

            recoveredCount += RecoverItems(Player.inventory);
            recoveredCount += RecoverItems(Player.armor);
            recoveredCount += RecoverItems(Player.dye);
            recoveredCount += RecoverItems(Player.miscEquips);
            recoveredCount += RecoverItems(Player.miscDyes);
            recoveredCount += RecoverItems(Player.bank.item);
            recoveredCount += RecoverItems(Player.bank2.item);
            recoveredCount += RecoverItems(Player.bank3.item);
            recoveredCount += RecoverItems(Player.bank4.item);
            recoveredCount += RecoverChestItems();

            if (recoveredCount > 0)
            {
                Main.NewText($"Recovered {recoveredCount} Virelith/Pelolelo item(s).");
                Mod.Logger.Info($"Recovered {recoveredCount} Virelith/Pelolelo item(s) after the internal name migration.");
            }
        }

        private int RecoverItems(Item[] items)
        {
            int recoveredCount = 0;

            for (int i = 0; i < items.Length; i++)
            {
                if (RecoverItem(ref items[i]))
                {
                    recoveredCount++;
                }
            }

            return recoveredCount;
        }

        private bool RecoverItem(ref Item item)
        {
            if (item.IsAir || item.ModItem is not UnloadedItem unloadedItem)
            {
                return false;
            }

            // UnloadedItem significa: o save guardou um item de um mod que nao esta carregado agora.
            // Este recuperador deve mexer apenas em itens que ja pertenceram ao nosso mod.
            // Itens de outros mods, como CalamityMod, precisam do proprio mod habilitado para voltar.
            if (!IsLegacyPeloleloName(unloadedItem.ModName))
            {
                return false;
            }

            string itemName = unloadedItem.ItemName;
            string shortName = GetShortName(itemName);

            // A migracao de nome pode deixar itens salvos como Virelith/NomeDoItem.
            // Por isso tentamos o nome limpo primeiro e depois o texto inteiro que veio do save.
            if (!TryRecoverAs(shortName, ref item) && !TryRecoverAs(itemName, ref item))
            {
                Mod.Logger.Info($"Could not recover legacy Pelolelo item: mod={unloadedItem.ModName}, item={unloadedItem.ItemName}");
                return false;
            }

            Mod.Logger.Info($"Recovered legacy Pelolelo item: mod={unloadedItem.ModName}, item={unloadedItem.ItemName}");
            return true;
        }

        private static bool IsLegacyPeloleloName(string modName)
        {
            return modName == "Pelolelo" ||
                modName == "Virelith" ||
                modName == "Virelith: Echoes of the Hollow";
        }

        private bool TryRecoverAs(string itemName, ref Item item)
        {
            if (string.IsNullOrWhiteSpace(itemName))
            {
                return false;
            }

            if (!Mod.TryFind(itemName, out ModItem recoveredModItem))
            {
                return false;
            }

            int stack = item.stack;
            int prefix = item.prefix;
            bool favorited = item.favorited;

            item.SetDefaults(recoveredModItem.Type);
            item.stack = stack;
            item.favorited = favorited;

            if (prefix > 0)
            {
                item.Prefix(prefix);
            }

            return true;
        }

        private static string GetShortName(string itemName)
        {
            if (string.IsNullOrWhiteSpace(itemName))
            {
                return itemName;
            }

            int slashIndex = itemName.LastIndexOf('/');

            if (slashIndex >= 0 && slashIndex < itemName.Length - 1)
            {
                itemName = itemName.Substring(slashIndex + 1);
            }

            int dotIndex = itemName.LastIndexOf('.');

            if (dotIndex >= 0 && dotIndex < itemName.Length - 1)
            {
                itemName = itemName.Substring(dotIndex + 1);
            }

            return itemName;
        }

        private int RecoverChestItems()
        {
            int recoveredCount = 0;

            for (int i = 0; i < Main.maxChests; i++)
            {
                Chest chest = Main.chest[i];

                if (chest == null)
                {
                    continue;
                }

                recoveredCount += RecoverItems(chest.item);
            }

            return recoveredCount;
        }
    }
}
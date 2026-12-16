using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;

namespace Pelolelo.Systems
{
    public class DevNPCBanSystem : ModSystem
    {
        private const int PanelWidth = 548;
        private const int PanelHeight = 420;
        private const int SlotSize = 38;
        private const int CellSize = 44;
        private const int GridColumns = 10;
        private const int GridRows = 6;
        private const int VisibleSlots = GridColumns * GridRows;
        private const int SearchTextMaxLength = 28;

        private static readonly string[] TabNames =
        {
            "ALL",
            "MOD",
            "BOSS",
            "BANNED"
        };

        public static HashSet<int> BannedNpcTypes { get; private set; } =
            new HashSet<int>();

        public static bool HasBannedNPCs => BannedNpcTypes.Count > 0;

        private static List<NpcBanEntry> npcCache;
        private static bool interfaceOpen;
        private static bool previousMouseLeft;
        private static bool searchFocused;
        private static int selectedTab;
        private static int scrollOffset;
        private static string searchText = string.Empty;
        private static string hoverText = string.Empty;

        public void ToggleInterface()
        {
            interfaceOpen = !interfaceOpen;
            scrollOffset = 0;
            SoundEngine.PlaySound(SoundID.MenuOpen);
        }

        public static bool IsBanned(int npcType)
        {
            return BannedNpcTypes.Contains(npcType);
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (!interfaceOpen || Main.netMode == NetmodeID.Server)
            {
                previousMouseLeft = Main.mouseLeft;
                return;
            }

            EnsureNpcCache();
            UpdateSearchInput();

            Rectangle panel = GetPanelRectangle();
            if (panel.Contains(Main.mouseX, Main.mouseY))
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            if (Main.mouseLeft && !previousMouseLeft)
            {
                HandleClick(panel);
            }

            previousMouseLeft = Main.mouseLeft;
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));
            if (mouseTextIndex == -1)
            {
                return;
            }

            layers.Insert(
                mouseTextIndex,
                new LegacyGameInterfaceLayer(
                    "Pelolelo: Dev NPC Ban UI",
                    delegate
                    {
                        if (interfaceOpen && Main.netMode != NetmodeID.Server)
                        {
                            DrawInterface(Main.spriteBatch);
                        }

                        return true;
                    },
                    InterfaceScaleType.UI
                )
            );
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (BannedNpcTypes.Count > 0)
            {
                tag["DevBannedNPCs"] = BannedNpcTypes.ToList();
            }
        }

        public override void LoadWorldData(TagCompound tag)
        {
            BannedNpcTypes.Clear();

            if (!tag.ContainsKey("DevBannedNPCs"))
            {
                return;
            }

            foreach (int npcType in tag.GetList<int>("DevBannedNPCs"))
            {
                BannedNpcTypes.Add(npcType);
            }
        }

        public override void OnWorldUnload()
        {
            BannedNpcTypes.Clear();
            interfaceOpen = false;
            searchFocused = false;
            searchText = string.Empty;
            scrollOffset = 0;
            selectedTab = 0;
        }

        public override void Unload()
        {
            BannedNpcTypes = null;
            npcCache = null;
        }

        private static void EnsureNpcCache()
        {
            if (npcCache != null)
            {
                return;
            }

            npcCache = new List<NpcBanEntry>();

            for (int npcType = 1; npcType < NPCLoader.NPCCount; npcType++)
            {
                NPC npc = new NPC();

                try
                {
                    npc.SetDefaults(npcType);
                }
                catch
                {
                    continue;
                }

                if (!CanAppearInDevList(npc))
                {
                    continue;
                }

                npcCache.Add(new NpcBanEntry(
                    npcType,
                    Lang.GetNPCNameValue(npcType),
                    npcType >= NPCID.Count,
                    npc.boss
                ));
            }

            npcCache.Sort((left, right) =>
                string.Compare(left.DisplayName, right.DisplayName, StringComparison.OrdinalIgnoreCase));
        }

        private static bool CanAppearInDevList(NPC npc)
        {
            // A UI e para mobs e bosses, nao para NPCs de cidade nem critters amigaveis.
            if (npc.townNPC || npc.friendly || npc.lifeMax <= 5)
            {
                return false;
            }

            return true;
        }

        private static List<NpcBanEntry> GetFilteredEntries()
        {
            IEnumerable<NpcBanEntry> entries = npcCache;

            if (selectedTab == 1)
            {
                entries = entries.Where(entry => entry.IsModNPC);
            }
            else if (selectedTab == 2)
            {
                entries = entries.Where(entry => entry.IsBoss);
            }
            else if (selectedTab == 3)
            {
                entries = entries.Where(entry => IsBanned(entry.NpcType));
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                entries = entries.Where(entry =>
                    entry.DisplayName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            return entries.ToList();
        }

        private static void UpdateSearchInput()
        {
            if (!searchFocused)
            {
                return;
            }

            string previousText = searchText;

            // GetInputText le o que foi digitado desde o ultimo frame.
            // E isso que transforma nosso retangulo desenhado em uma busca de verdade.
            searchText = Main.GetInputText(searchText, false);

            if (searchText.Length > SearchTextMaxLength)
            {
                searchText = searchText.Substring(0, SearchTextMaxLength);
            }

            if (!searchText.Equals(previousText, StringComparison.Ordinal))
            {
                scrollOffset = 0;
            }
        }

        private static void HandleScrolling(Rectangle panel)
        {
            // Intencionalmente vazio.
            // Algumas versoes do tModLoader nao possuem o mesmo campo de roda do mouse.
            // Para manter compatibilidade, a janela usa botoes de pagina em vez da roda do mouse.
        }

        private static void HandleClick(Rectangle panel)
        {
            Rectangle closeButton = GetCloseButtonRectangle(panel);
            if (closeButton.Contains(Main.mouseX, Main.mouseY))
            {
                interfaceOpen = false;
                searchFocused = false;
                SoundEngine.PlaySound(SoundID.MenuOpen);
                return;
            }

            if (GetSearchClearButtonRectangle(panel).Contains(Main.mouseX, Main.mouseY))
            {
                searchText = string.Empty;
                searchFocused = true;
                scrollOffset = 0;
                Main.clrInput();
                SoundEngine.PlaySound(SoundID.MenuOpen);
                return;
            }

            if (GetSearchBoxRectangle(panel).Contains(Main.mouseX, Main.mouseY))
            {
                searchFocused = true;
                Main.clrInput();
                SoundEngine.PlaySound(SoundID.MenuOpen);
                return;
            }

            searchFocused = false;

            for (int i = 0; i < TabNames.Length; i++)
            {
                Rectangle tab = GetTabRectangle(panel, i);
                if (!tab.Contains(Main.mouseX, Main.mouseY))
                {
                    continue;
                }

                selectedTab = i;
                scrollOffset = 0;
                SoundEngine.PlaySound(SoundID.MenuOpen);
                return;
            }

            if (TryHandleScrollButton(panel))
            {
                return;
            }

            if (TryGetSlotNpc(panel, out NpcBanEntry entry))
            {
                ToggleNPCBan(entry);
            }
        }

        private static bool TryHandleScrollButton(Rectangle panel)
        {
            if (GetScrollUpButtonRectangle(panel).Contains(Main.mouseX, Main.mouseY))
            {
                MoveScroll(-GridColumns);
                return true;
            }

            if (GetScrollDownButtonRectangle(panel).Contains(Main.mouseX, Main.mouseY))
            {
                MoveScroll(GridColumns);
                return true;
            }

            return false;
        }

        private static void MoveScroll(int amount)
        {
            List<NpcBanEntry> entries = GetFilteredEntries();
            int maxScroll = Math.Max(0, entries.Count - VisibleSlots);

            scrollOffset = Clamp(scrollOffset + amount, 0, maxScroll);
            SoundEngine.PlaySound(SoundID.MenuOpen);
        }

        private static bool TryGetSlotNpc(Rectangle panel, out NpcBanEntry entry)
        {
            entry = default;

            Rectangle grid = GetGridRectangle(panel);
            if (!grid.Contains(Main.mouseX, Main.mouseY))
            {
                return false;
            }

            int localX = Main.mouseX - grid.X;
            int localY = Main.mouseY - grid.Y;
            int column = localX / CellSize;
            int row = localY / CellSize;

            if (column < 0 || column >= GridColumns || row < 0 || row >= GridRows)
            {
                return false;
            }

            int index = scrollOffset + row * GridColumns + column;
            List<NpcBanEntry> entries = GetFilteredEntries();

            if (index < 0 || index >= entries.Count)
            {
                return false;
            }

            entry = entries[index];
            return true;
        }

        private static void ToggleNPCBan(NpcBanEntry entry)
        {
            if (BannedNpcTypes.Contains(entry.NpcType))
            {
                BannedNpcTypes.Remove(entry.NpcType);
                Main.NewText($"{entry.DisplayName} can spawn again.", Color.LightGreen);
            }
            else
            {
                BannedNpcTypes.Add(entry.NpcType);
                Main.NewText($"{entry.DisplayName} spawn banned.", Color.IndianRed);
            }

            SoundEngine.PlaySound(SoundID.MenuOpen);
        }

        private static void DrawInterface(SpriteBatch spriteBatch)
        {
            EnsureNpcCache();
            hoverText = string.Empty;

            Rectangle panel = GetPanelRectangle();
            DrawPanel(spriteBatch, panel);
            DrawTabs(spriteBatch, panel);
            DrawSearchBox(spriteBatch, panel);
            DrawSlots(spriteBatch, panel);
            DrawScrollInfo(spriteBatch, panel);

            if (!string.IsNullOrEmpty(hoverText))
            {
                Utils.DrawBorderString(
                    spriteBatch,
                    hoverText,
                    new Vector2(Main.mouseX + 18, Main.mouseY + 16),
                    Color.White,
                    0.85f
                );
            }
        }

        private static void DrawPanel(SpriteBatch spriteBatch, Rectangle panel)
        {
            DrawBox(spriteBatch, panel, new Color(24, 18, 58, 235));
            DrawBorder(spriteBatch, panel, new Color(74, 68, 143));

            Utils.DrawBorderString(
                spriteBatch,
                "Dev NPC Spawn Ban",
                new Vector2(panel.X + 18, panel.Y + 14),
                Color.Gold,
                0.95f
            );

            Utils.DrawBorderString(
                spriteBatch,
                $"{BannedNpcTypes.Count} banned",
                new Vector2(panel.X + 300, panel.Y + 16),
                Color.LightCoral,
                0.78f
            );

            Rectangle closeButton = GetCloseButtonRectangle(panel);
            DrawBox(spriteBatch, closeButton, new Color(45, 37, 95));
            DrawBorder(spriteBatch, closeButton, Color.White);
            Utils.DrawBorderString(
                spriteBatch,
                "X",
                new Vector2(closeButton.X + 5, closeButton.Y + 1),
                Color.White,
                0.9f
            );
        }

        private static void DrawTabs(SpriteBatch spriteBatch, Rectangle panel)
        {
            for (int i = 0; i < TabNames.Length; i++)
            {
                Rectangle tab = GetTabRectangle(panel, i);
                bool selected = i == selectedTab;

                DrawBox(spriteBatch, tab, selected
                    ? new Color(70, 58, 130)
                    : new Color(34, 29, 82));

                DrawBorder(spriteBatch, tab, selected
                    ? Color.Gold
                    : new Color(77, 72, 142));

                Utils.DrawBorderString(
                    spriteBatch,
                    TabNames[i],
                    new Vector2(tab.X + 10, tab.Y + 5),
                    selected ? Color.White : Color.Silver,
                    0.72f
                );
            }
        }

        private static void DrawSearchBox(SpriteBatch spriteBatch, Rectangle panel)
        {
            Rectangle searchBox = GetSearchBoxRectangle(panel);
            Rectangle clearButton = GetSearchClearButtonRectangle(panel);

            DrawBox(spriteBatch, searchBox, searchFocused
                ? new Color(44, 42, 100)
                : new Color(30, 28, 78));

            DrawBorder(spriteBatch, searchBox, searchFocused
                ? Color.Gold
                : new Color(77, 72, 142));

            string visibleText = string.IsNullOrEmpty(searchText)
                ? "Search NPC..."
                : searchText;

            Color textColor = string.IsNullOrEmpty(searchText)
                ? Color.Gray
                : Color.White;

            if (searchFocused && Main.GameUpdateCount % 60 < 30)
            {
                visibleText += "|";
            }

            Utils.DrawBorderString(
                spriteBatch,
                visibleText,
                new Vector2(searchBox.X + 10, searchBox.Y + 6),
                textColor,
                0.72f
            );

            DrawBox(spriteBatch, clearButton, new Color(45, 37, 95));
            DrawBorder(spriteBatch, clearButton, new Color(77, 72, 142));
            Utils.DrawBorderString(
                spriteBatch,
                "x",
                new Vector2(clearButton.X + 8, clearButton.Y + 3),
                Color.White,
                0.72f
            );
        }

        private static void DrawSlots(SpriteBatch spriteBatch, Rectangle panel)
        {
            Rectangle grid = GetGridRectangle(panel);
            List<NpcBanEntry> entries = GetFilteredEntries();
            int maxScroll = Math.Max(0, entries.Count - VisibleSlots);
            scrollOffset = Clamp(scrollOffset, 0, maxScroll);

            for (int i = 0; i < VisibleSlots; i++)
            {
                int column = i % GridColumns;
                int row = i / GridColumns;
                int index = scrollOffset + i;

                Rectangle cell = new Rectangle(
                    grid.X + column * CellSize,
                    grid.Y + row * CellSize,
                    SlotSize,
                    SlotSize
                );

                DrawBox(spriteBatch, cell, new Color(50, 67, 145));
                DrawBorder(spriteBatch, cell, new Color(31, 25, 75));

                if (index >= entries.Count)
                {
                    continue;
                }

                NpcBanEntry entry = entries[index];
                bool banned = IsBanned(entry.NpcType);

                if (banned)
                {
                    DrawBox(spriteBatch, cell, new Color(120, 20, 35, 95));
                    DrawBorder(spriteBatch, cell, Color.IndianRed);
                }

                DrawNPCIcon(spriteBatch, entry.NpcType, cell);

                if (cell.Contains(Main.mouseX, Main.mouseY))
                {
                    hoverText = banned
                        ? $"{entry.DisplayName}\nClick to allow spawn"
                        : $"{entry.DisplayName}\nClick to ban spawn";

                    DrawBorder(spriteBatch, cell, Color.White);
                }
            }
        }

        private static void DrawNPCIcon(SpriteBatch spriteBatch, int npcType, Rectangle cell)
        {
            Texture2D texture = TextureAssets.Npc[npcType].Value;
            int frameCount = Math.Max(1, Main.npcFrameCount[npcType]);
            Rectangle source = new Rectangle(0, 0, texture.Width, texture.Height / frameCount);

            float scale = Math.Min(
                (cell.Width - 8f) / source.Width,
                (cell.Height - 8f) / source.Height
            );

            scale = Math.Min(scale, 1.25f);

            Vector2 position = new Vector2(
                cell.X + cell.Width / 2f,
                cell.Y + cell.Height / 2f
            );

            spriteBatch.Draw(
                texture,
                position,
                source,
                Color.White,
                0f,
                new Vector2(source.Width / 2f, source.Height / 2f),
                scale,
                SpriteEffects.None,
                0f
            );
        }

        private static void DrawScrollInfo(SpriteBatch spriteBatch, Rectangle panel)
        {
            List<NpcBanEntry> entries = GetFilteredEntries();
            int maxScroll = Math.Max(0, entries.Count - VisibleSlots);
            string text = maxScroll > 0
                ? $"Page: {scrollOffset + 1}-{Math.Min(scrollOffset + VisibleSlots, entries.Count)} / {entries.Count}"
                : $"{entries.Count} NPCs";

            Utils.DrawBorderString(
                spriteBatch,
                text,
                new Vector2(panel.X + 18, panel.Bottom - 28),
                Color.Silver,
                0.72f
            );

            if (maxScroll <= 0)
            {
                return;
            }

            Rectangle upButton = GetScrollUpButtonRectangle(panel);
            Rectangle downButton = GetScrollDownButtonRectangle(panel);

            DrawBox(spriteBatch, upButton, new Color(45, 37, 95));
            DrawBorder(spriteBatch, upButton, Color.Silver);
            Utils.DrawBorderString(
                spriteBatch,
                "^",
                new Vector2(upButton.X + 8, upButton.Y + 2),
                Color.White,
                0.8f
            );

            DrawBox(spriteBatch, downButton, new Color(45, 37, 95));
            DrawBorder(spriteBatch, downButton, Color.Silver);
            Utils.DrawBorderString(
                spriteBatch,
                "v",
                new Vector2(downButton.X + 8, downButton.Y + 2),
                Color.White,
                0.8f
            );
        }

        private static Rectangle GetPanelRectangle()
        {
            return new Rectangle(
                Main.screenWidth / 2 - PanelWidth / 2,
                Main.screenHeight / 2 - PanelHeight / 2,
                PanelWidth,
                PanelHeight
            );
        }

        private static Rectangle GetCloseButtonRectangle(Rectangle panel)
        {
            return new Rectangle(panel.Right - 32, panel.Y + 10, 22, 22);
        }

        private static Rectangle GetTabRectangle(Rectangle panel, int tabIndex)
        {
            return new Rectangle(panel.X + 16 + tabIndex * 82, panel.Y + 48, 76, 28);
        }

        private static Rectangle GetGridRectangle(Rectangle panel)
        {
            return new Rectangle(panel.X + 18, panel.Y + 118, GridColumns * CellSize, GridRows * CellSize);
        }

        private static Rectangle GetScrollUpButtonRectangle(Rectangle panel)
        {
            return new Rectangle(panel.Right - 58, panel.Y + 118, 28, 28);
        }

        private static Rectangle GetScrollDownButtonRectangle(Rectangle panel)
        {
            return new Rectangle(panel.Right - 58, panel.Y + 118 + GridRows * CellSize - 28, 28, 28);
        }

        private static Rectangle GetSearchBoxRectangle(Rectangle panel)
        {
            return new Rectangle(panel.X + 18, panel.Y + 82, 330, 28);
        }

        private static Rectangle GetSearchClearButtonRectangle(Rectangle panel)
        {
            return new Rectangle(panel.X + 356, panel.Y + 82, 28, 28);
        }

        private static void DrawBox(SpriteBatch spriteBatch, Rectangle rectangle, Color color)
        {
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, rectangle, color);
        }

        private static void DrawBorder(SpriteBatch spriteBatch, Rectangle rectangle, Color color)
        {
            DrawBox(spriteBatch, new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, 1), color);
            DrawBox(spriteBatch, new Rectangle(rectangle.X, rectangle.Bottom - 1, rectangle.Width, 1), color);
            DrawBox(spriteBatch, new Rectangle(rectangle.X, rectangle.Y, 1, rectangle.Height), color);
            DrawBox(spriteBatch, new Rectangle(rectangle.Right - 1, rectangle.Y, 1, rectangle.Height), color);
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }

        private readonly struct NpcBanEntry
        {
            public readonly int NpcType;
            public readonly string DisplayName;
            public readonly bool IsModNPC;
            public readonly bool IsBoss;

            public NpcBanEntry(int npcType, string displayName, bool isModNPC, bool isBoss)
            {
                NpcType = npcType;
                DisplayName = displayName;
                IsModNPC = isModNPC;
                IsBoss = isBoss;
            }
        }
    }
}

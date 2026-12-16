using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace Pelolelo.Systems
{
    public class LorePageSystem : ModSystem
    {
        private const int PageWidth = 650;
        private const int PageHeight = 430;
        private const int TextPadding = 54;
        private const float TitleScale = 0.9f;
        private const float BodyScale = 0.78f;
        private const int VisibleLineCount = 15;

        private static bool pageOpen;
        private static bool previousMouseLeft;
        private static int scrollLine;
        private static string activeTitle = "";
        private static string activeText = "";

        public static void Open(string title, string text)
        {
            activeTitle = title ?? "";
            activeText = text ?? "";
            scrollLine = 0;
            pageOpen = true;
            SoundEngine.PlaySound(SoundID.MenuOpen);
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (!pageOpen || Main.netMode == NetmodeID.Server)
            {
                previousMouseLeft = Main.mouseLeft;
                return;
            }

            Rectangle page = GetPageRectangle();
            if (page.Contains(Main.mouseX, Main.mouseY))
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            if (Main.mouseLeft && !previousMouseLeft)
            {
                HandleClick(page);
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
                    "Pelolelo: Lore Page",
                    delegate
                    {
                        if (pageOpen && Main.netMode != NetmodeID.Server)
                        {
                            DrawLorePage(Main.spriteBatch);
                        }

                        return true;
                    },
                    InterfaceScaleType.UI
                )
            );
        }

        public override void OnWorldUnload()
        {
            ClosePage();
        }

        public override void Unload()
        {
            ClosePage();
        }

        private static void HandleClick(Rectangle page)
        {
            if (GetCloseButtonRectangle(page).Contains(Main.mouseX, Main.mouseY))
            {
                ClosePage();
                SoundEngine.PlaySound(SoundID.MenuOpen);
                return;
            }

            List<string> lines = GetWrappedLoreLines();
            int maxScroll = Math.Max(0, lines.Count - VisibleLineCount);

            if (GetScrollUpButtonRectangle(page).Contains(Main.mouseX, Main.mouseY))
            {
                scrollLine = Clamp(scrollLine - 1, 0, maxScroll);
                SoundEngine.PlaySound(SoundID.MenuOpen);
                return;
            }

            if (GetScrollDownButtonRectangle(page).Contains(Main.mouseX, Main.mouseY))
            {
                scrollLine = Clamp(scrollLine + 1, 0, maxScroll);
                SoundEngine.PlaySound(SoundID.MenuOpen);
            }
        }

        private static void ClosePage()
        {
            pageOpen = false;
            previousMouseLeft = false;
            scrollLine = 0;
            activeTitle = "";
            activeText = "";
        }

        private static void DrawLorePage(SpriteBatch spriteBatch)
        {
            Rectangle page = GetPageRectangle();

            DrawShadow(spriteBatch, page);
            DrawParchment(spriteBatch, page);
            DrawLoreText(spriteBatch, page);
            DrawCloseButton(spriteBatch, page);
            DrawScrollButtons(spriteBatch, page);
        }

        private static void DrawShadow(SpriteBatch spriteBatch, Rectangle page)
        {
            DrawBox(spriteBatch, new Rectangle(page.X + 12, page.Y + 14, page.Width, page.Height), new Color(0, 0, 0, 110));
        }

        private static void DrawParchment(SpriteBatch spriteBatch, Rectangle page)
        {
            DrawBox(spriteBatch, page, new Color(166, 114, 58));
            DrawBox(spriteBatch, new Rectangle(page.X + 5, page.Y + 5, page.Width - 10, page.Height - 10), new Color(219, 183, 116));
            DrawBox(spriteBatch, new Rectangle(page.X + 13, page.Y + 13, page.Width - 26, page.Height - 26), new Color(241, 220, 166));
            DrawBox(spriteBatch, new Rectangle(page.X + 30, page.Y + 30, page.Width - 60, page.Height - 60), new Color(236, 213, 154));

            DrawUnevenEdges(spriteBatch, page);
            DrawPaperTexture(spriteBatch, page);

            DrawBox(spriteBatch, new Rectangle(page.X, page.Y, page.Width, 3), new Color(87, 56, 29));
            DrawBox(spriteBatch, new Rectangle(page.X, page.Bottom - 3, page.Width, 3), new Color(87, 56, 29));
            DrawBox(spriteBatch, new Rectangle(page.X, page.Y, 3, page.Height), new Color(87, 56, 29));
            DrawBox(spriteBatch, new Rectangle(page.Right - 3, page.Y, 3, page.Height), new Color(87, 56, 29));
        }

        private static void DrawUnevenEdges(SpriteBatch spriteBatch, Rectangle page)
        {
            for (int i = 0; i < 18; i++)
            {
                int x = page.X + 8 + i * 35;
                int topOffset = (i % 3) * 2;
                int bottomOffset = ((i + 1) % 3) * 2;

                DrawBox(spriteBatch, new Rectangle(x, page.Y + topOffset, 22, 5), new Color(195, 159, 99));
                DrawBox(spriteBatch, new Rectangle(x + 10, page.Bottom - 5 - bottomOffset, 25, 5), new Color(169, 126, 76));
            }

            for (int i = 0; i < 11; i++)
            {
                int y = page.Y + 14 + i * 36;
                int leftOffset = (i % 2) * 2;
                int rightOffset = ((i + 1) % 2) * 2;

                DrawBox(spriteBatch, new Rectangle(page.X + leftOffset, y, 5, 22), new Color(191, 151, 92));
                DrawBox(spriteBatch, new Rectangle(page.Right - 5 - rightOffset, y + 8, 5, 24), new Color(175, 132, 78));
            }
        }

        private static void DrawPaperTexture(SpriteBatch spriteBatch, Rectangle page)
        {
            Color softLight = new Color(255, 236, 181, 18);
            Color softShadow = new Color(105, 65, 31, 20);

            DrawBox(spriteBatch, new Rectangle(page.X + 62, page.Y + 82, 190, 18), softLight);
            DrawBox(spriteBatch, new Rectangle(page.Right - 275, page.Y + 116, 170, 16), softLight);
            DrawBox(spriteBatch, new Rectangle(page.X + 98, page.Bottom - 118, 210, 16), softLight);
            DrawBox(spriteBatch, new Rectangle(page.Right - 250, page.Bottom - 140, 150, 14), softLight);

            DrawBox(spriteBatch, new Rectangle(page.X + 78, page.Y + 154, page.Width - 156, 1), softShadow);
            DrawBox(spriteBatch, new Rectangle(page.X + 118, page.Bottom - 146, page.Width - 236, 1), softShadow);
            DrawBox(spriteBatch, new Rectangle(page.X + 164, page.Y + 62, 1, page.Height - 124), softShadow);
            DrawBox(spriteBatch, new Rectangle(page.Right - 190, page.Y + 92, 1, page.Height - 170), softShadow);
        }

        private static void DrawLoreText(SpriteBatch spriteBatch, Rectangle page)
        {
            Vector2 textPosition = new Vector2(page.X + TextPadding, page.Y + TextPadding);

            if (!string.IsNullOrWhiteSpace(activeTitle))
            {
                Utils.DrawBorderString(spriteBatch, activeTitle, textPosition, new Color(82, 48, 20), TitleScale);
                textPosition.Y += 38;
            }

            List<string> lines = GetWrappedLoreLines();
            int maxScroll = Math.Max(0, lines.Count - VisibleLineCount);
            scrollLine = Clamp(scrollLine, 0, maxScroll);

            int lastLine = Math.Min(lines.Count, scrollLine + VisibleLineCount);
            for (int i = scrollLine; i < lastLine; i++)
            {
                Utils.DrawBorderString(
                    spriteBatch,
                    lines[i],
                    textPosition,
                    new Color(65, 41, 22),
                    BodyScale
                );

                textPosition.Y += 22;
            }
        }

        private static void DrawCloseButton(SpriteBatch spriteBatch, Rectangle page)
        {
            Rectangle closeButton = GetCloseButtonRectangle(page);
            DrawBox(spriteBatch, closeButton, new Color(122, 82, 43));
            DrawBox(spriteBatch, new Rectangle(closeButton.X + 2, closeButton.Y + 2, closeButton.Width - 4, closeButton.Height - 4), new Color(225, 197, 128));
            Utils.DrawBorderString(spriteBatch, "X", new Vector2(closeButton.X + 7, closeButton.Y + 3), new Color(77, 45, 23), 0.8f);
        }

        private static void DrawScrollButtons(SpriteBatch spriteBatch, Rectangle page)
        {
            List<string> lines = GetWrappedLoreLines();
            if (lines.Count <= VisibleLineCount)
            {
                return;
            }

            DrawSmallButton(spriteBatch, GetScrollUpButtonRectangle(page), "^");
            DrawSmallButton(spriteBatch, GetScrollDownButtonRectangle(page), "v");
        }

        private static void DrawSmallButton(SpriteBatch spriteBatch, Rectangle button, string text)
        {
            DrawBox(spriteBatch, button, new Color(122, 82, 43));
            DrawBox(spriteBatch, new Rectangle(button.X + 2, button.Y + 2, button.Width - 4, button.Height - 4), new Color(225, 197, 128));
            Utils.DrawBorderString(spriteBatch, text, new Vector2(button.X + 8, button.Y + 2), new Color(77, 45, 23), 0.8f);
        }

        private static List<string> GetWrappedLoreLines()
        {
            return WrapText(activeText, PageWidth - TextPadding * 2, BodyScale);
        }

        private static List<string> WrapText(string text, float maxWidth, float scale)
        {
            List<string> lines = new List<string>();
            if (string.IsNullOrWhiteSpace(text))
            {
                return lines;
            }

            string normalizedText = text.Replace("\r", "");
            string[] paragraphs = normalizedText.Split('\n');

            foreach (string paragraph in paragraphs)
            {
                if (string.IsNullOrWhiteSpace(paragraph))
                {
                    lines.Add("");
                    continue;
                }

                string currentLine = "";
                string[] words = paragraph.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string word in words)
                {
                    string testLine = string.IsNullOrEmpty(currentLine)
                        ? word
                        : currentLine + " " + word;

                    float width = FontAssets.MouseText.Value.MeasureString(testLine).X * scale;
                    if (width <= maxWidth)
                    {
                        currentLine = testLine;
                        continue;
                    }

                    if (!string.IsNullOrEmpty(currentLine))
                    {
                        lines.Add(currentLine);
                    }

                    currentLine = word;
                }

                if (!string.IsNullOrEmpty(currentLine))
                {
                    lines.Add(currentLine);
                }
            }

            return lines;
        }

        private static Rectangle GetPageRectangle()
        {
            return new Rectangle(
                Main.screenWidth / 2 - PageWidth / 2,
                Main.screenHeight / 2 - PageHeight / 2,
                PageWidth,
                PageHeight
            );
        }

        private static Rectangle GetCloseButtonRectangle(Rectangle page)
        {
            return new Rectangle(page.Right - 42, page.Y + 14, 28, 28);
        }

        private static Rectangle GetScrollUpButtonRectangle(Rectangle page)
        {
            return new Rectangle(page.Right - 42, page.Y + 60, 28, 28);
        }

        private static Rectangle GetScrollDownButtonRectangle(Rectangle page)
        {
            return new Rectangle(page.Right - 42, page.Bottom - 88, 28, 28);
        }

        private static void DrawBox(SpriteBatch spriteBatch, Rectangle rectangle, Color color)
        {
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, rectangle, color);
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
    }
}

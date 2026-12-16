using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Pelolelo.Common.GlobalItems
{
    public class VirelithInventoryItemGlow : GlobalItem
    {
        private static readonly Vector2[] InventoryOutlineOffsets =
        {
            new Vector2(1f, 0f),
            new Vector2(-1f, 0f),
            new Vector2(0f, 1f),
            new Vector2(0f, -1f),
            new Vector2(0.7f, 0.7f),
            new Vector2(-0.7f, 0.7f),
            new Vector2(0.7f, -0.7f),
            new Vector2(-0.7f, -0.7f)
        };

        public override bool PreDrawInInventory(
            Item item,
            SpriteBatch spriteBatch,
            Vector2 position,
            Rectangle frame,
            Color drawColor,
            Color itemColor,
            Vector2 origin,
            float scale)
        {
            if (!TryGetInventoryStyle(item, out InventoryStyle style))
            {
                return true;
            }

            Texture2D texture = TextureAssets.Item[item.type].Value;
            Vector2 drawOrigin = new Vector2(frame.Width / 2f, frame.Height / 2f);
            float drawScale = scale * style.Scale;

            // This hook runs only when tModLoader draws the item icon inside inventory slots.
            // The colored copies behind the item work like a readable outline for dark sprites.
            for (int i = 0; i < InventoryOutlineOffsets.Length; i++)
            {
                Vector2 offset = InventoryOutlineOffsets[i] * style.OutlineSize * scale;

                spriteBatch.Draw(
                    texture,
                    position + offset,
                    frame,
                    style.OutlineColor,
                    0f,
                    drawOrigin,
                    drawScale,
                    SpriteEffects.None,
                    0f
                );
            }

            spriteBatch.Draw(
                texture,
                position,
                frame,
                style.TintColor,
                0f,
                drawOrigin,
                drawScale,
                SpriteEffects.None,
                0f
            );

            return false;
        }

        private static bool TryGetInventoryStyle(Item item, out InventoryStyle style)
        {
            string itemName = item.ModItem?.Name ?? string.Empty;

            switch (itemName)
            {
                case "LivingBarkBlade":
                    style = new InventoryStyle(
                        scale: 1f,
                        outlineSize: 1.2f,
                        outlineColor: new Color(120, 210, 95, 120),
                        tintColor: Color.White
                    );
                    return true;

                case "RootDagger":
                    style = new InventoryStyle(
                        scale: 1f,
                        outlineSize: 1.2f,
                        outlineColor: new Color(125, 220, 110, 120),
                        tintColor: Color.White
                    );
                    return true;

                case "LivingBark":
                case "LivingBarkBow":
                case "SapWand":
                case "LivingBarkHelmet":
                case "LivingBarkChestplate":
                case "LivingBarkLeggings":
                    style = new InventoryStyle(
                        scale: 1f,
                        outlineSize: 1.15f,
                        outlineColor: new Color(105, 185, 85, 105),
                        tintColor: Color.White
                    );
                    return true;

                case "CosmicCataclysm":
                case "EssenceOfTheGalaxy":
                    style = new InventoryStyle(
                        scale: 1.03f,
                        outlineSize: 1.5f,
                        outlineColor: new Color(190, 120, 255, 145),
                        tintColor: Color.White
                    );
                    return true;

                default:
                    style = default;
                    return false;
            }
        }

        private readonly struct InventoryStyle
        {
            public InventoryStyle(float scale, float outlineSize, Color outlineColor, Color tintColor)
            {
                Scale = scale;
                OutlineSize = outlineSize;
                OutlineColor = outlineColor;
                TintColor = tintColor;
            }

            public readonly float Scale;
            public readonly float OutlineSize;
            public readonly Color OutlineColor;
            public readonly Color TintColor;
        }
    }
}

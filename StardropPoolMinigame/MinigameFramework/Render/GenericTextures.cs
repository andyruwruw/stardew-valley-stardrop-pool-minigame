using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using MinigameFramework.Constants;
using MinigameFramework.Utilities;
using static MinigameFramework.Constants.GenericTextureConstants;

namespace MinigameFramework.Render
{
    class GenericTextures
    {
        /// <summary>
        /// References to tilesets.
        /// </summary>
        public class Tileset
        {
            public static Texture2D? Default;
        }

        /// <summary>
        /// Loads tilesheets.
        /// </summary>
        public static void LoadTextures()
        {
            if (Tileset.Default != null)
            {
                return;
            }

            Logger.Debug("MinigameFramework: Loading Tilesets");

            Tileset.Default = Game1.content.Load<Texture2D>("Minigames\\MinigameFramework");
        }

        /// <summary>
        /// Retrives font <see cref="Entities.Character"/> texture based on character
        /// </summary>
        /// <param name="orientation">Character to retrieve></param>
        /// <returns>Custom font texture</returns>
        public static Rectangle GetCharacterBoundsFromChar(char character)
        {
            if (GenericTextureConstants.Characters.Bounds.TryGetValue(character, out Rectangle bounds))
            {
                return bounds;
            }

            // Unknown glyphs show as a question mark so missing characters are visible.
            return GenericTextureConstants.Characters.Bounds['?'];
        }
        
        /// <summary>
        /// Retrieves the center of the screen.
        /// </summary>
        public static Vector2 GetMinigameScreenCenter() {
            return new Vector2(
                GenericRenderConstants.MinigameScreen.Width / 2,
                GenericRenderConstants.MinigameScreen.Height / 2
            );
        }
    }
}

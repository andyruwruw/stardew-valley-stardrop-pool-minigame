using StardewValley;

namespace MinigameFramework.Constants
{
    static class GenericRenderConstants
    {
        /// <summary>
        /// Tile size on tile sheet.
        /// </summary>
        public const int TileSize = 16;

        /// <summary>Dimensions of the minigame window.</summary>
        public static class MinigameScreen
        {
            /// <summary>The height of the minigame window.</summary>
            public const int Height = 224;

            /// <summary>The width of the minigame window.</summary>
            public const int Width = 400;
        }

        /// <summary><see cref="Character"/> Font related render constants.</summary>
        public static class Font
        {
            /// <summary>Height of each <see cref="Character"/>.</summary>
            public const int CharacterHeight = 13;

            /// <summary>Spacing between lines</summary>
            public const int LineSpacing = 3;

            /// <summary>Space between each <see cref="Character"/>.</summary>
            public const int SpaceBetweenCharacters = 1;

            /// <summary>Space between each <see cref="Character"/> on tilesheet.</summary>
            public const int SpaceBetweenCharactersOnTileset = 1;

            /// <summary>Width of a space <see cref="Character"/>.</summary>
            public const int SpaceWidth = 4;

            /// <summary>
            /// Amount to offset characters in the Y direction to account for
            /// <see href="https://en.wikipedia.org/wiki/Descender">descenders</see>.
            /// </summary>
            public const int YOffset = -1;
        }
    }
}

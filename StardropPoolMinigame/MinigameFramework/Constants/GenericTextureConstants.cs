using Microsoft.Xna.Framework;
using MinigameFramework.Enums;
using StardewValley.Objects;
using StardewValley;
using static MinigameFramework.Constants.GenericTextureConstants.Portrait;

namespace MinigameFramework.Constants
{
    /// <summary>
    /// Locations of textures.
    /// </summary>
    static class GenericTextureConstants
    {
        /// <summary>
        /// Bounds for all font <see cref="Entities.UI.Text.Character">Characters</see>.
        /// </summary>
        /// <remarks>
        /// Glyphs sit in rows on the framework tileset, read left to right, each <see cref="GenericRenderConstants.Font.CharacterHeight"/>
        /// tall and separated by <see cref="GenericRenderConstants.Font.SpaceBetweenCharactersOnTileset"/>.
        /// </remarks>
        public static class Characters
        {
            /// <summary>
            /// Glyphs per tileset row with the width of each glyph.
            /// </summary>
            private static readonly (string Glyphs, int[] Widths)[] Rows =
            {
                ("aAbBcCdDeEfFgGhHiIj", new[] { 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 5, 7, 7, 7, 7, 7, 2, 6, 4 }),
                ("JkKlLmMnNoOpPqQrRsS", new[] { 7, 6, 7, 2, 7, 7, 7, 6, 7, 7, 7, 7, 7, 7, 7, 5, 7, 7, 7 }),
                ("tTuUvVwWxXyYzZ.,!?':à", new[] { 5, 6, 7, 7, 7, 7, 7, 7, 7, 7, 7, 6, 7, 7, 2, 3, 2, 6, 2, 2, 7 }),
                ("ÀáÁâÂäÄæÆçÇéÉèÈêÊ", new[] { 7, 7, 7, 7, 7, 7, 7, 12, 11, 7, 7, 7, 7, 7, 7, 7, 7 }),
                ("ëËìÌíÍîÎïÏóÓòÒôÔöÖœ", new[] { 7, 7, 2, 6, 2, 6, 3, 6, 4, 6, 7, 7, 7, 7, 7, 7, 7, 7, 12 }),
                ("ŒúÚùÙûÛüÜÿŸßñÑ¿", new[] { 12, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 6 }),
            };

            /// <summary>
            /// Bounds of every glyph on the tileset.
            /// </summary>
            public static readonly IReadOnlyDictionary<char, Rectangle> Bounds = BuildBounds();

            /// <summary>
            /// Walks <see cref="Rows"/> to compute each glyph's bounds.
            /// </summary>
            private static Dictionary<char, Rectangle> BuildBounds()
            {
                Dictionary<char, Rectangle> bounds = new Dictionary<char, Rectangle>();

                for (int row = 0; row < Rows.Length; row++)
                {
                    int x = 0;

                    for (int index = 0; index < Rows[row].Glyphs.Length; index++)
                    {
                        int width = Rows[row].Widths[index];

                        bounds[Rows[row].Glyphs[index]] = new Rectangle(
                            x,
                            row * GenericRenderConstants.Font.CharacterHeight,
                            width,
                            GenericRenderConstants.Font.CharacterHeight
                        );

                        x += width + GenericRenderConstants.Font.SpaceBetweenCharactersOnTileset;
                    }
                }

                return bounds;
            }
        }

        /// <summary>
        /// Static <see cref="Microsoft.Xna.Framework.Color"/> values
        /// </summary>
        public static class Color
        {
            public static class Shader
            {
                public static readonly Microsoft.Xna.Framework.Color Shadow = new Microsoft.Xna.Framework.Color(
                    0,
                    0,
                    0,
                    100
                );

                public static readonly Microsoft.Xna.Framework.Color Shadowed = new Microsoft.Xna.Framework.Color(
                    50,
                    50,
                    50
                );
            }

            public static class Solid
            {
                public static readonly Microsoft.Xna.Framework.Color Background = new Microsoft.Xna.Framework.Color(
                    0.01f,
                    0.01f,
                    0.01f
                );

                public static readonly Microsoft.Xna.Framework.Color Disabled = new Microsoft.Xna.Framework.Color(
                    50,
                    50,
                    5
                );

                public static readonly Microsoft.Xna.Framework.Color HoverAccent = new Microsoft.Xna.Framework.Color(
                    255,
                    217,
                    104
                );

                public static readonly Microsoft.Xna.Framework.Color Margin = new Microsoft.Xna.Framework.Color(
                    5,
                    3,
                    4
                );
            }
        }

        /// <summary>
        /// Bounds for all <see cref="Entities.Portrait"/> characters and emotions
        /// </summary>
        public static class Portrait
        {
            /// <summary>
            /// Size of portraits generally.
            /// </summary>
            public const int Size = GenericRenderConstants.TileSize * 4;

            public static readonly IDictionary<PortraitEmotion, int> Abigail = new Dictionary<PortraitEmotion, int>()
            {
                { PortraitEmotion.Default, 0},
                { PortraitEmotion.Laugh, 1},
                { PortraitEmotion.Sad, 2},
                { PortraitEmotion.Devious, 3},
                { PortraitEmotion.Blush, 4},
                { PortraitEmotion.Glare, 5},
                { PortraitEmotion.StraightFace, 6},
                { PortraitEmotion.StraightFace2, 8},
                { PortraitEmotion.StraightFace3, 9},
                { PortraitEmotion.Shock, 7},
                { PortraitEmotion.Football, 4},
                { PortraitEmotion.Determined, 5},
                { PortraitEmotion.Eating, 9},
                { PortraitEmotion.Hazmat, 0},
                { PortraitEmotion.Religious, 1},
                { PortraitEmotion.Mocking, 1},
                { PortraitEmotion.Music, 1},
                { PortraitEmotion.Phone, 0},
                { PortraitEmotion.Notes, 3},
                { PortraitEmotion.Tired, 3},
                { PortraitEmotion.Embarassed, 7},
                { PortraitEmotion.PassedOut, 0},
                { PortraitEmotion.Chicken, 1},
                { PortraitEmotion.Powerful, 3},
            };

            public static readonly IDictionary<PortraitEmotion, int> Gus = new Dictionary<PortraitEmotion, int>()
            {
                { PortraitEmotion.Default, 0},
                { PortraitEmotion.Laugh, 1},
                { PortraitEmotion.Sad, 2},
                { PortraitEmotion.Devious, 3},
                { PortraitEmotion.Blush, 2},
                { PortraitEmotion.Glare, 3},
                { PortraitEmotion.StraightFace, 3},
                { PortraitEmotion.StraightFace2, 3},
                { PortraitEmotion.StraightFace3, 3},
                { PortraitEmotion.Shock, 3},
                { PortraitEmotion.Football, 1},
                { PortraitEmotion.Determined, 3},
                { PortraitEmotion.Eating, 1},
                { PortraitEmotion.Hazmat, 0},
                { PortraitEmotion.Religious, 0},
                { PortraitEmotion.Mocking, 1},
                { PortraitEmotion.Music, 0},
                { PortraitEmotion.Phone, 0},
                { PortraitEmotion.Notes, 2},
                { PortraitEmotion.Tired, 2},
                { PortraitEmotion.Embarassed, 2},
                { PortraitEmotion.PassedOut, 2},
                { PortraitEmotion.Chicken, 1},
                { PortraitEmotion.Powerful, 3},
            };

            public static readonly IDictionary<PortraitEmotion, int> Sam = new Dictionary<PortraitEmotion, int>()
            {
                { PortraitEmotion.Default, 0},
                { PortraitEmotion.Laugh, 1},
                { PortraitEmotion.Sad, 2},
                { PortraitEmotion.Devious, 3},
                { PortraitEmotion.Blush, 4},
                { PortraitEmotion.Glare, 5},
                { PortraitEmotion.StraightFace, 7},
                { PortraitEmotion.StraightFace2, 7},
                { PortraitEmotion.StraightFace3, 7},
                { PortraitEmotion.Shock, 8},
                { PortraitEmotion.Football, 0},
                { PortraitEmotion.Determined, 3},
                { PortraitEmotion.Eating, 1},
                { PortraitEmotion.Hazmat, 0},
                { PortraitEmotion.Religious, 1},
                { PortraitEmotion.Mocking, 1},
                { PortraitEmotion.Music, 1},
                { PortraitEmotion.Phone, 0},
                { PortraitEmotion.Notes, 6},
                { PortraitEmotion.Tired, 9},
                { PortraitEmotion.Embarassed, 10},
                { PortraitEmotion.PassedOut, 9},
                { PortraitEmotion.Chicken, 1},
                { PortraitEmotion.Powerful, 11},
            };

            public static readonly IDictionary<PortraitEmotion, int> Sebastian = new Dictionary<PortraitEmotion, int>()
            {
                { PortraitEmotion.Default, 0},
                { PortraitEmotion.Laugh, 1},
                { PortraitEmotion.Sad, 2},
                { PortraitEmotion.Devious, 3},
                { PortraitEmotion.Blush, 4},
                { PortraitEmotion.Glare, 5},
                { PortraitEmotion.StraightFace, 6},
                { PortraitEmotion.StraightFace2, 7},
                { PortraitEmotion.StraightFace3, 7},
                { PortraitEmotion.Shock, 5},
                { PortraitEmotion.Football, 1},
                { PortraitEmotion.Determined, 5},
                { PortraitEmotion.Eating, 1},
                { PortraitEmotion.Hazmat, 0},
                { PortraitEmotion.Religious, 1},
                { PortraitEmotion.Mocking, 1},
                { PortraitEmotion.Music, 1},
                { PortraitEmotion.Phone, 0},
                { PortraitEmotion.Notes, 2},
                { PortraitEmotion.Tired, 2},
                { PortraitEmotion.Embarassed, 2},
                { PortraitEmotion.PassedOut, 2},
                { PortraitEmotion.Chicken, 1},
                { PortraitEmotion.Powerful, 3},
            };
        }
    }
}

using Microsoft.Xna.Framework;
using MinigameFramework.Constants;

namespace StardropPool.Constants
{
    /// <summary>
    /// Locations of textures.
    /// </summary>
    static class TextureConstants
    {
        public static readonly Rectangle BarShelves = new Rectangle(
            0,
            0,
            GenericRenderConstants.TileSize * 25,
            GenericRenderConstants.TileSize * 8
        );

        public static readonly Rectangle FloorTiles = new Rectangle(
            GenericRenderConstants.TileSize * 16,
            GenericRenderConstants.TileSize * 8,
            GenericRenderConstants.TileSize * 4,
            GenericRenderConstants.TileSize * 4
        );

        public static readonly Rectangle GameTitle = new Rectangle(
            0,
            GenericRenderConstants.TileSize * 8,
            GenericRenderConstants.TileSize * 8,
            GenericRenderConstants.TileSize * 5
        );

        public static readonly Rectangle PortraitRays = new Rectangle(
            0,
            GenericRenderConstants.TileSize * 8,
            GenericRenderConstants.TileSize * 17,
            GenericRenderConstants.TileSize * 4
        );

        /// <summary>
        /// Bounds for all <see cref="Entities.Ball"/> components
        /// </summary>
        public static class Ball
        {
            public static readonly Rectangle Highlight = new Rectangle(
                GenericRenderConstants.TileSize * 23,
                GenericRenderConstants.TileSize * 11,
                GenericRenderConstants.TileSize,
                GenericRenderConstants.TileSize
            );

            public static readonly Rectangle Shadow = new Rectangle(
                GenericRenderConstants.TileSize * 24,
                GenericRenderConstants.TileSize * 10,
                GenericRenderConstants.TileSize,
                GenericRenderConstants.TileSize
            );

            public static class Base
            {
                public static readonly Rectangle Black = new Rectangle(
                    GenericRenderConstants.TileSize * 23,
                    GenericRenderConstants.TileSize * 10,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle Blue = new Rectangle(
                    GenericRenderConstants.TileSize * 22,
                    GenericRenderConstants.TileSize * 9,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle Green = new Rectangle(
                    GenericRenderConstants.TileSize * 21,
                    GenericRenderConstants.TileSize * 10,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle Maroon = new Rectangle(
                    GenericRenderConstants.TileSize * 22,
                    GenericRenderConstants.TileSize * 10,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle Orange = new Rectangle(
                    GenericRenderConstants.TileSize * 20,
                    GenericRenderConstants.TileSize * 10,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle Purple = new Rectangle(
                    GenericRenderConstants.TileSize * 24,
                    GenericRenderConstants.TileSize * 9,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle Red = new Rectangle(
                    GenericRenderConstants.TileSize * 23,
                    GenericRenderConstants.TileSize * 9,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle White = new Rectangle(
                    GenericRenderConstants.TileSize * 20,
                    GenericRenderConstants.TileSize * 9,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle Yellow = new Rectangle(
                    GenericRenderConstants.TileSize * 21,
                    GenericRenderConstants.TileSize * 9,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );
            }

            public static class Core
            {
                public static readonly Rectangle CORE_0_0 = new Rectangle(
                    GenericRenderConstants.TileSize * 25,
                    GenericRenderConstants.TileSize * 3,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_0_30 = new Rectangle(
                    GenericRenderConstants.TileSize * 25,
                    GenericRenderConstants.TileSize * 2,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_0_60 = new Rectangle(
                    GenericRenderConstants.TileSize * 25,
                    GenericRenderConstants.TileSize * 1,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_0_90 = new Rectangle(
                    GenericRenderConstants.TileSize * 25,
                    GenericRenderConstants.TileSize * 0,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_0_N30 = new Rectangle(
                    GenericRenderConstants.TileSize * 25,
                    GenericRenderConstants.TileSize * 4,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_0_N60 = new Rectangle(
                    GenericRenderConstants.TileSize * 25,
                    GenericRenderConstants.TileSize * 5,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_120_0 = new Rectangle(
                    GenericRenderConstants.TileSize * 29,
                    GenericRenderConstants.TileSize * 3,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_120_30 = new Rectangle(
                    GenericRenderConstants.TileSize * 29,
                    GenericRenderConstants.TileSize * 2,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_120_N30 = new Rectangle(
                    GenericRenderConstants.TileSize * 29,
                    GenericRenderConstants.TileSize * 4,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_135_60 = new Rectangle(
                    GenericRenderConstants.TileSize * 28,
                    GenericRenderConstants.TileSize * 1,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_135_N60 = new Rectangle(
                    GenericRenderConstants.TileSize * 28,
                    GenericRenderConstants.TileSize * 5,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_150_0 = new Rectangle(
                    GenericRenderConstants.TileSize * 30,
                    GenericRenderConstants.TileSize * 3,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_150_30 = new Rectangle(
                    GenericRenderConstants.TileSize * 30,
                    GenericRenderConstants.TileSize * 2,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_150_N30 = new Rectangle(
                    GenericRenderConstants.TileSize * 30,
                    GenericRenderConstants.TileSize * 4,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_30_0 = new Rectangle(
                    GenericRenderConstants.TileSize * 26,
                    GenericRenderConstants.TileSize * 3,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_30_30 = new Rectangle(
                    GenericRenderConstants.TileSize * 26,
                    GenericRenderConstants.TileSize * 2,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_30_N30 = new Rectangle(
                    GenericRenderConstants.TileSize * 26,
                    GenericRenderConstants.TileSize * 4,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_45_60 = new Rectangle(
                    GenericRenderConstants.TileSize * 26,
                    GenericRenderConstants.TileSize * 1,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_45_N60 = new Rectangle(
                    GenericRenderConstants.TileSize * 26,
                    GenericRenderConstants.TileSize * 5,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_60_0 = new Rectangle(
                    GenericRenderConstants.TileSize * 27,
                    GenericRenderConstants.TileSize * 3,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_60_30 = new Rectangle(
                    GenericRenderConstants.TileSize * 27,
                    GenericRenderConstants.TileSize * 2,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_60_N30 = new Rectangle(
                    GenericRenderConstants.TileSize * 27,
                    GenericRenderConstants.TileSize * 4,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_90_0 = new Rectangle(
                    GenericRenderConstants.TileSize * 28,
                    GenericRenderConstants.TileSize * 3,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_90_30 = new Rectangle(
                    GenericRenderConstants.TileSize * 28,
                    GenericRenderConstants.TileSize * 2,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_90_60 = new Rectangle(
                    GenericRenderConstants.TileSize * 27,
                    GenericRenderConstants.TileSize * 1,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_90_N30 = new Rectangle(
                    GenericRenderConstants.TileSize * 28,
                    GenericRenderConstants.TileSize * 4,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle CORE_90_N60 = new Rectangle(
                    GenericRenderConstants.TileSize * 27,
                    GenericRenderConstants.TileSize * 5,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );
            }

            public static class Stripes
            {
                public static readonly Rectangle STRIPES_0_0 = new Rectangle(
                    GenericRenderConstants.TileSize * 25,
                    GenericRenderConstants.TileSize * 9,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle STRIPES_0_30 = new Rectangle(
                    GenericRenderConstants.TileSize * 25,
                    GenericRenderConstants.TileSize * 8,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle STRIPES_0_60 = new Rectangle(
                    GenericRenderConstants.TileSize * 25,
                    GenericRenderConstants.TileSize * 7,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle STRIPES_0_90 = new Rectangle(
                    GenericRenderConstants.TileSize * 25,
                    GenericRenderConstants.TileSize * 6,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle STRIPES_0_N30 = new Rectangle(
                    GenericRenderConstants.TileSize * 25,
                    GenericRenderConstants.TileSize * 10,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );

                public static readonly Rectangle STRIPES_0_N60 = new Rectangle(
                    GenericRenderConstants.TileSize * 25,
                    GenericRenderConstants.TileSize * 11,
                    GenericRenderConstants.TileSize,
                    GenericRenderConstants.TileSize
                );
            }
        }

        /// <summary>
        /// Bounds for <see cref="Entities.Cue"/>
        /// </summary>
        public static class Cue
        {
            public static readonly Rectangle Abigail = new Rectangle(GenericRenderConstants.TileSize * 8, GenericRenderConstants.TileSize * 11,
                GenericRenderConstants.TileSize * 8, GenericRenderConstants.TileSize);

            public static readonly Rectangle Basic = new Rectangle(GenericRenderConstants.TileSize * 8, GenericRenderConstants.TileSize * 8,
                GenericRenderConstants.TileSize * 8, GenericRenderConstants.TileSize);

            public static readonly Rectangle Gus = new Rectangle(GenericRenderConstants.TileSize * 8, GenericRenderConstants.TileSize * 12,
                GenericRenderConstants.TileSize * 8, GenericRenderConstants.TileSize);

            public static readonly Rectangle Sam = new Rectangle(GenericRenderConstants.TileSize * 8, GenericRenderConstants.TileSize * 9,
                GenericRenderConstants.TileSize * 8, GenericRenderConstants.TileSize);

            public static readonly Rectangle Sebastian = new Rectangle(GenericRenderConstants.TileSize * 8,
                GenericRenderConstants.TileSize * 10, GenericRenderConstants.TileSize * 8, GenericRenderConstants.TileSize);
        }

        /// <summary>
        /// Bounds for <see cref="Entities.Cursor"/>
        /// </summary>
        public static class Cursor
        {
            public static readonly Rectangle Default = new Rectangle(GenericRenderConstants.TileSize * 23, GenericRenderConstants.TileSize * 8,
                GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);

            public static readonly Rectangle Frame1 = new Rectangle(GenericRenderConstants.TileSize * 20, GenericRenderConstants.TileSize * 8,
                GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);

            public static readonly Rectangle Frame2 = new Rectangle(GenericRenderConstants.TileSize * 21, GenericRenderConstants.TileSize * 8,
                GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);

            public static readonly Rectangle Frame3 = new Rectangle(GenericRenderConstants.TileSize * 22, GenericRenderConstants.TileSize * 8,
                GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);
        }

        public static class Particle
        {
            public static class Glimmer
            {
                public static readonly Rectangle Frame1 = new Rectangle(GenericRenderConstants.TileSize * 20,
                    GenericRenderConstants.TileSize * 11, GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);

                public static readonly Rectangle Frame2 = new Rectangle(GenericRenderConstants.TileSize * 21,
                    GenericRenderConstants.TileSize * 11, GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);
            }

            public static class PurpleWhisp
            {
                public static readonly Rectangle Frame1 = new Rectangle(GenericRenderConstants.TileSize * 22,
                    GenericRenderConstants.TileSize * 12, GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);

                public static readonly Rectangle Frame2 = new Rectangle(GenericRenderConstants.TileSize * 23,
                    GenericRenderConstants.TileSize * 12, GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);

                public static readonly Rectangle Frame3 = new Rectangle(GenericRenderConstants.TileSize * 24,
                    GenericRenderConstants.TileSize * 12, GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);
            }

            public static class Spark
            {
                public static readonly Rectangle Frame1 = new Rectangle(GenericRenderConstants.TileSize * 19,
                    GenericRenderConstants.TileSize * 12, GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);

                public static readonly Rectangle Frame2 = new Rectangle(GenericRenderConstants.TileSize * 20,
                    GenericRenderConstants.TileSize * 12, GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);

                public static readonly Rectangle Frame3 = new Rectangle(GenericRenderConstants.TileSize * 21,
                    GenericRenderConstants.TileSize * 12, GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);
            }

            public static class Sparkle
            {
                public static readonly Rectangle Frame1 = new Rectangle(GenericRenderConstants.TileSize * 16,
                    GenericRenderConstants.TileSize * 12, GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);

                public static readonly Rectangle Frame2 = new Rectangle(GenericRenderConstants.TileSize * 17,
                    GenericRenderConstants.TileSize * 12, GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);

                public static readonly Rectangle Frame3 = new Rectangle(GenericRenderConstants.TileSize * 18,
                    GenericRenderConstants.TileSize * 12, GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);
            }
        }

        public static class PocketedBalls
        {
            public static readonly Rectangle BorderBox = new Rectangle(GenericRenderConstants.TileSize * 12,
                GenericRenderConstants.TileSize * 21, GenericRenderConstants.TileSize * 7, GenericRenderConstants.TileSize * 2);

            public static readonly Rectangle Supports = new Rectangle(GenericRenderConstants.TileSize * 24,
                GenericRenderConstants.TileSize * 8, GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);
        }

        /// <summary>
        /// Bounds for <see cref="Entities.PortraitFire"/>
        /// </summary>
        public static class PortraitFire
        {
            public static readonly Rectangle Frame1 = new Rectangle(GenericRenderConstants.TileSize * 12,
                GenericRenderConstants.TileSize * 17, GenericRenderConstants.TileSize * 4, GenericRenderConstants.TileSize * 4);

            public static readonly Rectangle Frame2 = new Rectangle(GenericRenderConstants.TileSize * 16,
                GenericRenderConstants.TileSize * 17, GenericRenderConstants.TileSize * 4, GenericRenderConstants.TileSize * 4);

            public static readonly Rectangle Frame3 = new Rectangle(GenericRenderConstants.TileSize * 20,
                GenericRenderConstants.TileSize * 17, GenericRenderConstants.TileSize * 4, GenericRenderConstants.TileSize * 4);

            public static readonly Rectangle Frame4 = new Rectangle(GenericRenderConstants.TileSize * 24,
                GenericRenderConstants.TileSize * 17, GenericRenderConstants.TileSize * 4, GenericRenderConstants.TileSize * 4);

            public static readonly Rectangle Frame5 = new Rectangle(GenericRenderConstants.TileSize * 28,
                GenericRenderConstants.TileSize * 17, GenericRenderConstants.TileSize * 4, GenericRenderConstants.TileSize * 4);

            public static readonly Rectangle Frame6 = new Rectangle(0, GenericRenderConstants.TileSize * 21,
                GenericRenderConstants.TileSize * 4, GenericRenderConstants.TileSize * 4);

            public static readonly Rectangle Frame7 = new Rectangle(GenericRenderConstants.TileSize * 4, GenericRenderConstants.TileSize * 21,
                GenericRenderConstants.TileSize * 4, GenericRenderConstants.TileSize * 4);

            public static readonly Rectangle Frame8 = new Rectangle(GenericRenderConstants.TileSize * 8, GenericRenderConstants.TileSize * 21,
                GenericRenderConstants.TileSize * 4, GenericRenderConstants.TileSize * 4);
        }

        /// <summary>
        /// Bounds for all <see cref="Entities.TableSegment"/> pieces
        /// </summary>
        public static class Table
        {
            public static readonly Rectangle Felt = new Rectangle(GenericRenderConstants.TileSize * 22, GenericRenderConstants.TileSize * 11,
                GenericRenderConstants.TileSize, GenericRenderConstants.TileSize);

            public static class Corner
            {
                public static class Back
                {
                    public static readonly Rectangle NorthEast = new Rectangle(0, GenericRenderConstants.TileSize * 19,
                        GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle NorthWest = new Rectangle(GenericRenderConstants.TileSize * 4,
                        GenericRenderConstants.TileSize * 19, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle SouthEast = new Rectangle(0, GenericRenderConstants.TileSize * 17,
                        GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle SouthWest = new Rectangle(GenericRenderConstants.TileSize * 4,
                        GenericRenderConstants.TileSize * 17, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);
                }

                public static class Front
                {
                    public static readonly Rectangle NorthEast = new Rectangle(GenericRenderConstants.TileSize * 2,
                        GenericRenderConstants.TileSize * 19, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle NorthWest = new Rectangle(GenericRenderConstants.TileSize * 6,
                        GenericRenderConstants.TileSize * 19, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle SouthEast = new Rectangle(GenericRenderConstants.TileSize * 2,
                        GenericRenderConstants.TileSize * 17, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle SouthWest = new Rectangle(GenericRenderConstants.TileSize * 6,
                        GenericRenderConstants.TileSize * 17, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);
                }
            }

            public static class Edge
            {
                public static class Back
                {
                    public static readonly Rectangle East = new Rectangle(GenericRenderConstants.TileSize * 4,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle North = new Rectangle(0, GenericRenderConstants.TileSize * 13,
                        GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle NorthEast = new Rectangle(GenericRenderConstants.TileSize * 28,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle NorthWest = new Rectangle(GenericRenderConstants.TileSize * 24,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle South = new Rectangle(0, GenericRenderConstants.TileSize * 15,
                        GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle SouthEast = new Rectangle(GenericRenderConstants.TileSize * 28,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle SouthWest = new Rectangle(GenericRenderConstants.TileSize * 24,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle West = new Rectangle(GenericRenderConstants.TileSize * 4,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);
                }

                public static class Front
                {
                    public static readonly Rectangle East = new Rectangle(GenericRenderConstants.TileSize * 6,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle North = new Rectangle(GenericRenderConstants.TileSize * 2,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle NorthEast = new Rectangle(GenericRenderConstants.TileSize * 30,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle NorthWest = new Rectangle(GenericRenderConstants.TileSize * 26,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle South = new Rectangle(GenericRenderConstants.TileSize * 2,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle SouthEast = new Rectangle(GenericRenderConstants.TileSize * 30,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle SouthWest = new Rectangle(GenericRenderConstants.TileSize * 26,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle West = new Rectangle(GenericRenderConstants.TileSize * 6,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);
                }
            }

            public static class Pocket
            {
                public static class Back
                {
                    public static readonly Rectangle East = new Rectangle(GenericRenderConstants.TileSize * 20,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle North = new Rectangle(GenericRenderConstants.TileSize * 16,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle NorthEast = new Rectangle(GenericRenderConstants.TileSize * 12,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle NorthWest = new Rectangle(GenericRenderConstants.TileSize * 8,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle South = new Rectangle(GenericRenderConstants.TileSize * 16,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle SouthEast = new Rectangle(GenericRenderConstants.TileSize * 12,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle SouthWest = new Rectangle(GenericRenderConstants.TileSize * 8,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle West = new Rectangle(GenericRenderConstants.TileSize * 20,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);
                }

                public static class Front
                {
                    public static readonly Rectangle East = new Rectangle(GenericRenderConstants.TileSize * 22,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle North = new Rectangle(GenericRenderConstants.TileSize * 18,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle NorthEast = new Rectangle(GenericRenderConstants.TileSize * 14,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle NorthWest = new Rectangle(GenericRenderConstants.TileSize * 10,
                        GenericRenderConstants.TileSize * 13, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle South = new Rectangle(GenericRenderConstants.TileSize * 18,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle SouthEast = new Rectangle(GenericRenderConstants.TileSize * 14,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle SouthWest = new Rectangle(GenericRenderConstants.TileSize * 10,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);

                    public static readonly Rectangle West = new Rectangle(GenericRenderConstants.TileSize * 22,
                        GenericRenderConstants.TileSize * 15, GenericRenderConstants.TileSize * 2, GenericRenderConstants.TileSize * 2);
                }
            }
        }
    }
}

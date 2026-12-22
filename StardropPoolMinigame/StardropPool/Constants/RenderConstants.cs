using MinigameFramework.Constants;

namespace StardropPool.Constants
{
    static class RenderConstants
    {
        public static class MainMenuScene
        {
            public static class Portraits
            {
                public static readonly float TopMargin = TextureConstants.BarShelves.Height - GenericTextureConstants.Portrait.Size;

                public const float Gap = GenericTextureConstants.Portrait.Size;
            }

            public static class Buttons
            {
                public static readonly float TopMargin = TextureConstants.BarShelves.Height + 12f;

                public const float Gap = 4f;

                public const float Height = GenericRenderConstants.Font.CharacterHeight + RenderConstants.MainMenuScene.Buttons.Gap;
            }

            public static class  GameTitle
            {
                public const float TopMargin = 6f;
            }
        }

        public static class Entities
        {
            public static class Ball
            {
                public const float MarginLeft = 1f;

                public const float MarginTop = 0f;
            }

            public static class BallButton
            {
                public const float InnerPadding = 12f;

                public const float LeftOffset = 4f;
            }

            public static class Particle
            {
                public static class Spark
                {
                    public const int FrameDuration = 4;

                    public const int Frames = 3;

                    public const float MarginLeft = 3f;

                    public const float MarginTop = 3f;
                }
            }

            public static class PortraitFire
            {
                public const int FrameDuration = 4;

                public const int Frames = 8;
            }

            public static class TableSegment
            {
                public const int AngledPocketBareEdgeLength = 6;

                public const int AngledPocketBorderOffset = 3;

                public const int Border = 10;

                public const int FlatPocketBareEdgeLength = 3;

                public const int FlatPocketBorderOffset = -2;

                public const int Lip = 5;

                public const int Margin = 3;

                public const int PassableLip = 2;

                public const int PocketAngledEdgeHeight = 3;

                public const int PocketRadius = 7;

                public const int UnpassableLip = 3;

                public const int SpaceToBounceableSurface = Margin + Border + UnpassableLip;

                public const int VerticalPocketStraightEdgeHeight = 2;
            }
        }
    }
}






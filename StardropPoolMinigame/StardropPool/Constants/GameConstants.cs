using MinigameFramework.Helpers;

namespace StardropPool.Constants
{
    static class GameConstants
    {
        /// <summary>
        /// Id reported to the game for this minigame.
        /// </summary>
        public const string MinigameId = "StardropPoolMinigame";

        public static class Ball
        {
            /// <summary>
            /// Momentum loss from bouncing off a wall.
            /// </summary>
            public const float BounceMomentumLossMultiplier = 1;

            /// <summary>
            /// Distance traveled between <see cref="MinigameFramework.Attributes.Orientation"/> updates.
            /// </summary>
            public const float DistanceToOrientationChange = 5;

            /// <summary>
            /// Amount of friction applied per 1 unit of distance traveled.
            /// </summary>
            public const float FrictionAcceleration = (float)-.005;

            /// <summary>
            /// Amount of acceleration halt applies.
            /// </summary>
            public const float HaltAcceleration = (float)-.03;

            /// <summary>
            /// <see cref="Entities.Ball"/> velocity at which halt begins.
            /// </summary>
            public const float HaltBeginVelocity = (float).08;

            /// <summary>
            /// Mass of pool <see cref="Entities.Ball"/>.
            /// </summary>
            public const float Mass = 1;

            /// <summary>
            /// Minimum velocity for a <see cref="Entities.Ball"/> to bounce.
            /// </summary>
            public const float MinimumBounceVelocity = .02f;

            /// <summary>
            /// Minimum velocity of <see cref="Entities.Ball"/>.
            /// </summary>
            public const float MinimumVelocity = (float).05;

            /// <summary>
            /// Radius of pool <see cref="Entities.Ball"/>.
            /// </summary>
            public const float Radius = 5.5f;

            /// <summary>
            /// Momentum loss from bouncing off a wall.
            /// </summary>
            public const float WallBounceMomentumLoss = 0;
        }

        public static class BallButton
        {
            /// <summary>
            /// Rotation speed of <see cref="Entities.BallButton"/> <see cref="Entities.Ball"/>.
            /// </summary>
            public const float HoverRotationalSpeed = .4f;
        }

        public static class Cue
        {
            /// <summary>
            /// Maximum distance <see cref="Entities.Cue"/> can be dragged away from the cue <see cref="Entities.Ball"/> while striking.
            /// </summary>
            public static int MaximumDistanceFromCueBall => (int)Math.Round((Ball.Radius + 85) * RenderHelpers.TileScale());

            /// <summary>
            /// Minimum distance <see cref="Entities.Cue"/> can be dragged away from the cue <see cref="Entities.Ball"/> while striking.
            /// </summary>
            public static int MinimumDistanceFromCueBall => (int)Math.Round((Ball.Radius + 5) * RenderHelpers.TileScale());

            /// <summary>
            /// Multiplier from <see cref="Entities.Cue"/> power to <see cref="Entities.Ball"/> speed.
            /// </summary>
            public const float MomentumTransfer = 5;

            /// <summary>
            /// Minimum <see cref="Entities.Cue"/> power to trigger <see cref="Entities.ParticleEmitter"/>.
            /// </summary>
            public const float ParticleMinimumPowerTrigger = 0.85f;

            /// <summary>
            /// <see cref="Entities.Cue"/>'s effect on <see cref="Entities.ParticleEmitter"/> rate.
            /// </summary>
            public const float ParticleRatePerPower = 3f;

            /// <summary>
            /// <see cref="Entities.Cue"/> power effect on <see cref="Render.Filters.Wiggle"/> <see cref="Render.Filters.Animation"/>.
            /// </summary>
            public const int PowerToWiggleAmplitudeScalar = 75;

            /// <summary>
            /// Time the <see cref="Entities.Cue"/> takes to hit the <see cref="Entities.Ball"/>.
            /// </summary>
            public const float StrikingSpeed = 10;

            /// <summary>
            /// Rate of <see cref="Render.Filters.Wiggle"/> <see cref="Render.Filters.Animation"/> frequency.
            /// </summary>
            public const float WiggleFrequency = 800;
        }

        public static class Particle
        {
            public static class Glimmer
            {
                public const float AlignmentStrength = 0.04f;

                public const float CohesionStrength = 0.005f;

                public const int Lifespan = 50;

                public const float MaximumForce = 0.1f;

                public const float MaximumInitialVelocityScholar = 1.5f;

                public const float MaximumVelocity = 1.5f;

                public const float MinimumInitialVelocityScholar = 0.3f;

                public const float PerceptionRadius = 5f;

                public const float SeparationStrength = 0.08f;
            }

            public static class PurpleWisp
            {
                public const float AlignmentStrength = 0.04f;

                public const float CohesionStrength = 0.005f;

                public const int Lifespan = 50;

                public const float MaximumForce = 0.1f;

                public const float MaximumInitialVelocityScholar = 1.5f;

                public const float MaximumVelocity = 1.5f;

                public const float MinimumInitialVelocityScholar = 0.3f;

                public const float PerceptionRadius = 5f;

                public const float SeparationStrength = 0.08f;
            }

            public static class Spark
            {
                public const float AlignmentStrength = 0.02f;

                public const float CohesionStrength = 0.03f;

                public const int Lifespan = 50;

                public const float MaximumForce = 0.2f;

                public const float MaximumInitialVelocityScholar = 1.5f;

                public const float MaximumVelocity = 1.5f;

                public const float MinimumInitialVelocityScholar = 0.3f;

                public const float PerceptionRadius = 8f;

                public const float SeparationStrength = 0.04f;
            }

            public static class Sparkle
            {
                public const float AlignmentStrength = 0.04f;

                public const float CohesionStrength = 0.005f;

                public const int Lifespan = 50;

                public const float MaximumForce = 0.1f;

                public const float MaximumInitialVelocityScholar = 1.5f;

                public const float MaximumVelocity = 1.5f;

                public const float MinimumInitialVelocityScholar = 0.3f;

                public const float PerceptionRadius = 5f;

                public const float SeparationStrength = 0.08f;
            }
        }

        public static class PoolTable
        {
            public const int LipContact = 2;

            /// <summary>
            /// Tile IDs for Pool Table on Building Layer
            /// </summary>
            public static readonly IList<int> TileIdBuilding = new List<int>() { 1447, 1448, 1449, 1450, 1451, 1479, 1480, 1481, 1482, 1483 };

            /// <summary>
            /// Tile IDs for Pool Table on Front Layer
            /// </summary>
            public static readonly IList<int> TileIdFront = new List<int>() { 1415, 1416, 1417, 1418, 1419 };
        }
    }
}

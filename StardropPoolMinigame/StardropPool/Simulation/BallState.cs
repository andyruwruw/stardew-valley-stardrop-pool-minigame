using Microsoft.Xna.Framework;

namespace StardropPool.Simulation
{
    /// <summary>
    /// Physical state of one ball, free of any rendering.
    /// </summary>
    struct BallState
    {
        /// <summary>
        /// Instantiates a <see cref="BallState"/> at rest.
        /// </summary>
        /// <param name="number">Number printed on the ball, 0 for the cue ball.</param>
        /// <param name="position">Center in minigame coordinates.</param>
        public BallState(
            int number,
            Vector2 position
        )
        {
            Number = number;
            Position = position;
            Velocity = Vector2.Zero;
            IsPocketed = false;
        }

        /// <summary>
        /// Number printed on the ball, 0 for the cue ball.
        /// </summary>
        public int Number;

        /// <summary>
        /// Center in minigame coordinates.
        /// </summary>
        public Vector2 Position;

        /// <summary>
        /// Distance traveled per tick.
        /// </summary>
        public Vector2 Velocity;

        /// <summary>
        /// Whether the ball has dropped.
        /// </summary>
        public bool IsPocketed;

        /// <summary>
        /// Whether the ball is on the table and rolling.
        /// </summary>
        public bool IsMoving()
        {
            return !IsPocketed && Velocity != Vector2.Zero;
        }
    }
}

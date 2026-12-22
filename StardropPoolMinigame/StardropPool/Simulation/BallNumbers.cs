using StardropPool.Enums;

namespace StardropPool.Simulation
{
    /// <summary>
    /// What a ball number means in eight ball.
    /// </summary>
    static class BallNumbers
    {
        /// <summary>
        /// The cue ball.
        /// </summary>
        public const int Cue = 0;

        /// <summary>
        /// The ball that decides the game.
        /// </summary>
        public const int Eight = 8;

        /// <summary>
        /// Highest numbered ball.
        /// </summary>
        public const int Highest = 15;

        /// <summary>
        /// Group a ball belongs to: <see cref="BallType.White"/> for the cue ball, <see cref="BallType.Any"/> for the eight, which belongs to neither group.
        /// </summary>
        /// <param name="number">Ball number.</param>
        public static BallType GetGroup(int number)
        {
            if (number == Cue)
            {
                return BallType.White;
            }

            if (number == Eight)
            {
                return BallType.Any;
            }

            return number < Eight ? BallType.Solid : BallType.Stripped;
        }

        /// <summary>
        /// The other group.
        /// </summary>
        /// <param name="group">Solids or stripes.</param>
        public static BallType GetOpposite(BallType group)
        {
            return group == BallType.Solid ? BallType.Stripped : BallType.Solid;
        }

        /// <summary>
        /// Whether a group is solids or stripes, as opposed to an open table.
        /// </summary>
        /// <param name="group">Group to check.</param>
        public static bool IsAssigned(BallType group)
        {
            return group == BallType.Solid || group == BallType.Stripped;
        }
    }
}

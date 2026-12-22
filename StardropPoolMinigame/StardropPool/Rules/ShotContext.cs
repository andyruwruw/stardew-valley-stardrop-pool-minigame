using StardropPool.Enums;

namespace StardropPool.Rules
{
    /// <summary>
    /// The situation a shot is taken in, everything the rules need besides what happened.
    /// </summary>
    class ShotContext
    {
        /// <summary>
        /// Group the shooter must hit, <see cref="BallType.Any"/> on an open table.
        /// </summary>
        public BallType ShooterGroup { get; set; } = BallType.Any;

        /// <summary>
        /// Object balls on the table before the shot.
        /// </summary>
        public IReadOnlyCollection<int> Remaining { get; set; } = Array.Empty<int>();

        /// <summary>
        /// Whether this is the opening shot of the game.
        /// </summary>
        public bool IsBreak { get; set; }

        /// <summary>
        /// Whether the first ball hit must lie beyond the head string, after ball in hand from a foul on the break.
        /// </summary>
        public bool KitchenOnly { get; set; }

        /// <summary>
        /// X of the head string.
        /// </summary>
        public float HeadStringX { get; set; }

        /// <summary>
        /// Pocket index called for the eight, if the shooter is on the eight.
        /// </summary>
        public int? CalledPocket { get; set; }

        /// <summary>
        /// Copy with a different called pocket.
        /// </summary>
        /// <param name="pocket">Pocket index called for the eight.</param>
        public ShotContext WithCalledPocket(int? pocket)
        {
            return new ShotContext
            {
                ShooterGroup = ShooterGroup,
                Remaining = Remaining,
                IsBreak = IsBreak,
                KitchenOnly = KitchenOnly,
                HeadStringX = HeadStringX,
                CalledPocket = pocket,
            };
        }
    }
}

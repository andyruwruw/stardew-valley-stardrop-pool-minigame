using StardropPool.Enums;

namespace StardropPool.Rules
{
    /// <summary>
    /// How the rules judged a shot.
    /// </summary>
    class ShotOutcome
    {
        /// <summary>
        /// Events to announce, in order.
        /// </summary>
        public List<GameEvent> Events { get; } = new List<GameEvent>();

        /// <summary>
        /// Whether the shooter keeps the table.
        /// </summary>
        public bool ContinueTurn { get; set; }

        /// <summary>
        /// Whether the shot was a foul.
        /// </summary>
        public bool IsFoul { get; set; }

        /// <summary>
        /// Whether the next shooter places the cue ball by hand.
        /// </summary>
        public bool BallInHand { get; set; }

        /// <summary>
        /// Whether ball in hand is limited to the kitchen, after a foul on the break.
        /// </summary>
        public bool KitchenOnly { get; set; }

        /// <summary>
        /// Whether the eight dropped on the break and goes back on the foot spot.
        /// </summary>
        public bool RespotEightBall { get; set; }

        /// <summary>
        /// Group the shooter claimed with this shot, <see cref="BallType.Any"/> if none.
        /// </summary>
        public BallType ClaimedGroup { get; set; } = BallType.Any;

        /// <summary>
        /// Whether the game ended, and for whom.
        /// </summary>
        public GameResult Result { get; set; } = GameResult.None;
    }
}

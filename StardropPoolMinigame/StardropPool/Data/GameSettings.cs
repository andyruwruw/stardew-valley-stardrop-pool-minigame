using StardropPool.Enums;

namespace StardropPool.Data
{
    /// <summary>
    /// Choices made before a game starts.
    /// </summary>
    class GameSettings
    {
        /// <summary>
        /// Instantiates <see cref="GameSettings"/>.
        /// </summary>
        /// <param name="opponent">Who you are playing.</param>
        public GameSettings(OpponentProfile opponent)
        {
            Opponent = opponent;
        }

        /// <summary>
        /// Who you are playing.
        /// </summary>
        public OpponentProfile Opponent { get; }

        /// <summary>
        /// Rule set.
        /// </summary>
        public GameRules Rules { get; set; } = GameRules.EightBall;

        /// <summary>
        /// Table layout.
        /// </summary>
        public TableType TableType { get; set; } = TableType.Classic;
    }
}

namespace StardropPool.Enums
{
    /// <summary>
    /// Whether a shot ended the game.
    /// </summary>
    public enum GameResult
    {
        /// <summary>
        /// The game goes on.
        /// </summary>
        None = 0,

        /// <summary>
        /// The shooter won.
        /// </summary>
        ShooterWins = 1,

        /// <summary>
        /// The shooter lost.
        /// </summary>
        ShooterLoses = 2,
    }
}

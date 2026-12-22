namespace StardropPool.Personality
{
    /// <summary>
    /// How an opponent feels about playing the farmer, from the record between them.
    /// </summary>
    enum OpponentMood
    {
        /// <summary>
        /// No clear history yet.
        /// </summary>
        Unsure,

        /// <summary>
        /// They have been winning.
        /// </summary>
        Confident,

        /// <summary>
        /// The farmer keeps beating them.
        /// </summary>
        Hopeless,
    }
}

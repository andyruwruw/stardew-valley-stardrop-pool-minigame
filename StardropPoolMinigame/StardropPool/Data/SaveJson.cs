namespace StardropPool.Data
{
    /// <summary>
    /// Save data for <see cref="StardropPoolMinigame"/>.
    /// </summary>
    internal class SaveJson
    {
        /// <summary>
        /// Arcade tokens earned.
        /// </summary>
        public int ArcadeTokens { get; set; } = 0;

        /// <summary>
        /// Current cue equipted.
        /// </summary>
        public string CurrentCue { get; set; } = "basic";

        /// <summary>
        /// Comma separated IDs.
        /// </summary>
        public string UnlockedCues { get; set; } = "basic";
    }
}

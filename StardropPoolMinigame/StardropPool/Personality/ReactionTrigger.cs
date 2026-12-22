namespace StardropPool.Personality
{
    /// <summary>
    /// Moments an opponent reacts to, from the opponent's point of view.
    /// </summary>
    enum ReactionTrigger
    {
        /// <summary>
        /// They dropped one of their balls.
        /// </summary>
        Scores,

        /// <summary>
        /// The farmer dropped one of theirs.
        /// </summary>
        PlayerScores,

        /// <summary>
        /// The farmer dropped one of the opponent's balls for them.
        /// </summary>
        GivenScore,

        /// <summary>
        /// They scratched.
        /// </summary>
        Scratch,

        /// <summary>
        /// The farmer scratched.
        /// </summary>
        PlayerScratch,

        /// <summary>
        /// They fouled some other way.
        /// </summary>
        Foul,

        /// <summary>
        /// The farmer fouled some other way.
        /// </summary>
        PlayerFoul,

        /// <summary>
        /// They are on a run.
        /// </summary>
        Run,

        /// <summary>
        /// The farmer is on a run.
        /// </summary>
        PlayerRun,

        /// <summary>
        /// Their ball rattled near a pocket and stayed up.
        /// </summary>
        NearMiss,

        /// <summary>
        /// The farmer's ball rattled near a pocket and stayed up.
        /// </summary>
        PlayerNearMiss,

        /// <summary>
        /// Solids and stripes were decided.
        /// </summary>
        Group,

        /// <summary>
        /// They won.
        /// </summary>
        Wins,

        /// <summary>
        /// They lost.
        /// </summary>
        Loses,
    }
}

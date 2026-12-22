namespace StardropPool.Enums
{
    /// <summary>
    /// Things the rules noticed about a shot.
    /// </summary>
    public enum GameEvent
    {
        /// <summary>
        /// The shooter claimed solids or stripes.
        /// </summary>
        ChoseBallType = 0,

        /// <summary>
        /// The shooter legally pocketed one of their balls.
        /// </summary>
        BallPocketed = 2,

        /// <summary>
        /// The shooter pocketed one of the other player's balls.
        /// </summary>
        IllegalPocket = 3,

        /// <summary>
        /// A legal ball rolled close to a pocket and stayed up.
        /// </summary>
        NearMiss = 4,

        /// <summary>
        /// The cue ball dropped.
        /// </summary>
        Scratch = 6,

        /// <summary>
        /// A foul other than a scratch: no contact, a bad hit or an illegal pocket.
        /// </summary>
        Foul = 7,

        /// <summary>
        /// The shooter won.
        /// </summary>
        Win = 8,

        /// <summary>
        /// The shooter lost on the eight.
        /// </summary>
        Loss = 9,
    }
}

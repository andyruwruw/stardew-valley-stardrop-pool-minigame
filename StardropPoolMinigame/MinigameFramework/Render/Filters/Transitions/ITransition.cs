namespace MinigameFramework.Render.Filters.Transitions
{
    /// <summary>
    /// A filter that plays once as an entity enters or exits.
    /// </summary>
    interface ITransition : IFilter
    {
        /// <summary>
        /// Whether the transition has played to completion.
        /// </summary>
        bool IsFinished();

        /// <summary>
        /// Clears progress so the transition can play again.
        /// </summary>
        void ResetTransition();
    }
}

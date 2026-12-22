namespace MinigameFramework.Constants
{
    /// <summary>
    /// <para>What's up coder, good to have you here</para>
    /// <para>Here are some tools to help you test. Flip the trailing value to opt in, they are always off in release builds.</para>
    /// </summary>
    static class DevConstants
    {
#if DEBUG
        private const bool IsDebugBuild = true;
#else
        private const bool IsDebugBuild = false;
#endif

        /// <summary>
        /// On game start, skip menus and go right into a game.
        /// </summary>
        public static readonly bool AutoStartAIGame = IsDebugBuild && false;

        /// <summary>
        /// Displays physics and drawing debugging visuals.
        /// </summary>
        public static readonly bool DebugVisuals = IsDebugBuild && false;

        /// <summary>
        /// Useful for finding sprites outside the minigame window.
        /// </summary>
        public static readonly bool DisableMarginSolids = IsDebugBuild && false;

        /// <summary>
        /// Load fake save data.
        /// </summary>
        public static readonly bool FakeSaveData = IsDebugBuild && false;
    }
}

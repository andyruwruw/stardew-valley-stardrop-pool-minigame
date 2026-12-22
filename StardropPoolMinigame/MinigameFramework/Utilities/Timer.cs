using StardewModdingAPI.Utilities;
using StardewValley;

namespace MinigameFramework.Utilities
{
    /// <summary>
    /// <para>Times events based on keys.</para>
    /// <para>Utilizes game ticks.</para>
    /// </summary>
    static class Timer
    {
        /// <summary>
        /// Dictionary of keys and their start times.
        /// </summary>
        private static readonly PerScreen<Dictionary<string, int>> _timings = new PerScreen<Dictionary<string, int>>(() => new Dictionary<string, int>());

        /// <summary>
        /// Returns the number of ticks since a timer was started by key
        /// </summary>
        /// <param name="key">Timer key</param>
        /// <returns>Number of ticks since timer started, <c>-1</c> on failure to find key</returns>
        public static int CheckTimer(string key)
        {
            if (!_timings.Value.ContainsKey(key))
            {
                return -1;
            }

            return Game1.ticks - _timings.Value[key];
        }

        /// <summary>
        /// <para>Ends a timer by key.</para>
        /// <para>This will remove the timer and it will no longer be accessable</para>
        /// </summary>
        /// <param name="key">Timer key</param>
        /// <returns>Number of ticks since timer started, <c>-1</c> on failure to find key</returns>
        public static int EndTimer(string key)
        {
            if (!_timings.Value.ContainsKey(key))
            {
                return -1;
            }

            int elapsed = Game1.ticks - _timings.Value[key];

            _timings.Value.Remove(key);

            return elapsed;
        }

        /// <summary>
        /// Starts a timer with a given key.
        /// </summary>
        /// <param name="key">Timer key</param>
        /// <returns><c>0</c> on success, <c>-1</c> on overlapping keys</returns>
        public static int StartTimer(string key)
        {
            if (_timings.Value.ContainsKey(key))
            {
                return -1;
            }

            int now = Game1.ticks;

            _timings.Value.Add(key, now);

            return 0;
        }

        /// <summary>
        /// Starts a timer, replacing any running timer with the same key.
        /// </summary>
        /// <param name="key">Timer key.</param>
        /// <returns>Always 0.</returns>
        public static int RestartTimer(string key)
        {
            _timings.Value.Remove(key);

            return StartTimer(key);
        }

        /// <summary>
        /// Drops every timer for the current screen.
        /// </summary>
        public static void Clear()
        {
            _timings.Value.Clear();
        }
    }
}

using Microsoft.Xna.Framework;

namespace StardropPool.Rules
{
    /// <summary>
    /// What happened on the table during one shot.
    /// </summary>
    class ShotSummary
    {
        /// <summary>
        /// Distance from a pocket's drop radius that counts as a near miss.
        /// </summary>
        public const float NearMissDistance = 6f;

        /// <summary>
        /// Number of the first object ball the cue ball touched, if any.
        /// </summary>
        public int? FirstContact { get; set; }

        /// <summary>
        /// Center of the first object ball touched, when it was touched.
        /// </summary>
        public Vector2? FirstContactPosition { get; set; }

        /// <summary>
        /// Object balls that dropped, in order.
        /// </summary>
        public List<int> Pocketed { get; } = new List<int>();

        /// <summary>
        /// Pocket index each dropped ball fell into, by ball number.
        /// </summary>
        public Dictionary<int, int> PocketedIn { get; } = new Dictionary<int, int>();

        /// <summary>
        /// Object balls that rolled close to a pocket without dropping.
        /// </summary>
        public HashSet<int> NearMisses { get; } = new HashSet<int>();

        /// <summary>
        /// Whether the cue ball dropped.
        /// </summary>
        public bool CueBallPocketed { get; set; }
    }
}

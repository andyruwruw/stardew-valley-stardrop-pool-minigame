using Microsoft.Xna.Framework;

namespace StardropPool.AI
{
    /// <summary>
    /// Kinds of shot a computer player can plan.
    /// </summary>
    enum ShotKind
    {
        /// <summary>
        /// Opening shot into the rack.
        /// </summary>
        Break,

        /// <summary>
        /// Cue ball into an object ball, straight into a pocket.
        /// </summary>
        Direct,

        /// <summary>
        /// Object ball off one rail into a pocket.
        /// </summary>
        Bank,

        /// <summary>
        /// Object ball into a second ball, which drops.
        /// </summary>
        Combo,

        /// <summary>
        /// A legal hit meant to leave the opponent nothing.
        /// </summary>
        Safety,

        /// <summary>
        /// Last resort when nothing better exists.
        /// </summary>
        Fallback,
    }

    /// <summary>
    /// One shot a computer player is considering.
    /// </summary>
    class ShotCandidate
    {
        /// <summary>
        /// What kind of shot this is.
        /// </summary>
        public ShotKind Kind { get; set; }

        /// <summary>
        /// Ball the cue ball hits first.
        /// </summary>
        public int Target { get; set; }

        /// <summary>
        /// Ball meant to drop, the target unless this is a combo.
        /// </summary>
        public int Pocketing { get; set; }

        /// <summary>
        /// Pocket index the ball should drop in, or -1 for safeties.
        /// </summary>
        public int Pocket { get; set; } = -1;

        /// <summary>
        /// Unit direction to strike the cue ball.
        /// </summary>
        public Vector2 Direction { get; set; }

        /// <summary>
        /// Power from 0 to 1.
        /// </summary>
        public float Power { get; set; }

        /// <summary>
        /// Distance from the cue ball to first contact.
        /// </summary>
        public float CueTravel { get; set; }

        /// <summary>
        /// Chance of success from geometry alone.
        /// </summary>
        public float Chance { get; set; }

        /// <summary>
        /// How good the shot is once simulated, higher is better.
        /// </summary>
        public float Value { get; set; }
    }
}

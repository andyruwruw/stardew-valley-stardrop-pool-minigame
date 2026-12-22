using Microsoft.Xna.Framework;
using StardropPool.Enums;

namespace StardropPool.Turns
{
    /// <summary>
    /// Drives one player's side of a turn: placing the cue ball, calling the eight, aiming and charging.
    /// </summary>
    abstract class TurnController
    {
        /// <summary>
        /// The table being played.
        /// </summary>
        protected readonly ITurnHost _host;

        /// <summary>
        /// Instantiates a <see cref="TurnController"/>.
        /// </summary>
        /// <param name="host">The table being played.</param>
        protected TurnController(ITurnHost host)
        {
            _host = host;
        }

        /// <summary>
        /// Called when this player's turn begins.
        /// </summary>
        public virtual void BeginTurn()
        {
        }

        /// <summary>
        /// Updates while placing the cue ball with ball in hand.
        /// </summary>
        /// <param name="ticks">Ticks spent in this state.</param>
        public abstract void UpdatePlacing(int ticks);

        /// <summary>
        /// Updates while calling a pocket for the eight.
        /// </summary>
        /// <param name="ticks">Ticks spent in this state.</param>
        public abstract void UpdateCalling(int ticks);

        /// <summary>
        /// Updates while choosing the angle.
        /// </summary>
        /// <param name="ticks">Ticks spent in this state.</param>
        public abstract void UpdateAiming(int ticks);

        /// <summary>
        /// Updates while drawing the cue back.
        /// </summary>
        /// <param name="ticks">Ticks spent in this state.</param>
        public abstract void UpdateCharging(int ticks);

        /// <summary>
        /// A left click during this player's turn.
        /// </summary>
        /// <param name="state">Stage of the turn.</param>
        public virtual void HandleClick(TurnState state)
        {
        }

        /// <summary>
        /// A right click during this player's turn.
        /// </summary>
        /// <param name="state">Stage of the turn.</param>
        public virtual void HandleRightClick(TurnState state)
        {
        }

        /// <summary>
        /// Index of the pocket nearest a point, or null if none is within reach.
        /// </summary>
        /// <param name="point">Point to test.</param>
        /// <param name="reach">Farthest a pocket may be.</param>
        protected int? FindPocketNear(
            Vector2 point,
            float reach
        )
        {
            IReadOnlyList<Vector2> pockets = _host.GetTable().Pockets;
            int? nearest = null;
            float best = reach * reach;

            for (int pocket = 0; pocket < pockets.Count; pocket++)
            {
                float distance = Vector2.DistanceSquared(point, pockets[pocket]);

                if (distance <= best)
                {
                    best = distance;
                    nearest = pocket;
                }
            }

            return nearest;
        }
    }
}

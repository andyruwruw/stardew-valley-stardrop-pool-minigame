using Microsoft.Xna.Framework;
using StardropPool.Enums;
using StardropPool.Players;

namespace StardropPool.Rules
{
    /// <summary>
    /// A pool rule set: how balls are racked and how each shot is judged.
    /// </summary>
    interface IRules
    {
        /// <summary>
        /// Ball numbers and centers for the opening rack.
        /// </summary>
        /// <param name="footSpot">Where the front ball of the rack sits.</param>
        /// <param name="radius">Ball radius.</param>
        IList<(int Number, Vector2 Center)> CreateRack(
            Vector2 footSpot,
            float radius
        );

        /// <summary>
        /// Judges a finished shot without changing any player, so lookahead can use it.
        /// </summary>
        /// <param name="context">The situation the shot was taken in.</param>
        /// <param name="shot">What happened on the table.</param>
        ShotOutcome Judge(
            ShotContext context,
            ShotSummary shot
        );

        /// <summary>
        /// Applies a judged shot's lasting effects to the players, such as claiming a group.
        /// </summary>
        /// <param name="outcome">Judged shot.</param>
        /// <param name="shooter">Player who took the shot.</param>
        /// <param name="opponent">The other player.</param>
        void Apply(
            ShotOutcome outcome,
            PoolPlayer shooter,
            PoolPlayer opponent
        );

        /// <summary>
        /// Whether a player may legally hit a ball first.
        /// </summary>
        /// <param name="group">Shooter's group, <see cref="BallType.Any"/> on an open table.</param>
        /// <param name="number">Candidate ball number.</param>
        /// <param name="remaining">Object balls still on the table.</param>
        bool IsLegalTarget(
            BallType group,
            int number,
            IReadOnlyCollection<int> remaining
        );

        /// <summary>
        /// Whether a player has cleared their group and is shooting at the eight.
        /// </summary>
        /// <param name="group">Shooter's group, <see cref="BallType.Any"/> on an open table.</param>
        /// <param name="remaining">Object balls still on the table.</param>
        bool IsOnEightBall(
            BallType group,
            IReadOnlyCollection<int> remaining
        );
    }
}

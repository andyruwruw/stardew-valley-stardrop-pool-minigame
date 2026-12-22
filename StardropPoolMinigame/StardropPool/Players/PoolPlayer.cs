using MinigameFramework.Players;
using StardropPool.Enums;

namespace StardropPool.Players
{
    /// <summary>
    /// A pool player, tracking which group of balls they shoot at.
    /// </summary>
    class PoolPlayer : Player
    {
        /// <summary>
        /// Solids, stripes, or <see cref="BallType.Any"/> before the table is claimed.
        /// </summary>
        private BallType _group = BallType.Any;

        /// <summary>
        /// Instantiates a <see cref="PoolPlayer"/>.
        /// </summary>
        /// <param name="name">Display name.</param>
        /// <param name="isHuman">Whether a person controls this player.</param>
        public PoolPlayer(
            string name,
            bool isHuman
        ) : base(
            name,
            isHuman
        )
        {
        }

        /// <summary>
        /// Group of balls this player shoots at.
        /// </summary>
        public BallType GetGroup()
        {
            return _group;
        }

        /// <summary>
        /// Whether the player has claimed solids or stripes.
        /// </summary>
        public bool HasGroup()
        {
            return _group == BallType.Solid || _group == BallType.Stripped;
        }

        /// <summary>
        /// Assigns solids or stripes.
        /// </summary>
        /// <param name="group">Group to assign.</param>
        public void SetGroup(BallType group)
        {
            _group = group;
        }
    }
}

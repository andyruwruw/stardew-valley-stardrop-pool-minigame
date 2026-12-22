namespace MinigameFramework.Players
{
    /// <summary>
    /// Base <see cref="IPlayer"/> holding a name and whether a person controls it.
    /// </summary>
    class Player : IPlayer
    {
        /// <summary>
        /// Display name.
        /// </summary>
        private readonly string _name;

        /// <summary>
        /// Whether a person controls this player.
        /// </summary>
        private readonly bool _isHuman;

        /// <summary>
        /// Instantiates a <see cref="Player"/>.
        /// </summary>
        /// <param name="name">Display name.</param>
        /// <param name="isHuman">Whether a person controls this player.</param>
        public Player(
            string name,
            bool isHuman
        )
        {
            _name = name;
            _isHuman = isHuman;
        }

        /// <inheritdoc cref="IPlayer.GetName"/>
        public string GetName()
        {
            return _name;
        }

        /// <inheritdoc cref="IPlayer.IsHuman"/>
        public bool IsHuman()
        {
            return _isHuman;
        }
    }
}

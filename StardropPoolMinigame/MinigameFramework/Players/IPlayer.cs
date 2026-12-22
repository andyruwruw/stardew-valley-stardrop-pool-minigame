namespace MinigameFramework.Players
{
    /// <summary>
    /// A participant in a minigame.
    /// </summary>
    interface IPlayer
    {
        /// <summary>
        /// Display name.
        /// </summary>
        string GetName();

        /// <summary>
        /// Whether a person controls this player, as opposed to the computer.
        /// </summary>
        bool IsHuman();
    }
}

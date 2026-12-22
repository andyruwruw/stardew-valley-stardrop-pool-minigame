using MinigameFramework.Entities;

namespace StardropPool.Entities.Popups
{
    /// <summary>
    /// Shown when the player's turn begins.
    /// </summary>
    class YourTurnPopup : MessagePopup
    {
        /// <summary>
        /// Instantiates a new <see cref="YourTurnPopup"/>.
        /// </summary>
        public YourTurnPopup(
            EntityOptions? options = null,
            bool? visible = false,
            int? delay = 0,
            int? lifetime = 100,
            bool? dismissable = true
        ) : base(
            "your-turn",
            "game.popup.your-turn",
            options,
            visible,
            delay,
            lifetime,
            dismissable
        )
        {
        }
    }
}

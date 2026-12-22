using MinigameFramework.Entities;

namespace StardropPool.Entities.Popups
{
    /// <summary>
    /// Shown when the opponent's turn begins.
    /// </summary>
    class OpponentTurnPopup : MessagePopup
    {
        /// <summary>
        /// Instantiates a new <see cref="OpponentTurnPopup"/>.
        /// </summary>
        public OpponentTurnPopup(
            EntityOptions? options = null,
            bool? visible = false,
            int? delay = 0,
            int? lifetime = 100,
            bool? dismissable = true
        ) : base(
            "opponent-turn",
            "game.popup.opponent-turn",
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

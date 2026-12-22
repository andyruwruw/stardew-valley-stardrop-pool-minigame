using MinigameFramework.Entities;

namespace StardropPool.Entities.Popups
{
    /// <summary>
    /// Shown when the player wins.
    /// </summary>
    class VictoryPopup : MessagePopup
    {
        /// <summary>
        /// Instantiates a new <see cref="VictoryPopup"/>.
        /// </summary>
        public VictoryPopup(
            EntityOptions? options = null,
            bool? visible = false,
            int? delay = 0,
            int? lifetime = 100,
            bool? dismissable = true
        ) : base(
            "victory",
            "game.popup.victory",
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

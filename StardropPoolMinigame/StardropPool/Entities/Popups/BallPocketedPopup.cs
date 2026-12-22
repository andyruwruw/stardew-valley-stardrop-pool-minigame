using MinigameFramework.Entities;

namespace StardropPool.Entities.Popups
{
    /// <summary>
    /// Shown when a ball is pocketed.
    /// </summary>
    class BallPocketedPopup : MessagePopup
    {
        /// <summary>
        /// Instantiates a new <see cref="BallPocketedPopup"/>.
        /// </summary>
        public BallPocketedPopup(
            EntityOptions? options = null,
            bool? visible = false,
            int? delay = 0,
            int? lifetime = 100,
            bool? dismissable = true
        ) : base(
            "ball-pocketed",
            "game.popup.ball-pocketed",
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

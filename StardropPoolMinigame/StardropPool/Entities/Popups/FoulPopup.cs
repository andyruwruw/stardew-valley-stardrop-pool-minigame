using MinigameFramework.Entities;

namespace StardropPool.Entities.Popups
{
    /// <summary>
    /// Shown for a foul other than a scratch: no contact, a bad hit or an illegal pocket.
    /// </summary>
    class FoulPopup : MessagePopup
    {
        /// <summary>
        /// Instantiates a new <see cref="FoulPopup"/>.
        /// </summary>
        public FoulPopup(
            EntityOptions? options = null,
            bool? visible = false,
            int? delay = 0,
            int? lifetime = 100,
            bool? dismissable = true
        ) : base(
            "foul",
            "game.popup.foul",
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

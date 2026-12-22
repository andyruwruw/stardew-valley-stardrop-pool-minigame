using MinigameFramework.Entities;

namespace StardropPool.Entities.Popups
{
    /// <summary>
    /// Shown when the player loses.
    /// </summary>
    class DefeatPopup : MessagePopup
    {
        /// <summary>
        /// Instantiates a new <see cref="DefeatPopup"/>.
        /// </summary>
        public DefeatPopup(
            EntityOptions? options = null,
            bool? visible = false,
            int? delay = 0,
            int? lifetime = 100,
            bool? dismissable = true
        ) : base(
            "defeat",
            "game.popup.defeat",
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

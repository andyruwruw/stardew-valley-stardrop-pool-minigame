using MinigameFramework.Entities;

namespace StardropPool.Entities.Popups
{
    /// <summary>
    /// Shown when the cue ball is scratched.
    /// </summary>
    class ScratchPopup : MessagePopup
    {
        /// <summary>
        /// Instantiates a new <see cref="ScratchPopup"/>.
        /// </summary>
        public ScratchPopup(
            EntityOptions? options = null,
            bool? visible = false,
            int? delay = 0,
            int? lifetime = 100,
            bool? dismissable = true
        ) : base(
            "scratch",
            "game.popup.scratch",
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

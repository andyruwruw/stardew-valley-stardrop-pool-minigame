using MinigameFramework.Entities;
using StardropPool.Constants;

namespace StardropPool.Entities.UI
{
    /// <summary>
    /// Graphic for the main title.
    /// </summary>
    class GameTitle : Sprite
    {
        /// <summary>
        /// Instantiates a <see cref="GameTitle"/>.
        /// </summary>
        public GameTitle(EntityOptions? options = null) : base(
            "game-title",
            TextureConstants.GameTitle,
            options
        )
        {
        }
    }
}

using MinigameFramework.Entities;
using StardropPool.Constants;
using StardropPool.Entities.UI;

namespace StardropPool.Entities.UI.Backgrounds
{
    /// <summary>
    /// Background that emulates the floor of Gus' bar.
    /// </summary>
    class FloorTiles : Sprite
    {
        /// <summary>
        /// Instantiates a <see cref="FloorTiles"/>.
        /// </summary>
        public FloorTiles(EntityOptions? options = null) : base(
            "floor-tile",
            TextureConstants.FloorTiles,
            options
        )
        {
        }
    }
}

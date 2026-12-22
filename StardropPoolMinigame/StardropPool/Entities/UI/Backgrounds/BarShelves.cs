using MinigameFramework.Entities;
using StardropPool.Constants;
using StardropPool.Entities.UI;

namespace StardropPool.Entities.UI.Backgrounds
{
    /// <summary>
    /// Background of the shelves behind Gus' bar.
    /// </summary>
    class BarShelves : Sprite
    {
        /// <summary>
        /// Instantiates a <see cref="BarShelves"/>.
        /// </summary>
        public BarShelves(EntityOptions? options = null) : base(
            "bar-shelves",
            TextureConstants.BarShelves,
            options
        )
        {
        }
    }
}

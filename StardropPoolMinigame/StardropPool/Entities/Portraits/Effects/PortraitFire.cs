using MinigameFramework.Entities;
using StardropPool.Constants;
using StardropPool.Entities.UI;

namespace StardropPool.Entities.Portraits.Effects
{
    /// <summary>
    /// Flames shown behind a portrait on a winning streak.
    /// </summary>
    class PortraitFire : Sprite
    {
        /// <summary>
        /// Instantiates <see cref="PortraitFire"/>.
        /// </summary>
        public PortraitFire(EntityOptions? options = null) : base(
            "portrait-fire",
            new[]
            {
                TextureConstants.PortraitFire.Frame1,
                TextureConstants.PortraitFire.Frame2,
                TextureConstants.PortraitFire.Frame3,
            },
            RenderConstants.Entities.PortraitFire.FrameDuration,
            options
        )
        {
        }
    }
}

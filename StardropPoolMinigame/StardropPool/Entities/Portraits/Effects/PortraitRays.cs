using MinigameFramework.Entities;
using StardropPool.Constants;
using StardropPool.Entities.UI;

namespace StardropPool.Entities.Portraits.Effects
{
    /// <summary>
    /// Light rays shown behind a highlighted portrait.
    /// </summary>
    class PortraitRays : Sprite
    {
        /// <summary>
        /// Instantiates <see cref="PortraitRays"/>.
        /// </summary>
        public PortraitRays(EntityOptions? options = null) : base(
            "portrait-rays",
            TextureConstants.PortraitRays,
            options
        )
        {
        }
    }
}

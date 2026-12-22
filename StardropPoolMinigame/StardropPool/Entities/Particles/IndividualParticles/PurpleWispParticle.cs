using MinigameFramework.Entities;
using StardropPool.Constants;

namespace StardropPool.Entities.Particles.IndividualParticles
{
    /// <summary>
    /// Drifting purple wisp.
    /// </summary>
    class PurpleWispParticle : AnimatedParticle
    {
        /// <summary>
        /// Instantiates a <see cref="PurpleWispParticle"/>.
        /// </summary>
        public PurpleWispParticle(EntityOptions? options = null) : base(
            "purple-wisp",
            new[]
            {
                TextureConstants.Particle.PurpleWhisp.Frame1,
                TextureConstants.Particle.PurpleWhisp.Frame2,
                TextureConstants.Particle.PurpleWhisp.Frame3,
            },
            options
        )
        {
        }
    }
}

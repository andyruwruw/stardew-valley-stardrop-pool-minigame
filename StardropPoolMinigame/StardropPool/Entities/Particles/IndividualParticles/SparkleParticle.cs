using MinigameFramework.Entities;
using StardropPool.Constants;

namespace StardropPool.Entities.Particles.IndividualParticles
{
    /// <summary>
    /// Bright sparkle.
    /// </summary>
    class SparkleParticle : AnimatedParticle
    {
        /// <summary>
        /// Instantiates a <see cref="SparkleParticle"/>.
        /// </summary>
        public SparkleParticle(EntityOptions? options = null) : base(
            "sparkle",
            new[]
            {
                TextureConstants.Particle.Sparkle.Frame1,
                TextureConstants.Particle.Sparkle.Frame2,
                TextureConstants.Particle.Sparkle.Frame3,
            },
            options
        )
        {
        }
    }
}

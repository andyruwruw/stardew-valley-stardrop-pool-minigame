using MinigameFramework.Entities;
using StardropPool.Constants;

namespace StardropPool.Entities.Particles.IndividualParticles
{
    /// <summary>
    /// Slow shimmering glitter.
    /// </summary>
    class GlitterParticle : AnimatedParticle
    {
        /// <summary>
        /// Instantiates a <see cref="GlitterParticle"/>.
        /// </summary>
        public GlitterParticle(EntityOptions? options = null) : base(
            "glitter",
            new[]
            {
                TextureConstants.Particle.Glimmer.Frame1,
                TextureConstants.Particle.Glimmer.Frame2,
            },
            options
        )
        {
        }
    }
}

using MinigameFramework.Entities;
using StardropPool.Constants;

namespace StardropPool.Entities.Particles.IndividualParticles
{
    /// <summary>
    /// Quick spark.
    /// </summary>
    class SparkParticle : AnimatedParticle
    {
        /// <summary>
        /// Instantiates a <see cref="SparkParticle"/>.
        /// </summary>
        public SparkParticle(EntityOptions? options = null) : base(
            "spark",
            new[]
            {
                TextureConstants.Particle.Spark.Frame1,
                TextureConstants.Particle.Spark.Frame2,
                TextureConstants.Particle.Spark.Frame3,
            },
            options
        )
        {
        }
    }
}

using Microsoft.Xna.Framework;
using MinigameFramework.Attributes;
using MinigameFramework.Enums;
using MinigameFramework.Render.Filters;

namespace MinigameFramework.Entities.Particles
{
    abstract class Particle : Entity
    {
        /// <summary>
        /// Physical attributes of the ball.
        /// </summary>
        protected Physics _physics;
        
        /// <summary>
        /// Instantiates a <see cref="ParticleEmitter"/>.
        /// </summary>
        public Particle(
            EntityOptions? options = null
        ) : base(
            options
        ) {
            _physics = new Physics(GetAnchor());
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public override float GetHeight()
        {
            return 16f;
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"particle-{_key}";
        }

        /// <summary>
        /// Retrieves the particles internal physics tracker.
        /// </summary>
        public Physics GetPhysics()
        {
            return _physics;
        }

        /// <inheritdoc cref="IEntity.GetWidth"/>
        public override float GetWidth()
        {
            return 16f;
        }
    }
}

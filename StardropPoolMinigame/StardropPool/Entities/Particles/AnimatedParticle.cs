using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MinigameFramework.Entities;
using MinigameFramework.Entities.Particles;
using MinigameFramework.Enums;
using StardropPool.Render;

namespace StardropPool.Entities.Particles
{
    /// <summary>
    /// A particle that moves with its physics, cycles through sprite frames and dies after a lifespan.
    /// </summary>
    abstract class AnimatedParticle : Particle
    {
        /// <summary>
        /// Default ticks each frame is shown.
        /// </summary>
        public const int DefaultFrameDuration = 4;

        /// <summary>
        /// Default ticks before the particle dies.
        /// </summary>
        public const int DefaultLifespan = 50;

        /// <summary>
        /// Short name used in <see cref="GetName"/>.
        /// </summary>
        private readonly string _name;

        /// <summary>
        /// Sprite frames to cycle through.
        /// </summary>
        private readonly Rectangle[] _frames;

        /// <summary>
        /// Ticks each frame is shown.
        /// </summary>
        private readonly int _frameDuration;

        /// <summary>
        /// Ticks before the particle dies.
        /// </summary>
        private readonly int _lifespan;

        /// <summary>
        /// Ticks since creation.
        /// </summary>
        private int _age = 0;

        /// <summary>
        /// Instantiates an <see cref="AnimatedParticle"/>.
        /// </summary>
        /// <param name="name">Short name used in <see cref="GetName"/>.</param>
        /// <param name="frames">Sprite frames to cycle through.</param>
        /// <param name="options">Layout, interaction and transition settings.</param>
        /// <param name="frameDuration">Ticks each frame is shown.</param>
        /// <param name="lifespan">Ticks before the particle dies.</param>
        protected AnimatedParticle(
            string name,
            Rectangle[] frames,
            EntityOptions? options = null,
            int frameDuration = DefaultFrameDuration,
            int lifespan = DefaultLifespan
        ) : base(
            EntityOptions.Merge(options, new EntityOptions { Position = Position.Absolute })
        )
        {
            _name = name;
            _frames = frames;
            _frameDuration = frameDuration;
            _lifespan = lifespan;
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public override float GetHeight()
        {
            return _frames[0].Height;
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"particle-{_name}-{_key}";
        }

        /// <inheritdoc cref="IEntity.GetWidth"/>
        public override float GetWidth()
        {
            return _frames[0].Width;
        }

        /// <inheritdoc cref="IEntity.Update"/>
        public override void Update(GameTime time)
        {
            base.Update(time);

            _age += 1;

            if (_age >= _lifespan)
            {
                SetTransitionState(TransitionState.Dead);
                return;
            }

            _physics.Update(time);
            SetAnchor(_physics.GetPosition());
        }

        /// <inheritdoc cref="Entity.GetSource"/>
        protected override Rectangle GetSource(Rectangle? overrideSource = null)
        {
            return _frames[_age / _frameDuration % _frames.Length];
        }

        /// <inheritdoc cref="Entity.GetTileset"/>
        protected override Texture2D? GetTileset()
        {
            return Textures.Tileset.Default;
        }
    }
}

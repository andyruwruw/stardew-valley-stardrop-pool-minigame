using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MinigameFramework.Entities;
using StardropPool.Render;

namespace StardropPool.Entities.UI
{
    /// <summary>
    /// An entity that draws a region of the minigame tileset, cycling through frames when given more than one.
    /// </summary>
    abstract class Sprite : Entity
    {
        /// <summary>
        /// Short name used in <see cref="GetName"/>.
        /// </summary>
        private readonly string _name;

        /// <summary>
        /// Regions of the tileset to draw, in order.
        /// </summary>
        private readonly Rectangle[] _frames;

        /// <summary>
        /// Ticks each frame is shown.
        /// </summary>
        private readonly int _frameDuration;

        /// <summary>
        /// Ticks since creation.
        /// </summary>
        private int _age = 0;

        /// <summary>
        /// Instantiates a single frame <see cref="Sprite"/>.
        /// </summary>
        /// <param name="name">Short name used in <see cref="GetName"/>.</param>
        /// <param name="source">Region of the tileset to draw.</param>
        /// <param name="options">Layout, interaction and transition settings.</param>
        protected Sprite(
            string name,
            Rectangle source,
            EntityOptions? options = null
        ) : this(
            name,
            new[] { source },
            1,
            options
        )
        {
        }

        /// <summary>
        /// Instantiates an animated <see cref="Sprite"/>.
        /// </summary>
        /// <param name="name">Short name used in <see cref="GetName"/>.</param>
        /// <param name="frames">Regions of the tileset to draw, in order.</param>
        /// <param name="frameDuration">Ticks each frame is shown.</param>
        /// <param name="options">Layout, interaction and transition settings.</param>
        protected Sprite(
            string name,
            Rectangle[] frames,
            int frameDuration,
            EntityOptions? options = null
        ) : base(options)
        {
            _name = name;
            _frames = frames;
            _frameDuration = Math.Max(1, frameDuration);
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public override float GetHeight()
        {
            return _frames[0].Height;
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"{_name}-{_key}";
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

            if (_frames.Length > 1)
            {
                _age += 1;
            }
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

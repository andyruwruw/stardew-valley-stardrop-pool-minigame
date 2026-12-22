using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MinigameFramework.Entities;
using MinigameFramework.Enums;
using StardropPool.Constants;
using StardropPool.Render;

namespace StardropPool.Entities.Game
{
    /// <summary>
    /// Ring over a pocket while calling the eight: faint when callable, bright when hovered, gold once called.
    /// </summary>
    class PocketMarker : Entity
    {
        /// <summary>
        /// Tint for a callable pocket.
        /// </summary>
        public static readonly Color Idle = Color.White * 0.45f;

        /// <summary>
        /// Tint for the hovered pocket.
        /// </summary>
        public static readonly Color Hovered = Color.White;

        /// <summary>
        /// Tint for the called pocket.
        /// </summary>
        public static readonly Color Called = Color.Gold;

        /// <summary>
        /// Current tint, or null when hidden.
        /// </summary>
        private Color? _tint;

        /// <summary>
        /// Instantiates a <see cref="PocketMarker"/> centered on a pocket.
        /// </summary>
        /// <param name="center">Pocket center.</param>
        /// <param name="options">Layout settings.</param>
        public PocketMarker(
            Vector2 center,
            EntityOptions? options = null
        ) : base(
            EntityOptions.Merge(options, new EntityOptions
            {
                Position = Position.Absolute,
                Anchor = new Vector2(
                    center.X - TextureConstants.Ball.Highlight.Width / 2f,
                    center.Y - TextureConstants.Ball.Highlight.Height / 2f
                ),
            })
        )
        {
        }

        /// <summary>
        /// Shows the marker with a tint, or hides it with null.
        /// </summary>
        /// <param name="tint">Tint, or null to hide.</param>
        public void SetTint(Color? tint)
        {
            _tint = tint;
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public override float GetHeight()
        {
            return TextureConstants.Ball.Highlight.Height;
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"pocket-marker-{_key}";
        }

        /// <inheritdoc cref="IEntity.GetWidth"/>
        public override float GetWidth()
        {
            return TextureConstants.Ball.Highlight.Width;
        }

        /// <inheritdoc cref="IEntity.ShouldDraw"/>
        public override bool ShouldDraw()
        {
            return _tint.HasValue && base.ShouldDraw();
        }

        /// <inheritdoc cref="Entity.GetRawColor"/>
        protected override Color GetRawColor()
        {
            return _tint ?? Color.Transparent;
        }

        /// <inheritdoc cref="Entity.GetSource"/>
        protected override Rectangle GetSource(Rectangle? overrideSource = null)
        {
            return TextureConstants.Ball.Highlight;
        }

        /// <inheritdoc cref="Entity.GetTileset"/>
        protected override Texture2D? GetTileset()
        {
            return Textures.Tileset.Default;
        }
    }
}

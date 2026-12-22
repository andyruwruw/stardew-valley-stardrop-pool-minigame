using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MinigameFramework.Entities;
using MinigameFramework.Enums;
using StardropPool.Constants;
using StardropPool.Render;

namespace StardropPool.Entities.Game
{
    /// <summary>
    /// A box showing the balls a player has sunk.
    /// </summary>
    class PocketedBallsIndicator : Entity
    {
        /// <summary>
        /// Space in minigame units between the box edge and the first ball.
        /// </summary>
        public const float Inset = 2f;

        /// <summary>
        /// Horizontal distance in minigame units between ball slots.
        /// </summary>
        public const float Spacing = 14f;

        /// <summary>
        /// Display copies of the sunk balls, in order.
        /// </summary>
        protected IList<Ball> _balls;

        /// <summary>
        /// Instantiates a <see cref="PocketedBallsIndicator"/>.
        /// </summary>
        /// <param name="options">Layout, interaction and transition settings.</param>
        public PocketedBallsIndicator(
            EntityOptions? options = null
        ) : base(
            options
        )
        {
            _balls = new List<Ball>();
        }

        /// <summary>
        /// Shows a sunk ball in the next free slot.
        /// </summary>
        /// <param name="number">Number of the sunk ball.</param>
        public void Add(int number)
        {
            Ball display = new Ball(
                options: new EntityOptions
                {
                    Anchor = new Vector2(
                        _anchor.X + Inset + _balls.Count * Spacing,
                        _anchor.Y + (TextureConstants.PocketedBalls.BorderBox.Height - TextureConstants.Ball.Base.White.Height) / 2f
                    ),
                    Position = Position.Absolute,
                    LayerDepth = _layerDepth + 0.002f,
                },
                number: number
            );

            _balls.Add(display);
            Insert(display);
        }

        /// <inheritdoc cref="IEntity.Clear"/>
        public override void Clear()
        {
            base.Clear();
            _balls.Clear();
        }

        /// <summary>
        /// Number of balls shown.
        /// </summary>
        public int Count()
        {
            return _balls.Count;
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public override float GetHeight()
        {
            return TextureConstants.PocketedBalls.BorderBox.Height;
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"pocketed-balls-indicator-{_key}";
        }

        /// <inheritdoc cref="IEntity.GetWidth"/>
        public override float GetWidth()
        {
            return TextureConstants.PocketedBalls.BorderBox.Width;
        }

        /// <inheritdoc cref="Entity.GetSource"/>
        protected override Rectangle GetSource(Rectangle? overrideSource = null)
        {
            return TextureConstants.PocketedBalls.BorderBox;
        }

        /// <inheritdoc cref="Entity.GetTileset"/>
        protected override Texture2D? GetTileset()
        {
            return Textures.Tileset.Default;
        }
    }
}

using Microsoft.Xna.Framework;
using MinigameFramework.Render.Filters.Transitions;
using MinigameFramework.Entities;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using MinigameFramework.Constants;
using MinigameFramework.Enums;
using MinigameFramework.Helpers;
using MinigameFramework.Render.Filters;
using MinigameFramework.Structures.Primitives;

namespace MinigameFramework.Entities.UI
{
    /// <summary>
    /// A solid rectangle of a choice color.
    /// </summary>
    class Solid : Entity
    {
        /// <summary>
        /// Color of the solid.
        /// </summary>
        protected Color _color;

        /// <summary>
        /// Where to display the solid.
        /// </summary>
        protected Structures.Primitives.Rectangle _destination;

        /// <summary>
        /// Instantiates a solid.
        /// </summary>
        /// <param name="color">Color of the solid.</param>
        public Solid(
            Color color,
            EntityOptions? options = null
        ) : base(
            options
        )
        {
            _destination = new Structures.Primitives.Rectangle(
                options?.Anchor ?? Vector2.Zero,
                options?.Width ?? 0f,
                options?.Height ?? 0f
            );
            _color = color;
        }

        /// <summary>
        /// Instantiates a solid.
        /// </summary>
        /// <param name="color">Color of the solid.</param>
        /// <param name="destination">Destination of the solid.</param>
        public Solid(
            Color color,
            Structures.Primitives.Rectangle destination,
            float layerDepth = 0,
            ITransition? enteringTransition = null,
            ITransition? exitingTransition = null
        ) : base(
            new EntityOptions
            {
                Anchor = destination.GetAnchor(),
                LayerDepth = layerDepth,
                EnteringTransition = enteringTransition,
                ExitingTransition = exitingTransition,
                Width = destination.GetWidth(),
                Height = destination.GetHeight(),
            }
        )
        {
            _destination = destination;
            _color = color;
        }

        /// <summary>
        /// Instantiates a solid.
        /// </summary>
        /// <param name="color">Color of the solid.</param>
        /// <param name="destination">Destination of the solid.</param>
        public Solid(
            Color color,
            Microsoft.Xna.Framework.Rectangle destination,
            float layerDepth = 0,
            ITransition? enteringTransition = null,
            ITransition? exitingTransition = null
        ) : base(
            new EntityOptions
            {
                Anchor = new Vector2(
                    destination.X,
                    destination.Y
                ),
                LayerDepth = layerDepth,
                EnteringTransition = enteringTransition,
                ExitingTransition = exitingTransition,
                Width = destination.Width,
                Height = destination.Height,
            }
        )
        {
            _destination = new Structures.Primitives.Rectangle(destination);
            _color = color;
        }

        /// <inheritdoc cref="Entity.DrawSelf"/>
        protected override void DrawSelf(
            SpriteBatch batch,
            Vector2 destination,
            Microsoft.Xna.Framework.Rectangle source,
            Color color,
            float rotation,
            Vector2 origin,
            float scale,
            SpriteEffects effects,
            float layerDepth
        )
        {
            batch.Draw(
                GetTileset(),
                new Microsoft.Xna.Framework.Rectangle(
                    (int)destination.X,
                    (int)destination.Y,
                    (int)(GetWidth() * scale),
                    (int)(GetHeight() * scale)
                ),
                source,
                color,
                rotation,
                origin,
                effects,
                layerDepth
            );
        }

        /// <inheritdoc cref="IEntity.GetBoundary()"/>
        public override IRange GetBoundary()
        {
            return _destination;
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public override float GetHeight()
        {
            return _destination.GetHeight();
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"solid-{_key}";
        }

        /// <inheritdoc cref="IEntity.GetWidth"/>
        public override float GetWidth()
        {
            return _destination.GetWidth();
        }

        /// <summary>
        /// Sets the solid color to a new color.
        /// </summary>
        /// <param name="color">The new color.</param>
        public void SetColor(Color color)
        {
            _color = color;
        }

        /// <inheritdoc cref="Entity.DrawDebug"/>
        protected override void DrawDebug(SpriteBatch batch)
        {
            Structures.Primitives.Rectangle boundary = (Structures.Primitives.Rectangle)GetBoundary();

            RenderHelpers.DrawDebugRectangle(
                batch,
                new Structures.Primitives.Rectangle(boundary.GetRawXnaRectangle())
            );
        }

        /// <inheritdoc cref="Entity.GetRawColor"/>
        protected override Color GetRawColor()
        {
            return _color;
        }

        /// <summary>
        /// We need a rectangle as a destination.
        /// </summary>
        protected virtual Microsoft.Xna.Framework.Rectangle GetRawRectangleDestination()
        {
            return _destination.GetRawXnaRectangle();
        }

        /// <inheritdoc cref="Entity.GetSource"/>
        protected override Microsoft.Xna.Framework.Rectangle GetSource(Microsoft.Xna.Framework.Rectangle? overrideSource = null)
        {
            return Game1.staminaRect.Bounds;
        }

        /// <summary>
        /// We need a rectangle as a destination.
        /// </summary>
        protected virtual Microsoft.Xna.Framework.Rectangle GetRectangleDestination(Microsoft.Xna.Framework.Rectangle? overrideDestination = null)
        {
            // We aren't really set up to filter rectangles.
            return overrideDestination == null ? GetRawRectangleDestination() : (Microsoft.Xna.Framework.Rectangle)overrideDestination;
        }

        /// <inheritdoc cref="Entity.GetTileset"/>
        protected override Texture2D? GetTileset()
        {
            return Game1.staminaRect;
        }
    }
}

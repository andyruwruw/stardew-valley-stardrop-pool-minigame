using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MinigameFramework.Attributes;
using MinigameFramework.Constants;
using MinigameFramework.Entities;
using MinigameFramework.Enums;
using MinigameFramework.Helpers;
using MinigameFramework.Render.Filters;
using MinigameFramework.Structures.Primitives;
using StardewValley;
using StardropPool.Constants;
using StardropPool.Enums;
using StardropPool.Render;
using StardropPool.Render.Filters.Animations;
using StardropPool.Simulation;

namespace StardropPool.Entities.Game
{
    class Ball : Entity
    {
        /// <summary>
        /// Filter for ball highlighting.
        /// </summary>
        protected static IFilter _flashingFilter = new BallFlashingAnimation("static");

        /// <summary>
        /// Orientation of the ball.
        /// </summary>
        protected Orientation _orientation;

        /// <summary>
        /// Physical attributes of the ball.
        /// </summary>
        protected Physics _physics;

        /// <summary>
        /// Ball number.
        /// </summary>
        protected int _number;

        /// <summary>
        /// Radius of the ball.
        /// </summary>
        protected float _radius;

        /// <summary>
        /// Whether the ball is flashing.
        /// </summary>
        protected bool _isFlashing;

        /// <summary>
        /// Whether the ball is highlighted.
        /// </summary>
        protected bool _isHighlighted;

        /// <summary>
        /// Whether the ball is pocketed.
        /// </summary>
        protected bool _isPocketed;

        /// <summary>
        /// Graphical spinning unrelated to gameplay.
        /// </summary>
        protected bool _isSpinning;

        /// <summary>
        /// Instantiates a ball.
        /// </summary>
        public Ball(
            EntityOptions? options = null,
            int number = 0,
            bool isFlashing = false,
            bool isHighlighted = false,
            bool isPocketed = false,
            bool isSpinning = false
        ) : base(
            options
        ) {
            _number = number;
            _isFlashing = isFlashing;
            _isHighlighted = isHighlighted;
            _isPocketed= isPocketed;
            _isSpinning = isSpinning;
            _radius = GameConstants.Ball.Radius;

            _orientation = new Orientation(_radius);
            _physics = new Physics(GetCenter());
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
            Vector2 adjustedDestination = Vector2.Subtract(
                destination,
                new Vector2(
                    RenderConstants.Entities.Ball.MarginLeft * RenderHelpers.TileScale(),
                    RenderConstants.Entities.Ball.MarginTop * RenderHelpers.TileScale()
                )
            );

            DrawBase(
                batch,
                adjustedDestination,
                source,
                color,
                rotation,
                origin,
                scale,
                effects,
                layerDepth
            );

            if (GetBallType() != BallType.White)
            {
                DrawCore(
                    batch,
                    adjustedDestination,
                    color,
                    rotation,
                    origin,
                    scale,
                    effects,
                    layerDepth
                );

                DrawStripes(
                    batch,
                    adjustedDestination,
                    color,
                    rotation,
                    origin,
                    scale,
                    effects,
                    layerDepth
                );
            }

            DrawShadows(
                batch,
                adjustedDestination,
                color,
                rotation,
                origin,
                scale,
                effects,
                layerDepth
            );

            if (IsHighlighted() || IsFlashing())
            {
                DrawHighlight(
                    batch,
                    adjustedDestination,
                    color,
                    rotation,
                    origin,
                    scale,
                    effects,
                    layerDepth
                );
            }
        }

        /// <summary>
        /// Gets the ball's type.
        /// </summary>
        public BallType GetBallType()
        {
            return BallNumbers.GetGroup(_number);
        }

        /// <inheritdoc cref="Entity.GetBoundary"/>
        public override IRange GetBoundary()
        {
            return new Circle(
                GetCenter(),
                GetRadius()
            );
        }

        /// <summary>
        /// Gets the ball's color.
        /// </summary>
        public BallColor GetBallColor()
        {
            if (_number == 0)
            {
                return BallColor.White;
            }

            switch (MiscellaneousHelpers.Modulo(
                _number,
                8
            )) {
                case 1:
                    return BallColor.Yellow;
                case 2:
                    return BallColor.Blue;
                case 3:
                    return BallColor.Red;
                case 4:
                    return BallColor.Purple;
                case 5:
                    return BallColor.Orange;
                case 6:
                    return BallColor.Green;
                case 7:
                    return BallColor.Maroon;
                default:
                    return BallColor.Black;
            }
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public override float GetHeight()
        {
            return TextureConstants.Ball.Base.White.Height;
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"ball-{GetBallType()}-{_number}-{_key}";
        }

        /// <summary>
        /// Gets the ball's orientation.
        /// </summary>
        public Orientation GetOrientation()
        {
            return _orientation;
        }

        /// <summary>
        /// Number printed on the ball, 0 for the cue ball.
        /// </summary>
        public int GetNumber()
        {
            return _number;
        }

        /// <summary>
        /// Retrieves the ball's radius.
        /// </summary>
        public float GetRadius()
        {
            return _radius;
        }

        /// <inheritdoc cref="IEntity.GetWidth"/>
        public override float GetWidth()
        {
            return TextureConstants.Ball.Base.White.Width;
        }

        /// <summary>
        /// Position and velocity of the ball's center.
        /// </summary>
        public Physics GetPhysics()
        {
            return _physics;
        }

        /// <summary>
        /// Whether the ball is still rolling.
        /// </summary>
        public bool IsMoving()
        {
            return !_isPocketed && _physics.GetVelocity() != Vector2.Zero;
        }

        /// <summary>
        /// Rotates the ball's face as it travels.
        /// </summary>
        /// <param name="displacement">Distance traveled this step.</param>
        public void Roll(Vector2 displacement)
        {
            _orientation.Roll(displacement);
        }

        /// <summary>
        /// Moves the ball so its center sits at a point, keeping physics in sync.
        /// </summary>
        /// <param name="center">New center in minigame coordinates.</param>
        public void SetCenter(Vector2 center)
        {
            _physics.SetPosition(center);
            SetAnchor(new Vector2(
                center.X - GetWidth() / 2f,
                center.Y - GetHeight() / 2f
            ));
        }

        /// <inheritdoc cref="IEntity.ShouldDraw"/>
        public override bool ShouldDraw()
        {
            return !_isPocketed && base.ShouldDraw();
        }

        /// <summary>
        /// Whether the pool ball is flashing.
        /// </summary>
        public bool IsFlashing()
        {
            return _isFlashing;
        }

        /// <summary>
        /// Whether the pool ball is highlighted.
        /// </summary>
        public bool IsHighlighted()
        {
            return _isHighlighted;
        }

        /// <summary>
        /// Whether the pool ball is pocketed.
        /// </summary>
        public bool IsPocketed()
        {
            return _isPocketed;
        }

        /// <summary>
        /// Whether the pool ball is spinning.
        /// </summary>
        public bool IsSpinning()
        {
            return _isSpinning;
        }

        /// <summary>
        /// Sets whether the ball is flashing.
        /// </summary>
        public void SetFlashing(bool isFlashing)
        {
            _isFlashing = isFlashing;
        }

        /// <summary>
        /// Sets whether the ball is highlighted.
        /// </summary>
        public void SetHighlighted(bool isHighlighted)
        {
            _isHighlighted = isHighlighted;
        }

        /// <summary>
        /// Changes the number (and maybe type) of the ball.
        /// </summary>
        public void SetNumber(int number)
        {
            _number = number;
        }

        /// <summary>
        /// Sets whether the ball is pocketed.
        /// </summary>
        public void SetPocketed(bool isPocketed)
        {
            _isPocketed = isPocketed;
        }

        /// <summary>
        /// Sets whether the ball is spinning.
        /// </summary>
        public void SetSpinning(bool isSpinning)
        {
            _isSpinning = isSpinning;

            if (!_isSpinning)
            {
                _orientation = new Orientation(_radius);
            }
        }

        /// <summary>
        /// Switches the ball from solids to stripes.
        /// </summary>
        public void SwitchType(int number)
        {
            if (_number == 0)
            {
                return;
            }

            if (_number == 8)
            {
                _number = 15;
            }
            else if (_number < 9)
            {
                _number = _number + 8;
            } else
            {
                _number = _number - 8;
            }
        }

        /// <inheritdoc cref="EntityPhysics.Update"/>
        public override void Update(GameTime time)
        {
            base.Update(time);

            if (IsSpinning()) {
                _orientation.Roll(Vector2.Multiply(
                    new Vector2(
                        GameConstants.BallButton.HoverRotationalSpeed,
                        0
                    ),
                    (float)time.ElapsedGameTime.TotalMilliseconds / 16f
                ));
            }
        }

        /// <summary>
        /// Draws the base object.
        /// </summary>
        protected void DrawBase(
            SpriteBatch batch,
            Vector2 destination,
            Microsoft.Xna.Framework.Rectangle source,
            Color color,
            float rotation,
            Vector2 origin,
            float scale,
            SpriteEffects effects,
            float layerDepth
        ) {
            batch.Draw(
                GetTileset(),
                destination,
                source,
                color,
                rotation,
                origin,
                scale,
                effects,
                layerDepth
            );
        }

        /// <summary>
        /// Draws the white core.
        /// </summary>
        protected void DrawCore(
            SpriteBatch batch,
            Vector2 destination,
            Color color,
            float rotation,
            Vector2 origin,
            float scale,
            SpriteEffects effects,
            float layerDepth
        ) {
            batch.Draw(
                GetTileset(),
                destination,
                GetCoreSource(),
                color,
                rotation,
                origin,
                scale,
                effects,
                layerDepth + 0.0001f
            );
        }

        /// <inheritdoc cref="Entity.DrawDebug"/>
        protected override void DrawDebug(SpriteBatch batch)
        {
            RenderHelpers.DrawDebugPoint(
                batch,
                GetCenter()
            );

            RenderHelpers.DrawDebugPhysics(
                batch,
                _physics
            );

            RenderHelpers.DrawDebugCircle(
                batch,
                GetCenter(),
                ((Circle)GetBoundary()).GetRadius(),
                Color.Gold
            );

            RenderHelpers.DrawDebugCircle(
                batch,
                GetCenter(),
                ((Circle)GetBoundary()).GetRadius() * 2,
                Color.White
            );
        }

        /// <summary>
        /// Draws the highlighted portion of the ball.
        /// </summary>
        protected void DrawHighlight(
            SpriteBatch batch,
            Vector2 destination,
            Color color,
            float rotation,
            Vector2 origin,
            float scale,
            SpriteEffects effects,
            float layerDepth
        ) {
            batch.Draw(
                GetTileset(),
                destination,
                TextureConstants.Ball.Highlight,
                IsFlashing() ? Ball._flashingFilter.GetColor(color) : color,
                rotation,
                origin,
                scale,
                effects,
                layerDepth + 0.0003f
            );
        }

        /// <summary>
        /// Draws the ball shadow.
        /// </summary>
        protected void DrawShadows(
            SpriteBatch batch,
            Vector2 destination,
            Color color,
            float rotation,
            Vector2 origin,
            float scale,
            SpriteEffects effects,
            float layerDepth
        ) {
            batch.Draw(
                GetTileset(),
                destination,
                TextureConstants.Ball.Shadow,
                color,
                rotation,
                origin,
                scale,
                effects,
                layerDepth + 0.0002f
            );
        }

        /// <summary>
        /// Draws the ball's stripes if applicable.
        /// </summary>
        protected void DrawStripes(
            SpriteBatch batch,
            Vector2 destination,
            Color color,
            float rotation,
            Vector2 origin,
            float scale,
            SpriteEffects effects,
            float layerDepth
        ) {
            if (GetBallType() == BallType.Stripped)
            {
                batch.Draw(
                    GetTileset(),
                    destination,
                    GetStripeSource(),
                    color,
                    rotation,
                    origin,
                    scale,
                    effects,
                    layerDepth + 0.0001f);
            }
        }

        /// <summary>
        /// Retrieves the source for the core.
        /// </summary>
        protected Microsoft.Xna.Framework.Rectangle GetCoreSource()
        {
            return Textures.GetBallCoreBounds(GetOrientation().GetFace());
        }

        /// <inheritdoc cref="Entity.GetRawDestination"/>
        //protected override Vector2 GetRawDestination()
        //{
        //    Vector2 topLeft = GetTopLeft();

        //    return RenderHelpers.ConvertAdjustedScreenToRaw(new Vector2(
        //        topLeft.X - RenderConstants.Entities.Ball.MarginLeft,
        //        topLeft.Y - RenderConstants.Entities.Ball.MarginTop
        //    ));
        //}

        /// <inheritdoc cref="Entity.GetRawSource"/>
        protected override Microsoft.Xna.Framework.Rectangle GetSource(Microsoft.Xna.Framework.Rectangle? overrideSource = null)
        {
            return Textures.GetBallBase(GetBallColor());
        }

        /// <summary>
        /// Retrieves the source for the stripes if needed.
        /// </summary>
        protected Microsoft.Xna.Framework.Rectangle GetStripeSource()
        {
            return Textures.GetBallStripesBounds(GetOrientation().GetFace());
        }

        /// <inheritdoc cref="Entity.GetTileset"/>
        protected override Texture2D? GetTileset()
        {
            return Textures.Tileset.Default;
        }
    }
}

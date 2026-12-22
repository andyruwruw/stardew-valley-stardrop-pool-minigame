using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MinigameFramework.Entities;
using MinigameFramework.Enums;
using StardropPool.Constants;
using StardropPool.Enums;
using StardropPool.Render;

namespace StardropPool.Entities.Game
{
    /// <summary>
    /// The cue stick: aims around the cue ball, then pulls back as power builds.
    /// </summary>
    /// <remarks>
    /// The anchor is the cue ball's center. The sprite is assumed to point right, tip at its right edge.
    /// </remarks>
    class Cue : Entity
    {
        /// <summary>
        /// Gap in minigame units between the tip and the cue ball at zero power.
        /// </summary>
        public const float RestingGap = 2f;

        /// <summary>
        /// Extra pull back in minigame units at full power.
        /// </summary>
        public const float MaximumPullBack = 24f;

        /// <summary>
        /// Radians of the power oscillation per tick.
        /// </summary>
        public const float PowerCycleSpeed = 0.05f;

        /// <summary>
        /// Power gained per tick when charging toward a set power.
        /// </summary>
        public const float ChargeStep = 0.02f;

        /// <summary>
        /// Region of the tileset to draw.
        /// </summary>
        private Rectangle _source;

        /// <summary>
        /// Unit direction the shot will travel.
        /// </summary>
        private Vector2 _direction = Vector2.UnitX;

        /// <summary>
        /// Current power from 0 to 1.
        /// </summary>
        private float _power = 0f;

        /// <summary>
        /// Ticks spent charging power.
        /// </summary>
        private int _chargeTicks = 0;

        /// <summary>
        /// Power to stop at when charging toward a set power, or null to oscillate.
        /// </summary>
        private float? _targetPower;

        /// <summary>
        /// What the cue is doing.
        /// </summary>
        private CueState _state = CueState.Invisible;

        /// <summary>
        /// Instantiates a <see cref="Cue"/>.
        /// </summary>
        /// <param name="options">Layout, interaction and transition settings.</param>
        /// <param name="source">Cue sprite, defaults to the basic cue.</param>
        public Cue(
            EntityOptions? options = null,
            Rectangle? source = null
        ) : base(
            EntityOptions.Merge(options, new EntityOptions { Position = Position.Absolute })
        )
        {
            _source = source ?? TextureConstants.Cue.Basic;
        }

        /// <summary>
        /// Starts aiming around a ball.
        /// </summary>
        /// <param name="center">Center of the cue ball.</param>
        public void BeginAiming(Vector2 center)
        {
            SetAnchor(center);
            _power = 0f;
            _targetPower = null;
            _chargeTicks = 0;
            _state = CueState.Angle;
        }

        /// <summary>
        /// Points the shot along a direction.
        /// </summary>
        /// <param name="direction">Direction of travel, need not be normalized.</param>
        public void Aim(Vector2 direction)
        {
            if (direction != Vector2.Zero)
            {
                _direction = Vector2.Normalize(direction);
            }
        }

        /// <summary>
        /// Locks the angle and starts the power meter.
        /// </summary>
        /// <param name="targetPower">Power to draw back to and hold, for computer players; null oscillates for people.</param>
        public void BeginCharging(float? targetPower = null)
        {
            _state = CueState.Power;
            _chargeTicks = 0;
            _power = 0f;
            _targetPower = targetPower.HasValue ? MathHelper.Clamp(targetPower.Value, 0f, 1f) : null;
        }

        /// <summary>
        /// Whether a charge toward a set power has reached it.
        /// </summary>
        public bool IsCharged()
        {
            return _targetPower.HasValue && _power >= _targetPower.Value;
        }

        /// <summary>
        /// Swaps the cue sprite, such as when the turn passes to a player with their own cue.
        /// </summary>
        /// <param name="source">Cue sprite.</param>
        public void SetSource(Rectangle source)
        {
            _source = source;
        }

        /// <summary>
        /// Hides the cue after a shot.
        /// </summary>
        public void Hide()
        {
            _state = CueState.Invisible;
        }

        /// <summary>
        /// Unit direction the shot will travel.
        /// </summary>
        public Vector2 GetDirection()
        {
            return _direction;
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public override float GetHeight()
        {
            return _source.Height;
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"cue-{_key}";
        }

        /// <summary>
        /// Current power from 0 to 1.
        /// </summary>
        public float GetPower()
        {
            return _power;
        }

        /// <summary>
        /// What the cue is doing.
        /// </summary>
        public CueState GetState()
        {
            return _state;
        }

        /// <inheritdoc cref="IEntity.GetWidth"/>
        public override float GetWidth()
        {
            return _source.Width;
        }

        /// <inheritdoc cref="IEntity.ShouldDraw"/>
        public override bool ShouldDraw()
        {
            return _state != CueState.Invisible && base.ShouldDraw();
        }

        /// <inheritdoc cref="IEntity.Update"/>
        public override void Update(GameTime time)
        {
            base.Update(time);

            if (_state != CueState.Power)
            {
                return;
            }

            _chargeTicks += 1;
            _power = _targetPower.HasValue
                ? Math.Min(_targetPower.Value, _power + ChargeStep)
                : (1f - (float)Math.Cos(_chargeTicks * PowerCycleSpeed)) / 2f;
        }

        /// <inheritdoc cref="Entity.DrawSelf"/>
        protected override void DrawSelf(
            SpriteBatch batch,
            Vector2 destination,
            Rectangle source,
            Color color,
            float rotation,
            Vector2 origin,
            float scale,
            SpriteEffects effects,
            float layerDepth
        )
        {
            Texture2D? tileset = GetTileset();

            if (tileset == null)
            {
                return;
            }

            float gap = GameConstants.Ball.Radius + RestingGap + _power * MaximumPullBack;

            batch.Draw(
                tileset,
                destination,
                source,
                color,
                (float)Math.Atan2(_direction.Y, _direction.X) + rotation,
                new Vector2(source.Width + gap, source.Height / 2f),
                scale,
                effects,
                layerDepth
            );
        }

        /// <inheritdoc cref="Entity.GetSource"/>
        protected override Rectangle GetSource(Rectangle? overrideSource = null)
        {
            return _source;
        }

        /// <inheritdoc cref="Entity.GetTileset"/>
        protected override Texture2D? GetTileset()
        {
            return Textures.Tileset.Default;
        }
    }
}

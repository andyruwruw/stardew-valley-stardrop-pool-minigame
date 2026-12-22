using Microsoft.Xna.Framework;
using MinigameFramework.Entities.UI;
using MinigameFramework.Enums;
using MinigameFramework.Render.Filters;

namespace MinigameFramework.Entities.Popups
{
    /// <summary>
    /// A general popup, any entities that appear for a short time over everything else.
    /// </summary>
    class Popup : Section
    {
        /// <summary>
        /// Popups draw over the rest of a scene unless told otherwise.
        /// </summary>
        public const float DefaultLayerDepth = 0.05f;

        /// <summary>
        /// Ticks to wait after <see cref="Show"/> before drawing.
        /// </summary>
        protected int _delay = 0;

        /// <summary>
        /// Ticks since the popup was shown.
        /// </summary>
        protected int _age = 0;

        /// <summary>
        /// Ticks to stay on screen after the delay, 0 or less to stay until dismissed.
        /// </summary>
        protected int _lifetime = 100;

        /// <summary>
        /// Whether to show the popup instantly.
        /// </summary>
        protected bool _visible = false;

        /// <summary>
        /// Whether the popup can be dismissed.
        /// </summary>
        protected bool _dismissable = true;

        /// <summary>
        /// Instantiates a new <see cref="Popup"/>.
        /// </summary>
        public Popup(
            EntityOptions? options = null,
            bool? visible = false,
            int? delay = 0,
            int? lifetime = 100,
            bool? dismissable = true
        ) : base(
            EntityOptions.Merge(options, new EntityOptions { Position = Position.Fixed, LayerDepth = DefaultLayerDepth })
        )
        {
            _delay = delay ?? 0;
            _lifetime = lifetime ?? 100;
            _visible = visible ?? false;
            _dismissable = dismissable ?? true;
        }

        /// <summary>
        /// Closes the popup.
        /// </summary>
        public void Dismiss()
        {
            SetTransitionState(
                TransitionState.Exiting,
                true
            );
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"popup-{_key}";
        }

        /// <summary>
        /// Whether the popup is dismissable.
        /// </summary>
        public bool IsDismissable() {
            return _dismissable;
        }

        /// <summary>
        /// Whether the popup is visible.
        /// </summary>
        public bool IsVisible() {
            return _visible;
        }

        /// <inheritdoc cref="IEntity.ShouldDrawChildren"/>
        public override bool ShouldDrawChildren()
        {
            return true;
        }

        /// <inheritdoc cref="IEntity.ShouldDrawSelf"/>
        public override bool ShouldDrawSelf()
        {
            return false;
        }

        /// <summary>
        /// Shows the popup.
        /// </summary>
        public void Show()
        {
            _visible = true;
            _age = 0;

            SetTransitionState(
                TransitionState.Entering,
                true
            );
        }

        /// <inheritdoc cref="IEntity.ShouldDraw"/>
        public override bool ShouldDraw()
        {
            return _visible && _age >= _delay && base.ShouldDraw();
        }

        /// <inheritdoc cref="IEntity.Update"/>
        public override void Update(GameTime time)
        {
            base.Update(time);

            if (!_visible)
            {
                return;
            }

            if (GetTransitionState() == TransitionState.Dead)
            {
                _visible = false;
                return;
            }

            _age += 1;

            if (_lifetime > 0
                && _age >= _delay + _lifetime
                && GetTransitionState() == TransitionState.Present)
            {
                Dismiss();
            }
        }
    }
}

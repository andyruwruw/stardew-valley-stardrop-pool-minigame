using Microsoft.Xna.Framework;
using MinigameFramework.Render.Filters.Transitions;
using MinigameFramework.Entities;
using Microsoft.Xna.Framework.Graphics;
using MinigameFramework.Constants;
using MinigameFramework.Enums;
using MinigameFramework.Helpers;
using MinigameFramework.Render.Filters;
using MinigameFramework.Utilities;

namespace MinigameFramework.Entities.UI.Buttons
{
    /// <summary>
    /// Clickable fun text!
    /// </summary>
    class Button : Entity
    {
        /// <summary>
        /// Whether the <see cref="Button"/> is disabled.
        /// </summary>
        protected bool _disabled;

        /// <summary>
        /// The text displayed.
        /// </summary>
        protected string _text;

        /// <summary>
        /// <see cref="Text"/> displayed for <see cref="Button"/>.
        /// </summary>
        protected Text.Text _content;

        /// <summary>
        /// Instantiates a <see cref="Button"/>.
        /// </summary>
        /// <param name="text"><see cref="Text"/> displayed for <see cref="Button"/></param>
        /// <param name="isCentered">Whether the <see cref="Text"/> is centered</param>
        public Button(
            string text,
            EntityOptions? options = null,
            float scale = 1f
        ) : base(
            options
        ) {
            _disabled = false;

            _text = text;
            _content = CreateTextEntity(
                text,
                options?.Anchor ?? Vector2.Zero,
                options?.LayerDepth ?? 0f,
                options?.MaxWidth > 0f ? (float)options.MaxWidth : float.MaxValue,
                scale,
                options?.Center ?? false
            );

            _children.Add(_content);
        }

        /// <summary>
        /// Disable the button manually.
        /// </summary>
        public void Disable()
        {
            _disabled = true;
        }

        /// <summary>
        /// Enable the button manually.
        /// </summary>
        public void Enable()
        {
            _disabled = false;
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public override float GetHeight()
        {
            return _content.GetHeight();
        }

        /// <inheritdoc cref="Entity.GetName"/>
        public override string GetName()
        {
            return $"basic-button-{_key}";
        }

        /// <summary>
        /// Retrieves the text displayed.
        /// </summary>
        public string GetText()
        {
            return _text;
        }

        /// <inheritdoc cref="IEntity.GetWidth"/>
        public override float GetWidth()
        {
            return _content.GetWidth() + 2f;
        }

        /// <inheritdoc cref="Entity.HandleClick"/>
        public override void HandleClick()
        {
            Sounds.PlaySound(GenericSoundConstants.ButtonClick);
        }

        /// <inheritdoc cref="IEntity.HandleHover"/>
        public override void HandleHover()
        {
            base.HandleHover();
            _content.HandleHover();

            Sounds.PlaySound(GenericSoundConstants.ButtonHover);
        }

        /// <inheritdoc cref="IEntity.HandleUnhover"/>
        public override void HandleUnhover()
        {
            base.HandleUnhover();
            _content.HandleUnhover();
        }

        /// <summary>
        /// Whether the button is currently disabled.
        /// </summary>
        public bool isDisabled()
        {
            return _disabled;
        }

        /// <inheritdoc cref="IEntity.SetAnchor"/>
        public override void SetAnchor(Vector2 anchor)
        {
            base.SetAnchor(anchor);

            _content.SetAnchor(anchor);
        }

        /// <inheritdoc cref="Entity.SetTransitionState"/>
        public override void SetTransitionState(
            TransitionState transitionState,
            bool start = false
        ) {
            base.SetTransitionState(
                transitionState,
                start
            );
            _content.SetTransitionState(
                transitionState,
                true
            );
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
        /// Creates the text entity.
        /// </summary>
        protected Text.Text CreateTextEntity(
            string text,
            Vector2 anchor,
            float layerDepth = 0,
            float maxWidth = float.MaxValue,
            float scale = 1f,
            bool isCentered = false
        )
        {
            return new Text.Text(
                text,
                scale: scale,
                isCentered: isCentered,
                options: new EntityOptions
                {
                    Anchor = anchor,
                    LayerDepth = layerDepth,
                    MaxWidth = maxWidth,
                }
            );
        }

        /// <inheritdoc cref="Entity.DrawDebug"/>
        protected override void DrawDebug(SpriteBatch batch)
        {
            RenderHelpers.DrawDebugRectangle(
                batch,
                (Structures.Primitives.Rectangle)GetBoundary()
            );
        }
    }
}

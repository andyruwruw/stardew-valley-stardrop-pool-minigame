using Microsoft.Xna.Framework;
using MinigameFramework.Render.Filters.Transitions;
using Microsoft.Xna.Framework.Graphics;
using MinigameFramework.Constants;
using MinigameFramework.Entities;
using MinigameFramework.Entities.UI.Buttons;
using MinigameFramework.Enums;
using MinigameFramework.Render.Filters;
using MinigameFramework.Utilities;
using StardropPool.Constants;
using StardropPool.Entities.Game;

namespace StardropPool.Entities.UI.Buttons
{
    class BallButton : Entity
    {
        /// <summary>
        /// Ball entity of the component.
        /// </summary>
        protected Ball _ball;

        /// <summary>
        /// Button entity of the component.
        /// </summary>
        protected Button _button;

        /// <summary>
        /// Instantiates a ball themed button.
        /// </summary>
        /// <param name="options">Layout, interaction and transition settings.</param>
        /// <param name="text"><see cref="Text"/> displayed for <see cref="Button"/></param>
        /// <param name="number">Ball number.</param>
        /// <param name="scale">Scale of the button.</param>
        /// <param name="isCentered">Whether the <see cref="Text"/> is centered</param>
        public BallButton(
            EntityOptions? options = null,
            string? text = "",
            int? number = 0,
            float? scale = 1f,
            bool? isCentered = false
        ) : base(
            options
        )
        {
            Vector2 resolvedAnchor = options?.Anchor ?? Vector2.Zero;

            _button = CreateButtonEntity(
                text ?? "",
                resolvedAnchor,
                options?.LayerDepth ?? 0f,
                options?.MaxWidth > 0f ? (float)options.MaxWidth : float.MaxValue,
                scale ?? 1f,
                isCentered ?? false
            );
            _ball = CreateBallEntity(
                resolvedAnchor,
                number ?? 0,
                options?.LayerDepth ?? 0f
            );

            SetAnchor(resolvedAnchor);

            _children.Add(_ball);
            _children.Add(_button);
        }

        /// <summary>
        /// Disable the button manually.
        /// </summary>
        public void Disable()
        {
            _button.Disable();
        }

        /// <summary>
        /// Enable the button manually.
        /// </summary>
        public void Enable()
        {
            _button.Enable();
        }

        /// <summary>
        /// Retrieves the ball entity.
        /// </summary>
        public Ball GetBall()
        {
            return _ball;
        }

        /// <summary>
        /// Retrieves the button entity.
        /// </summary>
        public Button GetButton()
        {
            return _button;
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public override float GetHeight()
        {
            return Math.Max(
                _ball.GetHeight(),
                _button.GetHeight()
            );
        }

        /// <inheritdoc cref="Entity.GetName"/>
        public override string GetName()
        {
            return $"ball-button-{_key}";
        }

        /// <summary>
        /// Retrieves the text displayed.
        /// </summary>
        public string GetText()
        {
            return _button.GetText();
        }

        /// <inheritdoc cref="IEntity.GetWidth"/>
        public override float GetWidth()
        {
            return _ball.GetWidth() + RenderConstants.Entities.BallButton.InnerPadding  + _button.GetWidth();
        }

        /// <inheritdoc cref="IEntity.HandleHover"/>
        public override void HandleHover()
        {
            base.HandleHover();

            _ball.SetSpinning(true);
            _button.HandleHover();
        }

        /// <inheritdoc cref="IEntity.HandleUnhover"/>
        public override void HandleUnhover()
        {
            base.HandleUnhover();

            _ball.SetSpinning(false);
            _button.HandleUnhover();
        }

        /// <inheritdoc cref="Entity.HandleClick"/>
        public override void HandleClick()
        {
            base.HandleClick();

            Sounds.PlaySound(GenericSoundConstants.ButtonClick);
        }

        /// <summary>
        /// Whether the button is currently disabled.
        /// </summary>
        public bool isDisabled()
        {
            return _button.isDisabled();
        }

        /// <inheritdoc cref="IEntity.IsHoverable"/>
        public override bool IsHoverable()
        {
            return true;
        }

        /// <inheritdoc cref="IEntity.IsInteractable"/>
        public override bool IsInteractable()
        {
            return true;
        }

        /// <inheritdoc cref="IEntity.SetAnchor"/>
        public override void SetAnchor(Vector2 anchor)
        {
            base.SetAnchor(anchor);

            _button.SetAnchor(new Vector2(
                GetAnchor().X + (GameConstants.Ball.Radius * 2) + RenderConstants.Entities.BallButton.InnerPadding,
                GetAnchor().Y + ((GetHeight() - _button.GetHeight()) / 2)
            ));
            _ball.SetAnchor(new Vector2(
                GetAnchor().X + GameConstants.Ball.Radius,
                GetAnchor().Y + ((GetHeight() - _ball.GetHeight()) / 2)
            ));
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
        /// Creates the button entity.
        /// </summary>
        protected Button CreateButtonEntity(
            string text,
            Vector2 anchor,
            float layerDepth = 0,
            float maxWidth = float.MaxValue,
            float scale = 1f,
            bool isCentered = false
        )
        {
            return new Button(
                text,
                scale: scale,
                options: new EntityOptions
                {
                    Anchor = new Vector2(
                        anchor.X + (GameConstants.Ball.Radius * 2) + RenderConstants.Entities.BallButton.InnerPadding,
                        anchor.Y
                    ),
                    Position = Position.Absolute,
                    LayerDepth = layerDepth,
                    Center = isCentered,
                    MaxWidth = maxWidth,
                }
            );
        }

        /// <summary>
        /// Creates the ball entity.
        /// </summary>
        protected Ball CreateBallEntity(
            Vector2 anchor,
            int number = 0,
            float layerDepth = 0
        )
        {
            return new Ball(
                number: number,
                options: new EntityOptions
                {
                    Anchor = new Vector2(
                        anchor.X + GameConstants.Ball.Radius,
                        anchor.Y + (_button.GetHeight() / 2)
                    ),
                    Position = Position.Absolute,
                    LayerDepth = layerDepth,
                }
            );
        }
    }
}

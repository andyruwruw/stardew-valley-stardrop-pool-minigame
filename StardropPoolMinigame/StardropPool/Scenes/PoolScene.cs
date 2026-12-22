using Microsoft.Xna.Framework;
using MinigameFramework.Constants;
using MinigameFramework.Entities;
using MinigameFramework.Entities.UI.Text;
using MinigameFramework.Enums;
using MinigameFramework.Render.Filters;
using MinigameFramework.Scenes;
using MinigameFramework.Utilities;
using StardropPool.Constants;
using StardropPool.Entities.UI.Buttons;

namespace StardropPool.Scenes
{
    /// <summary>
    /// Shared helpers for the minigame's menu style scenes.
    /// </summary>
    abstract class PoolScene : Scene
    {
        /// <summary>
        /// Vertical distance between stacked menu buttons.
        /// </summary>
        public const float ButtonSpacing = RenderConstants.MainMenuScene.Buttons.Height;

        /// <summary>
        /// Widest spoken line before it wraps.
        /// </summary>
        public const float SpeechWidth = 340f;

        /// <summary>
        /// Creates text centered horizontally on the screen.
        /// </summary>
        /// <param name="key">Entity key.</param>
        /// <param name="text">Text to show.</param>
        /// <param name="y">Top of the text in minigame coordinates.</param>
        /// <param name="layerDepth">Layer depth.</param>
        /// <param name="maxWidth">Widest the text may run before wrapping, 0 for no limit.</param>
        protected static Text CreateCenteredText(
            string key,
            string text,
            float y,
            float layerDepth = 0.0050f,
            float maxWidth = 0f
        )
        {
            Text entity = new Text(
                text,
                options: new EntityOptions
                {
                    Key = key,
                    Anchor = new Vector2(0f, y),
                    LayerDepth = layerDepth,
                    MaxWidth = maxWidth,
                }
            );

            CenterHorizontally(entity, y);

            return entity;
        }

        /// <summary>
        /// Moves an entity so it is centered horizontally on the screen.
        /// </summary>
        /// <param name="entity">Entity to move.</param>
        /// <param name="y">Top of the entity in minigame coordinates.</param>
        protected static void CenterHorizontally(
            IEntity entity,
            float y
        )
        {
            entity.SetAnchor(new Vector2(
                (GenericRenderConstants.MinigameScreen.Width - entity.GetWidth()) / 2f,
                y
            ));
        }

        /// <summary>
        /// Creates a ball themed menu button centered on the screen.
        /// </summary>
        /// <param name="key">Entity key.</param>
        /// <param name="text">Button label.</param>
        /// <param name="number">Ball number shown beside the label.</param>
        /// <param name="y">Top of the button in minigame coordinates.</param>
        /// <param name="index">Position in the menu, staggers the entrance.</param>
        /// <param name="onClick">Click handler.</param>
        protected static BallButton CreateMenuButton(
            string key,
            string text,
            int number,
            float y,
            int index,
            EventHandler<string> onClick
        )
        {
            BallButton button = new BallButton(
                text: text,
                number: number,
                options: new EntityOptions
                {
                    Key = key,
                    Anchor = new Vector2(0f, y),
                    LayerDepth = 0.0040f,
                    EnteringTransition = FilterGenerator.CreateSlideTransition(
                        difference: new Vector2(0, 8),
                        index: index
                    ),
                    ExitingTransition = FilterGenerator.CreateSlideTransition(
                        difference: new Vector2(0, 8),
                        delay: 0,
                        index: index,
                        indexDelay: -4,
                        type: TransitionState.Exiting
                    ),
                }
            );

            CenterHorizontally(button, y);
            button.AddOnClickHandler(onClick);

            return button;
        }

        /// <summary>
        /// Creates a back button at the bottom left that returns to the main menu.
        /// </summary>
        protected BallButton CreateBackButton()
        {
            BallButton button = CreateMenuButton(
                "back",
                Translations.GetTranslation("menu.button.back"),
                0,
                GenericRenderConstants.MinigameScreen.Height - ButtonSpacing - 8f,
                0,
                (sender, key) => GoTo(new MainMenuScene())
            );

            button.SetAnchor(new Vector2(8f, button.GetAnchor().Y));

            return button;
        }

        /// <summary>
        /// Requests a transition to another scene.
        /// </summary>
        /// <param name="scene">Scene to show next.</param>
        protected void GoTo(IScene scene)
        {
            if (_newScene == null)
            {
                _newScene = scene;
            }
        }
    }
}

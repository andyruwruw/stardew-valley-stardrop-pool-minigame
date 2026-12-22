using Microsoft.Xna.Framework;
using MinigameFramework.Constants;
using MinigameFramework.Entities;
using MinigameFramework.Utilities;
using StardropPool.Constants;
using StardropPool.Entities.Game;

namespace StardropPool.Scenes
{
    /// <summary>
    /// Shows off every ball, spinning.
    /// </summary>
    class GalleryScene : PoolScene
    {
        /// <summary>
        /// Balls per row.
        /// </summary>
        public const int Columns = 5;

        /// <summary>
        /// Distance between ball centers.
        /// </summary>
        public const float Spacing = 32f;

        /// <summary>
        /// Top of the first row of balls.
        /// </summary>
        public const float GridTop = 60f;

        /// <summary>
        /// Instantiates a <see cref="GalleryScene"/>.
        /// </summary>
        public GalleryScene() : base()
        {
            Sounds.PlayMusic(SoundConstants.GameTheme);
        }

        /// <inheritdoc cref="IScene.GetKey"/>
        public override string GetKey()
        {
            return "gallery-scene";
        }

        /// <inheritdoc cref="Scene.InitializeEntities"/>
        protected override IList<IEntity> InitializeEntities()
        {
            List<IEntity> entities = new List<IEntity>
            {
                CreateCenteredText(
                    "title",
                    Translations.GetTranslation("menu.title.gallery"),
                    16f
                ),
            };

            float left = (GenericRenderConstants.MinigameScreen.Width - (Columns - 1) * Spacing) / 2f;

            for (int number = 1; number <= 15; number++)
            {
                int index = number - 1;
                Ball ball = new Ball(
                    options: new EntityOptions
                    {
                        Key = $"gallery-ball-{number}",
                        LayerDepth = 0.0040f,
                    },
                    number: number,
                    isSpinning: true
                );

                ball.SetCenter(new Vector2(
                    left + index % Columns * Spacing,
                    GridTop + index / Columns * Spacing
                ));
                entities.Add(ball);
            }

            entities.Add(CreateBackButton());

            return entities;
        }
    }
}

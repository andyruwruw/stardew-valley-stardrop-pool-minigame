using Microsoft.Xna.Framework;
using MinigameFramework.Constants;
using MinigameFramework.Entities;
using MinigameFramework.Entities.UI.Portraits;
using MinigameFramework.Utilities;
using StardropPool.Constants;
using StardropPool.Data;

namespace StardropPool.Scenes
{
    /// <summary>
    /// Pick who to challenge. Opponents unlock in order, each by beating the one before.
    /// </summary>
    class GameSetupScene : PoolScene
    {
        /// <summary>
        /// Top of the first opponent button.
        /// </summary>
        public const float FirstButtonTop = 40f;

        /// <summary>
        /// Top of the row of opponent portraits.
        /// </summary>
        public const float PortraitTop = 124f;

        /// <summary>
        /// Draw scale of the opponent portraits.
        /// </summary>
        public const float PortraitScale = 0.75f;

        /// <summary>
        /// Space between opponent portraits.
        /// </summary>
        public const float PortraitGap = 12f;

        /// <summary>
        /// Instantiates a new <see cref="GameSetupScene"/>.
        /// </summary>
        public GameSetupScene() : base()
        {
            Sounds.PlayMusic(SoundConstants.GameTheme);
        }

        /// <inheritdoc cref="IScene.GetKey"/>
        public override string GetKey()
        {
            return "game-setup-scene";
        }

        /// <inheritdoc cref="Scene.InitializeEntities"/>
        protected override IList<IEntity> InitializeEntities()
        {
            List<IEntity> entities = new List<IEntity>
            {
                CreateCenteredText(
                    "title",
                    Translations.GetTranslation("menu.title.character-select"),
                    16f
                ),
            };
            float portraitSize = GenericTextureConstants.Portrait.Size * PortraitScale;
            float rowWidth = OpponentProfile.All.Count * portraitSize + (OpponentProfile.All.Count - 1) * PortraitGap;
            float rowLeft = (GenericRenderConstants.MinigameScreen.Width - rowWidth) / 2f;

            for (int index = 0; index < OpponentProfile.All.Count; index++)
            {
                OpponentProfile opponent = OpponentProfile.All[index];
                bool unlocked = opponent.IsUnlocked();

                entities.Add(CreateMenuButton(
                    $"opponent-{opponent.TranslationPrefix}",
                    unlocked ? opponent.Name : Translations.GetTranslation("menu.opponent.locked"),
                    index + 1,
                    FirstButtonTop + index * ButtonSpacing,
                    index,
                    (sender, key) => Challenge(opponent)
                ));

                entities.Add(new Portrait(
                    opponent.Npc,
                    options: new EntityOptions
                    {
                        Key = $"portrait-{opponent.TranslationPrefix}",
                        Anchor = new Vector2(rowLeft + index * (portraitSize + PortraitGap), PortraitTop),
                        LayerDepth = 0.0030f,
                    },
                    scale: PortraitScale,
                    isSilhouette: !unlocked
                ));
            }

            entities.Add(CreateBackButton());

            return entities;
        }

        /// <summary>
        /// Starts a game against an opponent, or refuses if they are still locked.
        /// </summary>
        private void Challenge(OpponentProfile opponent)
        {
            if (!opponent.IsUnlocked())
            {
                Sounds.PlaySound(SoundConstants.Scratch);
                return;
            }

            GoTo(new DialogueScene(new GameSettings(opponent)));
        }
    }
}
